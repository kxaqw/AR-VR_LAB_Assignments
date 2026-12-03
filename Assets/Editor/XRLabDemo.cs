using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Play-mode test drivers used while recording the lab evidence in the Editor (no headset).
// Selections go through XRInteractionManager - the same code path a controller grip/trigger
// uses - so the interactable's Select/Hover events fire exactly as they would in the Simulator.
public static class XRLabDemo
{
    static XRInteractionManager Mgr => Object.FindAnyObjectByType<XRInteractionManager>();
    static NearFarInteractor Right
    {
        get
        {
            var nf = Object.FindObjectsByType<NearFarInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .OrderByDescending(i => i.GetComponentsInParent<Transform>(true).Any(t => t.name.Contains("Right"))).First();
            for (var t = nf.transform; t != null; t = t.parent) if (!t.gameObject.activeSelf) t.gameObject.SetActive(true);
            if (!nf.enabled) nf.enabled = true;
            return nf;
        }
    }
    static T Get<T>(string name) where T : Component => GameObject.Find(name).GetComponent<T>();

    static void PauseNextFrame()
    {
        int frames = 0;
        void Tick() { if (++frames >= 3) { EditorApplication.update -= Tick; EditorApplication.isPaused = true; } }
        EditorApplication.update += Tick;
    }

    public static void Unpause() => EditorApplication.isPaused = false;

    // Week 3 Session 2 - same as changing the Speed parameter in the Animator's Parameters panel
    static void W3Speed(int v) { GameObject.Find("VectionCylinder").GetComponent<Animator>().SetInteger("Speed", v); Debug.Log("W3 Speed=" + v); }
    public static void W3Speed0() => W3Speed(0);
    public static void W3Speed1() => W3Speed(1);
    public static void W3Speed2() => W3Speed(2);

    // Week 4 Session 2
    public static void W4Grab() { Mgr.SelectEnter((IXRSelectInteractor)Right, Get<XRGrabInteractable>("GrabCube")); PauseNextFrame(); }
    public static void W4Release() { var g = Get<XRGrabInteractable>("GrabCube"); if (g.isSelected) Mgr.SelectExit((IXRSelectInteractor)Right, g); }
    public static void W4BreakUndo()
    {
        var g = Get<XRGrabInteractable>("GrabCube");
        g.selectExited.SetPersistentListenerState(0, UnityEventCallState.Off);   // runtime only - mimics removing the wiring
        Debug.Log("W4: Select Exited -> OnReleased wiring disabled for this Play session");
    }
    public static void W4FixUndo() => Get<XRGrabInteractable>("GrabCube").selectExited.SetPersistentListenerState(0, UnityEventCallState.RuntimeOnly);

    // Week 5 Session 1
    // Pause first, then raise the event: the manager would otherwise drop the hover/select on the
    // next frame because the simulated ray is not physically aimed at the target.
    static void Frozen(System.Action a)
    {
        EditorApplication.isPaused = true;
        a();
        var gv = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
        foreach (var w in Resources.FindObjectsOfTypeAll(gv)) ((EditorWindow)w).Repaint();
    }
    public static void W5HoverFar() => Frozen(() => Mgr.HoverEnter((IXRHoverInteractor)Right, Get<XRSimpleInteractable>("FarTarget")));
    public static void W5SelectFar() => Frozen(() => Mgr.SelectEnter((IXRSelectInteractor)Right, Get<XRSimpleInteractable>("FarTarget")));
    public static void W5HoverNear() => Frozen(() => Mgr.HoverEnter((IXRHoverInteractor)Right, Get<XRSimpleInteractable>("NearTarget")));
    public static void W5SelectNear() => Frozen(() => Mgr.SelectEnter((IXRSelectInteractor)Right, Get<XRSimpleInteractable>("NearTarget")));
    public static void W5ClearFar() => Frozen(() => { var t = Get<XRSimpleInteractable>("FarTarget"); if (t.isSelected) Mgr.SelectExit((IXRSelectInteractor)Right, t); if (t.isHovered) Mgr.HoverExit((IXRHoverInteractor)Right, t); });

    // Week 5 Session 2 - press the three buttons (Button.onClick is what a UI ray click invokes)
    public static void W5ClickChangeColor() => Get<Button>("ChangeColorButton").onClick.Invoke();
    public static void W5ClickSpawn() => Get<Button>("SpawnObjectButton").onClick.Invoke();
    public static void W5ClickReset() => Get<Button>("ResetSceneButton").onClick.Invoke();
    static void W5Mode(MenuAttachmentSwitcher.Mode m) { var s = Object.FindAnyObjectByType<MenuAttachmentSwitcher>(); s.mode = m; s.Apply(); }
    public static void W5World() => W5Mode(MenuAttachmentSwitcher.Mode.WorldLocked);
    public static void W5Hand() => W5Mode(MenuAttachmentSwitcher.Mode.HandLocked);
    public static void W5Head() => W5Mode(MenuAttachmentSwitcher.Mode.HeadLocked);

    // Week 6
    public static void W6PushTest() => Object.FindAnyObjectByType<CratePushTest>().Run();
    public static void W6MoveForward()
    {
        var origin = GameObject.Find("XR Origin (XR Rig)").transform;
        double end = EditorApplication.timeSinceStartup + 1.2;
        void Tick()
        {
            if (EditorApplication.timeSinceStartup > end) { EditorApplication.update -= Tick; EditorApplication.isPaused = true; return; }
            origin.position += origin.forward * 0.03f;   // ~1.5-2 m/s, like continuous move
        }
        EditorApplication.update += Tick;
    }
    public static void W6VignetteOff() => Object.FindAnyObjectByType<ComfortVignette>().enabled = false;

    // Week 7
    public static void W7Jump() => Object.FindAnyObjectByType<TeleportTestKey>().Jump();
    public static void W73DofOn() => Object.FindAnyObjectByType<ThreeDofSimulator>().simulate3Dof = true;
    public static void W73DofOff() => Object.FindAnyObjectByType<ThreeDofSimulator>().simulate3Dof = false;
    public static void W7PlaceFloorAndWall()
    {
        var placer = Object.FindAnyObjectByType<SurfacePlacer>();
        var cam = placer.rayCamera.transform;
        placer.PlaceFromRay(new Ray(cam.position, (cam.forward + Vector3.down * 1.2f).normalized));   // floor
        placer.PlaceFromRay(new Ray(cam.position, cam.forward));                                       // wall ahead
        placer.PlaceFromRay(new Ray(cam.position, Quaternion.Euler(0, 70, 0) * cam.forward));          // side wall
    }

    // Week 11 - same calls the NetworkLauncherUI / NetworkColorSync buttons make
    public static void W11Host()
    {
        var t = Unity.Netcode.NetworkManager.Singleton.GetComponent<Unity.Netcode.Transports.UTP.UnityTransport>();
        t.SetConnectionData("127.0.0.1", 7777);
        Debug.Log("W11 StartHost -> " + Unity.Netcode.NetworkManager.Singleton.StartHost());
    }
    public static void W11RandomColor() => Object.FindAnyObjectByType<NetworkColorSync>().RandomizeColorServerRpc();
    public static void W11Status()
    {
        var nm = Unity.Netcode.NetworkManager.Singleton;
        Debug.Log($"W11 status host={nm.IsHost} server={nm.IsServer} clients={(nm.IsServer ? nm.ConnectedClientsIds.Count : -1)} avatars={Object.FindObjectsByType<PlayerAvatarDriver>(FindObjectsSortMode.None).Length}");
    }

    // Week 11 - host walks its avatar (camera) into the crate
    public static void W11HostWalk()
    {
        var cam = Camera.main.transform;
        var crate = GameObject.Find("PushableCrate").transform;
        Vector3 start = cam.position;
        Vector3 target = new Vector3(crate.position.x, cam.position.y, crate.position.z + 0.2f);
        cam.rotation = Quaternion.LookRotation(new Vector3(target.x - start.x, 0, target.z - start.z));
        double t0 = EditorApplication.timeSinceStartup;
        EditorApplication.CallbackFunction step = null;
        step = () =>
        {
            float k = (float)((EditorApplication.timeSinceStartup - t0) / 2.5);
            if (!EditorApplication.isPlaying || k >= 1f) { EditorApplication.update -= step; Debug.Log($"W11 walk done crate at {crate.position}"); return; }
            cam.position = Vector3.Lerp(start, target, k);
        };
        EditorApplication.update += step;
    }
    public static void W11HostView()
    {
        var cam = Camera.main.transform;
        cam.SetPositionAndRotation(new Vector3(-2.6f, 1.9f, -2.2f), Quaternion.Euler(18, 38, 0));
    }

    public static void RigY(string y)
    {
        var ovr = Object.FindAnyObjectByType<OVRCameraRig>();
        if (ovr) { var p = ovr.transform.position; ovr.transform.position = new Vector3(p.x, float.Parse(y, System.Globalization.CultureInfo.InvariantCulture), p.z); }
    }
    public static void W10Walls(string on) => PassthroughDesktopPreview.Instance.SetWalls(on == "1");

    public static void W10SideView()
    {
        var rig = Object.FindAnyObjectByType<OVRCameraRig>().transform;
        var cube = GameObject.Find("OcclusionTestCube").transform;
        Vector3 c = cube.position; Vector3 toRoom = new Vector3(-c.x, 0, -c.z).normalized;
        Vector3 side = Vector3.Cross(Vector3.up, toRoom);
        Vector3 pos = c + toRoom * 1.6f + side * 1.1f; pos.y = 1.6f;
        rig.position = pos;
        Vector3 look = c - pos; look.y = 0;
        rig.rotation = Quaternion.LookRotation(look);
    }

    public static void W9CombineNow()
    {
        StaticBatchingUtility.Combine(GameObject.Find("StaticProps"));
        StaticBatchingUtility.Combine(GameObject.Find("Table"));
        var ps = Object.FindAnyObjectByType<PerfSampler>(); if (!ps.label.StartsWith("Baked")) ps.label = "Static batching";
        Debug.Log("W9 combined");
    }

    // Week 9
    static void W9Cond(bool audio, bool haptics)
    {
        var crate = GameObject.Find("TestCrate");
        crate.GetComponent<AudioCue>().enabled = audio;
        crate.GetComponent<ControllerHaptics>().enabled = haptics;
        Debug.Log($"W9 condition: AudioCue={(audio ? "on" : "off")} ControllerHaptics={(haptics ? "on" : "off")}");
    }
    public static void W9Neither() => W9Cond(false, false);
    public static void W9AudioOnly() => W9Cond(true, false);
    public static void W9Both() => W9Cond(true, true);
    public static void W9ReleaseCrate() { var g = Get<XRGrabInteractable>("TestCrate"); if (g.isSelected) Mgr.SelectExit((IXRSelectInteractor)Right, g); }
    public static void W9SelectCrate() { Mgr.SelectEnter((IXRSelectInteractor)Right, Get<XRGrabInteractable>("TestCrate")); }
}
