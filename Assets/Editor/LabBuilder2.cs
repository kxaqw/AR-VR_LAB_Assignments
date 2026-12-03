using System.IO;
using System.Linq;
using Meta.XR.MRUtilityKit;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public static partial class LabBuilder
{
    // ---------- Week 6 ----------
    [MenuItem("XR Lab/Build/Week 6 - Lab6_ThirdPerson")]
    public static void BuildWeek6ThirdPerson()
    {
        var s = NewScene();
        Floor(3f);
        var ramp = Mat("Ramp", new Color(0.55f, 0.6f, 0.68f));
        var r1 = Prim(PrimitiveType.Cube, "Ramp_A", new Vector3(4, 0.5f, 4), new Vector3(3, 0.2f, 6), ramp); r1.transform.rotation = Quaternion.Euler(-12, 0, 0);
        Prim(PrimitiveType.Cube, "Step_1", new Vector3(-4, 0.15f, 3), new Vector3(2, 0.3f, 2), ramp);
        Prim(PrimitiveType.Cube, "Step_2", new Vector3(-4, 0.3f, 5), new Vector3(2, 0.6f, 2), ramp);
        Prim(PrimitiveType.Cube, "Step_3", new Vector3(-4, 0.45f, 7), new Vector3(2, 0.9f, 2), ramp);
        var wall = Mat("Wall", new Color(0.7f, 0.66f, 0.6f));
        Prim(PrimitiveType.Cube, "Wall_1", new Vector3(0, 0.4f, 9), new Vector3(8, 0.8f, 0.3f), wall);
        Prim(PrimitiveType.Cube, "Wall_2", new Vector3(-8, 0.4f, 0), new Vector3(0.3f, 0.8f, 10), wall);
        Prim(PrimitiveType.Cube, "Wall_3", new Vector3(8, 0.4f, -2), new Vector3(0.3f, 0.8f, 8), wall);

        var player = Prim(PrimitiveType.Capsule, "Player", new Vector3(0, 1f, 0), Vector3.one, Mat("PlayerMat", new Color(0.2f, 0.75f, 0.45f)));
        var rb = player.AddComponent<Rigidbody>();
        rb.mass = 5f; rb.linearDamping = 1f; rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        var ctrl = player.AddComponent<ThirdPersonController>();
        ctrl.groundMask = 1 << 0;

        var cam = Camera.main;
        cam.transform.position = new Vector3(0, 3, -5);
        var orbit = cam.gameObject.AddComponent<OrbitCamera>();
        orbit.target = player.transform;
        ctrl.cameraTransform = cam.transform;

        var crateMat = Mat("Crate", new Color(0.75f, 0.5f, 0.25f));
        var crates = new[] { ("Crate_Light", 1f, new Vector3(2, 0.4f, 2)), ("Crate_Medium", 5f, new Vector3(0, 0.4f, 4)), ("Crate_Heavy", 20f, new Vector3(-2, 0.4f, 2)) }
            .Select(c => { var g = Prim(PrimitiveType.Cube, c.Item1, c.Item3, Vector3.one * 0.8f, crateMat); var r = g.AddComponent<Rigidbody>(); r.mass = c.Item2; return r; }).ToArray();
        var test = new GameObject("CratePushTest").AddComponent<CratePushTest>();
        test.player = rb; test.crates = crates; test.speed = ctrl.moveSpeed;
        SaveScene(s, "Lab6_ThirdPerson");
    }

    [MenuItem("XR Lab/Build/Week 6 - Lab6_VRLocomotion")]
    public static void BuildWeek6VR()
    {
        var s = NewScene(keepCamera: false);
        var rig = XRRig(Vector3.zero);
        var floor = Floor(4f);
        floor.AddComponent<TeleportationArea>();                       // Task 1.2
        Prim(PrimitiveType.Cube, "Pillar_1", new Vector3(3, 1, 6), new Vector3(0.5f, 2, 0.5f), Mat("Wall", new Color(0.7f, 0.66f, 0.6f)));
        Prim(PrimitiveType.Cube, "Pillar_2", new Vector3(-3, 1, 9), new Vector3(0.5f, 2, 0.5f), Mat("Wall", new Color(0.7f, 0.66f, 0.6f)));
        // course dressing: path markers, blocks and a raised platform to move towards
        var cols = new[] { Mat("Blue", new Color(0.15f, 0.45f, 0.95f)), Mat("Orange", new Color(1f, 0.5f, 0.1f)), Mat("Green", new Color(0.2f, 0.75f, 0.45f)) };
        for (int i = 0; i < 6; i++)
        {
            Prim(PrimitiveType.Cylinder, $"PathMarker_L{i}", new Vector3(-1.3f, 0.3f, 3 + i * 2.2f), new Vector3(0.2f, 0.3f, 0.2f), cols[i % 3]);
            Prim(PrimitiveType.Cylinder, $"PathMarker_R{i}", new Vector3(1.3f, 0.3f, 3 + i * 2.2f), new Vector3(0.2f, 0.3f, 0.2f), cols[(i + 1) % 3]);
        }
        Prim(PrimitiveType.Cube, "Platform", new Vector3(0, 0.25f, 16), new Vector3(4, 0.5f, 3), Mat("Ramp", new Color(0.55f, 0.6f, 0.68f)));
        Prim(PrimitiveType.Cube, "Block_A", new Vector3(-4.5f, 0.6f, 7), new Vector3(1.2f, 1.2f, 1.2f), cols[1]);
        Prim(PrimitiveType.Cube, "Block_B", new Vector3(4.5f, 0.4f, 4), new Vector3(0.8f, 0.8f, 0.8f), cols[0]);
        Prim(PrimitiveType.Cube, "Pedestal", new Vector3(0.6f, 0.4f, 1.6f), new Vector3(0.5f, 0.8f, 0.5f), Mat("Wall", new Color(0.7f, 0.66f, 0.6f)));
        // Task 1.3 / 2.1 - make sure the providers exist (the Starter Assets rig already ships them)
        var loco = FindDeep(rig.transform, "Locomotion") ?? rig.transform;
        if (!rig.GetComponentInChildren<TeleportationProvider>(true)) loco.gameObject.AddComponent<TeleportationProvider>();
        if (!rig.GetComponentInChildren<ContinuousMoveProvider>(true)) loco.gameObject.AddComponent<ContinuousMoveProvider>();
        var cturn = rig.GetComponentInChildren<ContinuousTurnProvider>(true);
        if (!cturn) cturn = FindDeep(rig.transform, "Turn").gameObject.AddComponent<ContinuousTurnProvider>();
        cturn.enabled = true;
        Debug.Log("W6_PROVIDERS " + string.Join(", ", rig.GetComponentsInChildren<MonoBehaviour>(true)
            .Where(m => m != null && m.GetType().Namespace != null && m.GetType().Namespace.Contains("Locomotion"))
            .Select(m => $"{m.GetType().Name}({(m.enabled ? "on" : "off")})")));

        // Task 3 - home-made vignette
        var camera = RigCamera(rig);
        var go = new GameObject("ComfortVignetteCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 0.4f;
        var group = go.GetComponent<CanvasGroup>(); group.alpha = 0f; group.blocksRaycasts = false; group.interactable = false;
        void Bar(string n, Vector2 min, Vector2 max)
        {
            var b = new GameObject(n, typeof(RectTransform), typeof(Image));
            b.transform.SetParent(go.transform, false);
            var rt = (RectTransform)b.transform; rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = rt.offsetMax = Vector2.zero;
            b.GetComponent<Image>().color = new Color(0, 0, 0, 0.85f);
        }
        Bar("Edge_Top", new Vector2(0, 0.78f), Vector2.one);
        Bar("Edge_Bottom", Vector2.zero, new Vector2(1, 0.22f));
        Bar("Edge_Left", new Vector2(0, 0.22f), new Vector2(0.2f, 0.78f));
        Bar("Edge_Right", new Vector2(0.8f, 0.22f), new Vector2(1, 0.78f));
        var v = go.AddComponent<ComfortVignette>();
        v.trackedOrigin = rig.transform; v.vignetteGroup = group;

        // Task 4 - physics crate
        var crate = Prim(PrimitiveType.Cube, "TestCrate", new Vector3(0.6f, 1.0f, 1.6f), Vector3.one * 0.4f, Mat("Crate", new Color(0.75f, 0.5f, 0.25f)));
        crate.AddComponent<Rigidbody>().mass = 2f;
        crate.AddComponent<XRGrabInteractable>();
        SaveScene(s, "Lab6_VRLocomotion");
    }

    // ---------- Week 7 ----------
    [MenuItem("XR Lab/Build/Week 7 - Lab7_Tracking")]
    public static void BuildWeek7Tracking()
    {
        var s = NewScene(keepCamera: false);
        var rig = XRRig(Vector3.zero);
        Floor();
        var cam = RigCamera(rig);
        var canvas = WorldCanvas("PoseCanvas", new Vector3(0, 1.7f, 1.6f), new Vector2(700, 160), 0.0015f, new Color(0.05f, 0.08f, 0.12f, 0.85f));
        var text = TmpText(canvas.transform, "PoseReadoutText", "pos / rot", 36, new Vector2(680, 150), Vector2.zero);
        text.alignment = TextAlignmentOptions.Left;
        var readout = canvas.gameObject.AddComponent<PoseReadout>(); readout.trackedCamera = cam.transform; readout.readoutText = text;
        var loss = canvas.gameObject.AddComponent<TrackingLossDetector>(); loss.trackedCamera = cam.transform;
        var key = canvas.gameObject.AddComponent<TeleportTestKey>(); key.xrOrigin = rig.transform;
        Prim(PrimitiveType.Cube, "Marker_Near", new Vector3(0.2f, 1.2f, 0.5f), Vector3.one * 0.1f, Mat("MarkerNear", new Color(0.95f, 0.3f, 0.3f)));
        Prim(PrimitiveType.Cube, "Marker_Mid", new Vector3(-0.3f, 1.2f, 2f), Vector3.one * 0.2f, Mat("MarkerMid", new Color(0.3f, 0.9f, 0.4f)));
        Prim(PrimitiveType.Cube, "Marker_Far", new Vector3(0.5f, 1.2f, 4f), Vector3.one * 0.3f, Mat("MarkerFar", new Color(0.3f, 0.5f, 0.95f)));
        var dof = rig.AddComponent<ThreeDofSimulator>(); dof.xrRig = rig.transform;
        SaveScene(s, "Lab7_Tracking");
    }

    public static (MRUK mruk, EffectMesh effect) MRUKRoom(Material effectMaterial = null)
    {
        var mrukGo = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Packages/com.meta.xr.mrutilitykit/Core/Tools/MRUK.prefab"));
        var mruk = mrukGo.GetComponent<MRUK>();
        mruk.SceneSettings.DataSource = MRUK.SceneDataSource.Prefab;   // synthetic sample room, no scan needed
        mruk.SceneSettings.RoomIndex = 0;
        EditorUtility.SetDirty(mruk);
        var emGo = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Packages/com.meta.xr.mrutilitykit/Core/Tools/EffectMesh.prefab"));
        var em = emGo.GetComponent<EffectMesh>();
        em.Colliders = true;
        if (effectMaterial) em.MeshMaterial = effectMaterial;
        EditorUtility.SetDirty(em);
        return (mruk, em);
    }

    static GameObject SavePrefab(GameObject go, string name)
    {
        EnsureDir(PrefabDir);
        var p = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/{name}.prefab");
        Object.DestroyImmediate(go);
        return p;
    }

    [MenuItem("XR Lab/Build/Week 7 - Lab7_Anchors")]
    public static void BuildWeek7Anchors()
    {
        var s = NewScene(keepCamera: false);
        var rig = XRRig(Vector3.zero);
        MRUKRoom();
        var marker = Prim(PrimitiveType.Cylinder, "FloorMarker", Vector3.zero, new Vector3(0.35f, 0.01f, 0.35f), Mat("Magenta", new Color(1f, 0.1f, 0.8f)));
        Object.DestroyImmediate(marker.GetComponent<Collider>());
        var markerPrefab = SavePrefab(marker, "FloorMarker");
        var content = Prim(PrimitiveType.Cube, "PlacedContent", Vector3.zero, new Vector3(0.15f, 0.06f, 0.15f), Mat("Cyan", new Color(0.1f, 0.9f, 0.95f)));
        Object.DestroyImmediate(content.GetComponent<Collider>());
        var contentPrefab = SavePrefab(content, "PlacedContent");
        var q = new GameObject("SceneQuery").AddComponent<SceneQuery>(); q.floorMarkerPrefab = markerPrefab;
        var placement = new GameObject("Placement");
        var ap = placement.AddComponent<AnchorPersistence>(); ap.contentPrefab = contentPrefab;
        var sp = placement.AddComponent<SurfacePlacer>(); sp.anchors = ap; sp.rayCamera = RigCamera(rig); sp.fallbackPrefab = contentPrefab;
        SaveScene(s, "Lab7_Anchors");
    }

    // ---------- Week 9 ----------
    [MenuItem("XR Lab/Build/Week 9 - Lab9_Performance")]
    public static void BuildWeek9Perf()
    {
        var s = NewScene();
        Camera.main.transform.SetPositionAndRotation(new Vector3(0, 4.5f, -9f), Quaternion.Euler(25, 0, 0));
        Floor(3f);
        Table(new Vector3(0, 0, 0));
        var props = new GameObject("StaticProps");
        var mats = new[] { Mat("Blue", new Color(0.15f, 0.45f, 0.95f)), Mat("Orange", new Color(1f, 0.5f, 0.1f)), Mat("Wood", new Color(0.55f, 0.36f, 0.2f)), Mat("Wall", new Color(0.7f, 0.66f, 0.6f)) };
        int n = 0;
        for (int x = -5; x <= 5; x++)
            for (int z = 2; z <= 9; z++)
            {
                var t = (n % 3 == 0) ? PrimitiveType.Sphere : PrimitiveType.Cube;
                Prim(t, $"Prop_{n:000}", new Vector3(x * 1.1f, 0.25f, z * 1.1f), Vector3.one * 0.5f, mats[n % mats.Length], props.transform);
                n++;
            }
        var lod = new GameObject("LODTestObject"); lod.transform.position = new Vector3(3f, 0.6f, -2f);
        var l0 = Prim(PrimitiveType.Sphere, "LOD0_Sphere", new Vector3(0, 0, 0), Vector3.one, Mat("LOD0", new Color(0.2f, 0.85f, 0.35f)), lod.transform, true);
        var l1 = Prim(PrimitiveType.Cylinder, "LOD1_Cylinder", new Vector3(0, 0, 0), new Vector3(1, 0.5f, 1), Mat("LOD1", new Color(0.95f, 0.85f, 0.2f)), lod.transform, true);
        var l2 = Prim(PrimitiveType.Cube, "LOD2_FlatCube", new Vector3(0, 0, 0), new Vector3(1, 0.2f, 1), Mat("LOD2", new Color(0.95f, 0.3f, 0.3f)), lod.transform, true);
        var group = lod.AddComponent<LODGroup>();
        group.SetLODs(new[]
        {
            new LOD(0.30f, new Renderer[] { l0.GetComponent<Renderer>() }),
            new LOD(0.10f, new Renderer[] { l1.GetComponent<Renderer>() }),
            new LOD(0.02f, new Renderer[] { l2.GetComponent<Renderer>() }),
        });
        group.RecalculateBounds();
        new GameObject("PerfSampler").AddComponent<PerfSampler>().label = "Baseline";
        SaveScene(s, "Lab9_Performance");
    }

    public static void Week9SetStaticBatching()
    {
        foreach (Transform t in GameObject.Find("StaticProps").transform)
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
        foreach (var n in new[] { "Floor", "Table" })
        {
            var root = GameObject.Find(n);
            foreach (var t in root.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
        }
        Object.FindAnyObjectByType<PerfSampler>().label = "StaticBatching";
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("W9_STATIC_BATCHING_SET");
    }

    // The URP template ships with Static Batching switched OFF in Player Settings, so the
    // "Batching Static" flag alone does nothing. This turns the player setting on.
    public static void Week9EnableStaticBatchingPlayer()
    {
        var ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0];
        var so = new SerializedObject(ps);
        var arr = so.FindProperty("m_BuildTargetBatching");
        for (int i = 0; i < arr.arraySize; i++)
        {
            var e = arr.GetArrayElementAtIndex(i);
            string bt = e.FindPropertyRelative("m_BuildTarget").stringValue;
            if (bt == "Android" || bt == "Standalone") e.FindPropertyRelative("m_StaticBatching").intValue = 1;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        Object.FindAnyObjectByType<PerfSampler>().label = "StaticBatching_PlayerSettingOn";
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("W9_PLAYER_STATIC_BATCHING_ON");
    }

    public static void Week9Bake()
    {
        var light = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).First(l => l.type == LightType.Directional);
        light.lightmapBakeType = LightmapBakeType.Mixed;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            if (r.transform.root.name != "LODTestObject")
                GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI);
        var ls = new LightingSettings { bakedGI = true, realtimeGI = false, lightmapper = LightingSettings.Lightmapper.ProgressiveGPU, lightmapResolution = 8, lightmapMaxSize = 512, directSampleCount = 16, indirectSampleCount = 64 };
        AssetDatabase.DeleteAsset("Assets/Labs/Week09/LabLighting.lighting");
        EnsureDir("Assets/Labs/Week09");
        AssetDatabase.CreateAsset(ls, "Assets/Labs/Week09/LabLighting.lighting");
        Lightmapping.lightingSettings = ls;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        bool ok = Lightmapping.Bake();
        Object.FindAnyObjectByType<PerfSampler>().label = "BakedMixedLighting";
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"W9_BAKE ok={ok} seconds={sw.Elapsed.TotalSeconds:F1}");
    }

    static AudioClip WavClip(string name, float seconds, float freq, bool decay)
    {
        EnsureDir("Assets/Labs/Week09");
        string path = $"Assets/Labs/Week09/{name}.wav";
        int rate = 44100, n = (int)(rate * seconds);
        using (var fs = new FileStream(path, FileMode.Create))
        using (var w = new BinaryWriter(fs))
        {
            w.Write("RIFF".ToCharArray()); w.Write(36 + n * 2); w.Write("WAVE".ToCharArray());
            w.Write("fmt ".ToCharArray()); w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
            w.Write("data".ToCharArray()); w.Write(n * 2);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)rate;
                float env = decay ? Mathf.Exp(-t * 18f) : Mathf.Min(1f, Mathf.Min(t, seconds - t) * 20f);
                float v = Mathf.Sin(2 * Mathf.PI * freq * t) * 0.6f + (decay ? Mathf.Sin(2 * Mathf.PI * freq * 2.01f * t) * 0.25f : 0f);
                w.Write((short)(Mathf.Clamp(v * env, -1, 1) * 30000));
            }
        }
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }

    [MenuItem("XR Lab/Build/Week 9 - Lab9_AudioHaptics")]
    public static void BuildWeek9Audio()
    {
        var s = NewScene(keepCamera: false);
        XRRig(Vector3.zero);
        Floor(3f);
        var hum = WavClip("Hum", 2f, 220f, false);
        var click = WavClip("Click", 0.25f, 880f, true);
        var crate = Prim(PrimitiveType.Cube, "TestCrate", new Vector3(0.3f, 0.9f, 1.0f), Vector3.one * 0.3f, Mat("Crate", new Color(0.75f, 0.5f, 0.25f)));
        crate.AddComponent<Rigidbody>().mass = 2f;
        crate.GetComponent<Rigidbody>().useGravity = false;
        var grab = crate.AddComponent<XRGrabInteractable>();
        var src = crate.AddComponent<AudioSource>();
        src.clip = hum; src.loop = true; src.playOnAwake = true; src.volume = 0.35f;
        src.spatialBlend = 1f; src.rolloffMode = AudioRolloffMode.Logarithmic; src.minDistance = 1f; src.maxDistance = 15f;
        var cue = crate.AddComponent<AudioCue>(); cue.audioSource = src; cue.cueClip = click;
        var hap = crate.AddComponent<ControllerHaptics>(); hap.controllerNode = XRNode.RightHand;
        UnityEventTools.AddVoidPersistentListener(grab.selectEntered, cue.PlayCue);
        UnityEventTools.AddVoidPersistentListener(grab.selectEntered, hap.PlayHapticPulse);
        SaveScene(s, "Lab9_AudioHaptics");
    }

    // ---------- Week 10 ----------
    [MenuItem("XR Lab/Build/Week 10 - Lab10_Passthrough")]
    public static void BuildWeek10Passthrough()
    {
        var s = NewScene(keepCamera: false);
        var rig = OVRRig(Vector3.zero);
        var mgr = rig.GetComponent<OVRManager>();
        mgr.isInsightPassthroughEnabled = true;                                      // Task 1.2
        var cfg = OVRProjectConfig.CachedProjectConfig; // Quest Features > Passthrough Support
        cfg.insightPassthroughSupport = OVRProjectConfig.FeatureSupport.Supported;
        OVRProjectConfig.CommitProjectConfig(cfg);
        var pt = new GameObject("Passthrough").AddComponent<OVRPassthroughLayer>();  // Task 1.3
        // In SDK v209 OVRPassthroughLayer always composites as an underlay (beneath the scene).
        RenderSettings.skybox = null;                                                // Task 1.4
        var center = FindDeep(rig.transform, "CenterEyeAnchor").GetComponent<Camera>(); // Task 1.5
        center.clearFlags = CameraClearFlags.SolidColor; center.backgroundColor = new Color(0, 0, 0, 0);

        // Task 3: depth-only occluder applied to the MRUK room geometry (walls/floor/furniture)
        var shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Labs/Week10/DepthOnlyOccluder.shader");
        var occMat = new Material(shader);
        EnsureDir("Assets/Labs/Week10");
        AssetDatabase.DeleteAsset("Assets/Labs/Week10/DepthOnlyOccluderMat.mat");
        AssetDatabase.CreateAsset(occMat, "Assets/Labs/Week10/DepthOnlyOccluderMat.mat");
        var room = MRUKRoom(occMat);
        var test = Prim(PrimitiveType.Cube, "OcclusionTestCube", Vector3.zero, Vector3.one * 0.6f, Mat("Orange", new Color(1f, 0.5f, 0.1f)));
        Object.DestroyImmediate(test.GetComponent<Collider>());
        var placer = new GameObject("OcclusionTestPlacer").AddComponent<OcclusionTestPlacer>();
        placer.testObject = test.transform; placer.viewer = center.transform;
        // Editor-only desktop preview (no effect on the headset build)
        var wallMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        wallMat.SetFloat("_Surface", 1); wallMat.SetFloat("_Blend", 0);
        wallMat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        wallMat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        wallMat.SetFloat("_ZWrite", 0);
        wallMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        wallMat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        wallMat.SetColor("_BaseColor", new Color(0.95f, 0.95f, 1f, 0.35f));
        AssetDatabase.DeleteAsset("Assets/Labs/Week10/WallPreviewMat.mat");
        AssetDatabase.CreateAsset(wallMat, "Assets/Labs/Week10/WallPreviewMat.mat");
        var prev = new GameObject("PassthroughDesktopPreview").AddComponent<PassthroughDesktopPreview>();
        prev.centerEye = center; prev.rigRoot = rig.transform; prev.occluderMaterial = occMat;
        prev.wallPreviewMaterial = wallMat; prev.floorMaterial = Mat("Floor", new Color(0.42f, 0.45f, 0.5f));
        SaveScene(s, "Lab10_Passthrough");
    }

    [MenuItem("XR Lab/Build/Week 10 - Lab10_InfoTags")]
    public static void BuildWeek10Tags()
    {
        var s = NewScene(keepCamera: false);
        XRRig(Vector3.zero);
        MRUKRoom();
        var tag = WorldCanvas("InfoTag", Vector3.zero, new Vector2(260, 110), 0.001f, new Color(0.05f, 0.1f, 0.2f, 0.85f));
        var txt = TmpText(tag.transform, "Label", "Title\nsubtitle", 28, new Vector2(250, 100), Vector2.zero);
        var tagPrefab = SavePrefab(tag.gameObject, "InfoTag");
        var tagger = new GameObject("EnvironmentalTagger").AddComponent<EnvironmentalTagger>();
        tagger.infoTagPrefab = tagPrefab;
        SaveScene(s, "Lab10_InfoTags");
    }
}
