using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.UI;

// Builds every lab scene from code so each step of the lab sheets is reproducible.
// Run from XR Lab > Build > ... (or through XRLabBridge "call LabBuilder.BuildXX").
public static partial class LabBuilder
{
    public const string ScenesDir = "Assets/Scenes/Labs";
    public const string MatDir = "Assets/Labs/Materials";
    public const string PrefabDir = "Assets/Prefabs";

    // ---------- shared helpers ----------
    static void EnsureDir(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        var parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureDir(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    static Scene NewScene(bool keepCamera = true)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        if (!keepCamera)
        {
            var cam = GameObject.Find("Main Camera");
            if (cam) Object.DestroyImmediate(cam);
        }
        return scene;
    }

    static void SaveScene(Scene scene, string name)
    {
        EnsureDir(ScenesDir);
        string path = $"{ScenesDir}/{name}.unity";
        EditorSceneManager.SaveScene(scene, path);
        var list = EditorBuildSettings.scenes.ToList();
        if (!list.Any(s => s.path == path)) list.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = list.ToArray();
        Debug.Log($"LAB_SCENE_OK {path}");
    }

    public static Material Mat(string name, Color c, bool unlit = false)
    {
        EnsureDir(MatDir);
        string path = $"{MatDir}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", c);
        EditorUtility.SetDirty(m);
        return m;
    }

    public static GameObject Prim(PrimitiveType t, string name, Vector3 pos, Vector3 scale, Material m = null, Transform parent = null, bool local = false)
    {
        var go = GameObject.CreatePrimitive(t);
        go.name = name;
        if (parent) go.transform.SetParent(parent, false);
        if (local) go.transform.localPosition = pos; else go.transform.position = pos;
        go.transform.localScale = scale;
        if (m) go.GetComponent<Renderer>().sharedMaterial = m;
        return go;
    }

    static GameObject Floor(float size = 2f)
    {
        return Prim(PrimitiveType.Plane, "Floor", Vector3.zero, Vector3.one * size, Mat("Floor", new Color(0.42f, 0.45f, 0.5f)));
    }

    static GameObject LoadPrefab(string search, string folder = "Assets/Samples")
    {
        var guids = AssetDatabase.FindAssets(search + " t:Prefab", new[] { folder });
        foreach (var g in guids)
        {
            var p = AssetDatabase.GUIDToAssetPath(g);
            if (Path.GetFileNameWithoutExtension(p) == search.Trim('"')) return AssetDatabase.LoadAssetAtPath<GameObject>(p);
        }
        Debug.LogError("Prefab not found: " + search);
        return null;
    }

    // XR Interaction Toolkit rig (Starter Assets) + XR Interaction Simulator for desktop testing.
    public static GameObject XRRig(Vector3 pos)
    {
        var rig = (GameObject)PrefabUtility.InstantiatePrefab(LoadPrefab("\"XR Origin (XR Rig)\""));
        rig.transform.position = pos;
        rig.AddComponent<HideControllerModels>();
        var sim = LoadPrefab("\"XR Interaction Simulator\"");
        if (sim) PrefabUtility.InstantiatePrefab(sim);
        if (Object.FindAnyObjectByType<XRInteractionManager>() == null)
            new GameObject("XR Interaction Manager").AddComponent<XRInteractionManager>();
        return rig;
    }

    public static Camera RigCamera(GameObject rig) => rig.GetComponentInChildren<Camera>(true);

    public static Transform FindDeep(Transform root, string name)
    {
        if (root.name == name) return root;
        foreach (Transform c in root) { var r = FindDeep(c, name); if (r) return r; }
        return null;
    }

    // Meta "Camera Rig" (OVRCameraRig + OVRManager) — what the Camera Rig building block instantiates.
    public static GameObject OVRRig(Vector3 pos)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Packages/com.meta.xr.sdk.core/Prefabs/OVRCameraRig.prefab");
        var rig = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        rig.transform.position = pos;
        var mgr = rig.GetComponent<OVRManager>();
        if (mgr) mgr.trackingOriginType = OVRManager.TrackingOrigin.FloorLevel;
        return rig;
    }

    static void EventSystemXR()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null) return;
        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<XRUIInputModule>();
    }

    public static int EnsureLayer(string name)
    {
        int existing = LayerMask.NameToLayer(name);
        if (existing >= 0) return existing;
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tm.FindProperty("layers");
        for (int i = 8; i < 32; i++)
        {
            var sp = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(sp.stringValue))
            {
                sp.stringValue = name;
                tm.ApplyModifiedPropertiesWithoutUndo();
                return i;
            }
        }
        return -1;
    }

    static TextMeshProUGUI TmpText(Transform parent, string name, string text, float size, Vector2 sizeDelta, Vector2 anchoredPos)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.alignment = TextAlignmentOptions.Center; t.color = Color.white;
        var rt = (RectTransform)go.transform; rt.sizeDelta = sizeDelta; rt.anchoredPosition = anchoredPos;
        return t;
    }

    static Canvas WorldCanvas(string name, Vector3 pos, Vector2 size, float scale, Color bg)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = go.GetComponent<Canvas>();
        c.renderMode = RenderMode.WorldSpace;
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = size; rt.position = pos; rt.localScale = Vector3.one * scale;
        var bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(go.transform, false);
        var brt = (RectTransform)bgGo.transform; brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one; brt.sizeDelta = Vector2.zero;
        bgGo.GetComponent<Image>().color = bg;
        return c;
    }

    // ---------- Week 1 ----------
    [MenuItem("XR Lab/Build/Week 1 - Lab1_Scene")]
    public static void BuildWeek1()
    {
        var s = NewScene(keepCamera: false);           // Task 1.1 delete Main Camera
        var rig = OVRRig(Vector3.zero);                 // Task 1.2 Camera Rig
        rig.name = "Camera Rig (OVRCameraRig)";
        Floor();
        var cube = Prim(PrimitiveType.Cube, "GrabCube", new Vector3(-0.4f, 1.0f, 1.5f), Vector3.one * 0.3f, Mat("Blue", new Color(0.15f, 0.45f, 0.95f)));
        Prim(PrimitiveType.Sphere, "Sphere", new Vector3(0.6f, 1.2f, 2.5f), Vector3.one * 0.5f, Mat("Orange", new Color(1f, 0.5f, 0.1f)));
        var grab = cube.AddComponent<XRGrabInteractable>();   // Task 1.4 grab
        cube.GetComponent<Rigidbody>().useGravity = false;
        SaveScene(s, "Lab1_Scene");
    }

    // ---------- Week 2 ----------
    public static GameObject Table(Vector3 at)
    {
        var table = new GameObject("Table");
        table.transform.position = at;
        var wood = Mat("Wood", new Color(0.55f, 0.36f, 0.2f));
        var leg = Mat("Leg", new Color(0.8f, 0.6f, 0.2f));
        Prim(PrimitiveType.Cube, "TableTop", new Vector3(0, 0.75f, 0), new Vector3(1.2f, 0.05f, 0.8f), wood, table.transform, true);
        Prim(PrimitiveType.Cylinder, "Leg_FL", new Vector3(0.55f, 0.375f, 0.35f), new Vector3(0.05f, 0.375f, 0.05f), leg, table.transform, true);
        Prim(PrimitiveType.Cylinder, "Leg_FR", new Vector3(0.55f, 0.375f, -0.35f), new Vector3(0.05f, 0.375f, 0.05f), leg, table.transform, true);
        Prim(PrimitiveType.Cylinder, "Leg_BL", new Vector3(-0.55f, 0.375f, 0.35f), new Vector3(0.05f, 0.375f, 0.05f), leg, table.transform, true);
        Prim(PrimitiveType.Cylinder, "Leg_BR", new Vector3(-0.55f, 0.375f, -0.35f), new Vector3(0.05f, 0.375f, 0.05f), leg, table.transform, true);
        var sign = Prim(PrimitiveType.Cube, "Sign", new Vector3(0, 0.9f, 0), new Vector3(0.3f, 0.3f, 0.02f), Mat("Sign", new Color(0.9f, 0.9f, 0.95f)), table.transform, true);
        sign.transform.localRotation = Quaternion.Euler(0, 45, 0);
        return table;
    }

    [MenuItem("XR Lab/Build/Week 2 - Lab2_Transform")]
    public static void BuildWeek2Transform()
    {
        var s = NewScene();
        Camera.main.transform.SetPositionAndRotation(new Vector3(1.6f, 1.7f, -2.4f), Quaternion.Euler(22, -32, 0));
        Floor();
        Table(Vector3.zero);
        // Task 2 hierarchy experiment
        var a = new GameObject("Parent_A"); a.transform.position = new Vector3(-1f, 0f, 2f);
        var b = new GameObject("Parent_B"); b.transform.position = new Vector3(1.5f, 0f, 2f);
        var cube = Prim(PrimitiveType.Cube, "ReparentCube", new Vector3(0.5f, 0.25f, 0f), Vector3.one * 0.3f, Mat("Green", new Color(0.2f, 0.8f, 0.3f)), a.transform, true);
        Vector3 before = cube.transform.localPosition, world = cube.transform.position;
        cube.transform.SetParent(b.transform, true);   // same as dragging in the Hierarchy (keeps world position)
        Debug.Log($"W2_REPARENT local before={before} after={cube.transform.localPosition} world before={world} after={cube.transform.position}");
        SaveScene(s, "Lab2_Transform");
    }

    // ---------- Week 3 ----------
    public static void RefKit()
    {
        Prim(PrimitiveType.Cube, "Ref_Cube1m", new Vector3(0, 0.5f, 2f), Vector3.one, Mat("RefCube", new Color(0.95f, 0.3f, 0.3f)));
        Prim(PrimitiveType.Capsule, "Ref_Human1_7m", new Vector3(0, 0.85f, 5f), new Vector3(1f, 0.85f, 1f), Mat("RefHuman", new Color(0.3f, 0.7f, 0.95f)));
        Prim(PrimitiveType.Sphere, "Ref_Sphere30cm", new Vector3(0, 0.15f, 10f), Vector3.one * 0.3f, Mat("RefSphere", new Color(0.95f, 0.85f, 0.2f)));
    }

    [MenuItem("XR Lab/Build/Week 3 - Lab3_StereoLayers")]
    public static void BuildWeek3Stereo()
    {
        var s = NewScene(keepCamera: false);
        var rig = OVRRig(Vector3.zero);
        var ovr = rig.GetComponent<OVRCameraRig>();
        ovr.usePerEyeCameras = true;                     // two real per-eye cameras
        Floor(3f);
        RefKit();
        int left = EnsureLayer("LeftEyeOnly");
        int right = EnsureLayer("RightEyeOnly");
        GameObject.Find("Ref_Cube1m").layer = left;      // Task 3
        GameObject.Find("Ref_Human1_7m").layer = right;  // extension
        foreach (var eye in new[] { "LeftEyeAnchor", "RightEyeAnchor" })
        {
            var t = FindDeep(rig.transform, eye);
            var cam = t.GetComponent<Camera>() ?? t.gameObject.AddComponent<Camera>();
            cam.cullingMask = eye == "LeftEyeAnchor" ? ~(1 << right) : ~(1 << left);
            EditorUtility.SetDirty(cam);
        }
        SaveScene(s, "Lab3_StereoLayers");
    }

    static AnimationClip RotateClip(string name, float seconds)
    {
        string path = $"Assets/Labs/Week03/{name}.anim";
        EnsureDir("Assets/Labs/Week03");
        var clip = new AnimationClip { name = name };
        clip.SetCurve("", typeof(Transform), "localEulerAnglesRaw.y", AnimationCurve.Linear(0, 0, seconds, 360));
        var st = AnimationUtility.GetAnimationClipSettings(clip); st.loopTime = true; AnimationUtility.SetAnimationClipSettings(clip, st);
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    static Texture2D StripeTexture()
    {
        EnsureDir("Assets/Labs/Week03");
        string path = "Assets/Labs/Week03/Stripes.png";
        var tex = new Texture2D(512, 64);
        for (int x = 0; x < 512; x++) for (int y = 0; y < 64; y++)
                tex.SetPixel(x, y, ((x / 16) % 2 == 0) ? Color.white : new Color(0.1f, 0.1f, 0.12f));
        File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path); imp.wrapMode = TextureWrapMode.Repeat; imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    [MenuItem("XR Lab/Build/Week 3 - Lab3_Vection")]
    public static void BuildWeek3Vection()
    {
        var s = NewScene(keepCamera: false);
        OVRRig(Vector3.zero);
        Floor(3f);
        var m = Mat("Stripes", Color.white, unlit: true);
        m.SetTexture("_BaseMap", StripeTexture());
        m.SetTextureScale("_BaseMap", new Vector2(4, 1));
        m.SetFloat("_Cull", 0f);  // render both faces so the inside of the cylinder is visible
        var cyl = Prim(PrimitiveType.Cylinder, "VectionCylinder", new Vector3(0, 2.5f, 0), new Vector3(10, 5, 10), m);
        Object.DestroyImmediate(cyl.GetComponent<Collider>());
        var slow = RotateClip("Rotate_Slow", 36); var med = RotateClip("Rotate_Medium", 12); var fast = RotateClip("Rotate_Fast", 6);
        string ctrlPath = "Assets/Labs/Week03/VectionCylinder.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Int);
        var sm = ctrl.layers[0].stateMachine;
        var states = new[] { sm.AddState("Rotate_Slow"), sm.AddState("Rotate_Medium"), sm.AddState("Rotate_Fast") };
        states[0].motion = slow; states[1].motion = med; states[2].motion = fast;
        sm.defaultState = states[0];
        for (int i = 0; i < 3; i++)
        {
            var t = sm.AddAnyStateTransition(states[i]);
            t.AddCondition(AnimatorConditionMode.Equals, i, "Speed");
            t.hasExitTime = false; t.duration = 0.2f; t.canTransitionToSelf = false;
        }
        cyl.AddComponent<Animator>().runtimeAnimatorController = ctrl;
        SaveScene(s, "Lab3_Vection");
    }

    // ---------- Week 4 ----------
    [MenuItem("XR Lab/Build/Week 4 - Lab4_Lifecycle")]
    public static void BuildWeek4Lifecycle()
    {
        var s = NewScene();
        Camera.main.transform.SetPositionAndRotation(new Vector3(0, 1.6f, -3f), Quaternion.Euler(8, 0, 0));
        Floor();
        var cube = Prim(PrimitiveType.Cube, "SpinCube", new Vector3(0, 1f, 0), Vector3.one * 0.6f, Mat("Blue", new Color(0.15f, 0.45f, 0.95f)));
        cube.AddComponent<Spin>();
        cube.AddComponent<Bobber>();
        cube.AddComponent<Pulser>();   // extension
        SaveScene(s, "Lab4_Lifecycle");
    }

    [MenuItem("XR Lab/Build/Week 4 - Lab4_Grab")]
    public static void BuildWeek4Grab()
    {
        var s = NewScene(keepCamera: false);
        XRRig(Vector3.zero);
        Floor();
        var table = Table(new Vector3(0, 0, 0.9f));
        Object.DestroyImmediate(table.transform.Find("Sign").gameObject);   // keep the view onto the cube clear
        var cube = Prim(PrimitiveType.Cube, "GrabCube", new Vector3(0, 0.86f, 0.75f), Vector3.one * 0.15f, Mat("BlueGrab", new Color(0.15f, 0.45f, 0.95f)));
        var grab = cube.AddComponent<XRGrabInteractable>();
        var fb = cube.AddComponent<GrabFeedback>();
        UnityEventTools.AddVoidPersistentListener(grab.selectEntered, fb.OnGrabbed);
        UnityEventTools.AddVoidPersistentListener(grab.selectExited, fb.OnReleased);
        SaveScene(s, "Lab4_Grab");
    }

    // ---------- Week 5 ----------
    static void WireFeedback(XRSimpleInteractable it, InteractionFeedback fb)
    {
        UnityEventTools.AddVoidPersistentListener(it.hoverEntered, fb.OnHoverStart);
        UnityEventTools.AddVoidPersistentListener(it.hoverExited, fb.OnHoverEnd);
        UnityEventTools.AddVoidPersistentListener(it.selectEntered, fb.OnSelected);
        UnityEventTools.AddVoidPersistentListener(it.selectExited, fb.OnDeselected);
    }

    [MenuItem("XR Lab/Build/Week 5 - Lab5_Interaction")]
    public static void BuildWeek5Interaction()
    {
        var s = NewScene(keepCamera: false);
        XRRig(Vector3.zero);
        Floor();
        var near = Prim(PrimitiveType.Cube, "NearTarget", new Vector3(0.15f, 1.1f, 0.45f), Vector3.one * 0.12f, Mat("NearMat", new Color(0.95f, 0.45f, 0.15f)));
        var far = Prim(PrimitiveType.Cube, "FarTarget", new Vector3(0f, 1.3f, 3f), Vector3.one * 0.4f, Mat("FarMat", new Color(0.95f, 0.45f, 0.15f)));
        foreach (var go in new[] { near, far })
            WireFeedback(go.AddComponent<XRSimpleInteractable>(), go.AddComponent<InteractionFeedback>());
        SaveScene(s, "Lab5_Interaction");
    }

    static Button MakeButton(Transform parent, string name, string label, Vector2 pos)
    {
        var go = DefaultControls.CreateButton(new DefaultControls.Resources());
        go.name = name;
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform; rt.sizeDelta = new Vector2(320, 60); rt.anchoredPosition = pos;
        var txt = go.GetComponentInChildren<Text>(); txt.text = label; txt.fontSize = 26; txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return go.GetComponent<Button>();
    }

    [MenuItem("XR Lab/Build/Week 5 - Lab5_Menu")]
    public static void BuildWeek5Menu()
    {
        var s = NewScene(keepCamera: false);
        var rig = XRRig(Vector3.zero);
        Floor();
        EventSystemXR();
        var canvas = WorldCanvas("SpatialMenu", new Vector3(0, 1.4f, 1.2f), new Vector2(400, 300), 0.001f, new Color(0.1f, 0.12f, 0.18f, 0.92f));
        Object.DestroyImmediate(canvas.GetComponent<GraphicRaycaster>());
        canvas.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();
        var title = new GameObject("Title", typeof(RectTransform), typeof(Text));
        title.transform.SetParent(canvas.transform, false);
        var tt = title.GetComponent<Text>(); tt.text = "Spatial Menu"; tt.fontSize = 30; tt.alignment = TextAnchor.MiddleCenter; tt.color = Color.white;
        tt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        ((RectTransform)title.transform).sizeDelta = new Vector2(380, 50); ((RectTransform)title.transform).anchoredPosition = new Vector2(0, 115);
        var b1 = MakeButton(canvas.transform, "ChangeColorButton", "Change Color", new Vector2(0, 45));
        var b2 = MakeButton(canvas.transform, "SpawnObjectButton", "Spawn Object", new Vector2(0, -25));
        var b3 = MakeButton(canvas.transform, "ResetSceneButton", "Reset Scene", new Vector2(0, -95));
        var target = Prim(PrimitiveType.Cube, "TargetCube", new Vector3(0.6f, 1.0f, 1.6f), Vector3.one * 0.25f, Mat("TargetMat", new Color(0.85f, 0.85f, 0.9f)));
        EnsureDir(PrefabDir);
        var spawnTemplate = Prim(PrimitiveType.Sphere, "SpawnedSphere", Vector3.zero, Vector3.one * 0.15f, Mat("Orange", new Color(1f, 0.5f, 0.1f)));
        spawnTemplate.AddComponent<Rigidbody>();
        var spawnPrefab = PrefabUtility.SaveAsPrefabAsset(spawnTemplate, $"{PrefabDir}/SpawnedSphere.prefab");
        Object.DestroyImmediate(spawnTemplate);
        var spawnPoint = new GameObject("SpawnPoint"); spawnPoint.transform.position = new Vector3(-0.6f, 1.5f, 1.6f);
        var menu = canvas.gameObject.AddComponent<MenuActions>();
        menu.targetRenderer = target.GetComponent<Renderer>(); menu.spawnPrefab = spawnPrefab; menu.spawnPoint = spawnPoint.transform;
        UnityEventTools.AddPersistentListener(b1.onClick, menu.ChangeColor);
        UnityEventTools.AddPersistentListener(b2.onClick, menu.SpawnObject);
        UnityEventTools.AddPersistentListener(b3.onClick, menu.ResetScene);
        var head = canvas.gameObject.AddComponent<HeadLockedMenu>();
        head.headCamera = RigCamera(rig).transform; head.enabled = false;
        var sw = canvas.gameObject.AddComponent<MenuAttachmentSwitcher>();
        sw.headLocked = head; sw.handAnchor = FindDeep(rig.transform, "Left Controller");
        SaveScene(s, "Lab5_Menu");
    }
}
