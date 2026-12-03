using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEngine;

public static partial class LabBuilder
{
    // ---------- Week 11 ----------
    static NetworkManager NetManager()
    {
        var nmGo = new GameObject("NetworkManager");
        var nm = nmGo.AddComponent<NetworkManager>();
        var utp = nmGo.AddComponent<UnityTransport>();
        nm.NetworkConfig = nm.NetworkConfig ?? new NetworkConfig();
        nm.NetworkConfig.NetworkTransport = utp;
        nmGo.AddComponent<NetworkLauncherUI>();
        nmGo.AddComponent<Lab11AutoClient>();
        return nm;
    }

    static void Markers()
    {
        Prim(PrimitiveType.Cylinder, "Marker_L", new Vector3(-2.5f, 0.6f, 3f), new Vector3(0.25f, 0.6f, 0.25f), Mat("Wall", new Color(0.7f, 0.66f, 0.6f)));
        Prim(PrimitiveType.Cylinder, "Marker_R", new Vector3(2.5f, 0.6f, 3f), new Vector3(0.25f, 0.6f, 0.25f), Mat("Orange", new Color(1f, 0.5f, 0.1f)));
    }

    [MenuItem("XR Lab/Build/Week 11 - Lab11_ColorSync")]
    public static void BuildWeek11ColorSync()
    {
        var s = NewScene();
        Camera.main.transform.SetPositionAndRotation(new Vector3(0, 1.6f, -3f), Quaternion.Euler(8, 0, 0));
        Floor(2f); Markers();
        NetManager();
        var cube = Prim(PrimitiveType.Cube, "ColorCube", new Vector3(0f, 1.1f, 1.2f), Vector3.one * 0.9f, Mat("NetCube", Color.white));
        cube.AddComponent<NetworkObject>();
        cube.AddComponent<NetworkColorSync>();
        SaveScene(s, "Lab11_ColorSync");
    }

    [MenuItem("XR Lab/Build/Week 11 - Lab11_SharedRoom")]
    public static void BuildWeek11SharedRoom()
    {
        var s = NewScene();
        var cam = Camera.main;
        cam.transform.SetPositionAndRotation(new Vector3(-1.2f, 1.6f, -3.5f), Quaternion.Euler(10, 10, 0));
        cam.gameObject.AddComponent<DesktopMover>();
        Floor(2f); Markers();
        var nm = NetManager();

        var avatar = Prim(PrimitiveType.Capsule, "PlayerAvatar", Vector3.zero, new Vector3(0.45f, 0.85f, 0.45f), Mat("Avatar", new Color(0.55f, 0.35f, 0.95f)));
        var arb = avatar.AddComponent<Rigidbody>(); arb.isKinematic = true;
        avatar.AddComponent<NetworkObject>();
        var nt = avatar.AddComponent<NetworkTransform>();
        nt.AuthorityMode = NetworkTransform.AuthorityModes.Owner;   // each player moves their own avatar
        avatar.AddComponent<PlayerAvatarDriver>();
        var avatarPrefab = SavePrefab(avatar, "PlayerAvatar");

        var list = AssetDatabase.FindAssets("t:NetworkPrefabsList").Select(g => AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(AssetDatabase.GUIDToAssetPath(g))).FirstOrDefault();
        if (list == null)
        {
            list = ScriptableObject.CreateInstance<NetworkPrefabsList>();
            AssetDatabase.CreateAsset(list, "Assets/DefaultNetworkPrefabs.asset");
        }
        if (!list.PrefabList.Any(p => p.Prefab == avatarPrefab)) list.Add(new NetworkPrefab { Prefab = avatarPrefab });
        EditorUtility.SetDirty(list);
        if (!nm.NetworkConfig.Prefabs.NetworkPrefabsLists.Contains(list)) nm.NetworkConfig.Prefabs.NetworkPrefabsLists.Add(list);
        nm.gameObject.AddComponent<AvatarSpawner>().playerAvatarPrefab = avatarPrefab.GetComponent<NetworkObject>();

        var crate = Prim(PrimitiveType.Cube, "PushableCrate", new Vector3(0f, 0.5f, 1.5f), Vector3.one, Mat("Crate", new Color(0.75f, 0.5f, 0.25f)));
        crate.AddComponent<Rigidbody>().mass = 3f;
        crate.AddComponent<NetworkObject>();
        crate.AddComponent<NetworkTransform>();
        crate.AddComponent<NetworkRigidbody>();
        crate.AddComponent<PushableCrateNetwork>();
        SaveScene(s, "Lab11_SharedRoom");
    }

    public static void BuildWeek11()
    {
        BuildWeek11ColorSync(); BuildWeek11SharedRoom();
        AssetDatabase.DeleteAsset("Assets/Scenes/Labs/Lab11_Network.unity");
        EditorBuildSettings.scenes = EditorBuildSettings.scenes.Where(x => !x.path.EndsWith("Lab11_Network.unity")).ToArray();
    }

    [MenuItem("XR Lab/Build/ALL (Weeks 1-11)")]
    public static void BuildAll()
    {
        BuildWeek1(); BuildWeek2Transform(); BuildWeek3Stereo(); BuildWeek3Vection();
        BuildWeek4Lifecycle(); BuildWeek4Grab(); BuildWeek5Interaction(); BuildWeek5Menu();
        BuildWeek6ThirdPerson(); BuildWeek6VR(); BuildWeek7Tracking(); BuildWeek7Anchors();
        BuildWeek9Perf(); BuildWeek9Audio(); BuildWeek10Passthrough(); BuildWeek10Tags(); BuildWeek11();
        Debug.Log("LAB_BUILD_ALL_DONE");
    }
}
