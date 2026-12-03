using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEngine;

public static partial class LabBuilder
{
    // ---------- Week 11 (Sessions 1 + 2 share one scene) ----------
    [MenuItem("XR Lab/Build/Week 11 - Lab11_Network")]
    public static void BuildWeek11()
    {
        var s = NewScene();
        var cam = Camera.main;
        cam.transform.SetPositionAndRotation(new Vector3(0, 1.6f, -3.5f), Quaternion.Euler(10, 0, 0));
        cam.gameObject.AddComponent<DesktopMover>();
        Floor(2f);

        // Session 1 Task 2 - NetworkManager + Unity Transport + launcher UI
        var nmGo = new GameObject("NetworkManager");
        var nm = nmGo.AddComponent<NetworkManager>();
        var utp = nmGo.AddComponent<UnityTransport>();
        nm.NetworkConfig = nm.NetworkConfig ?? new NetworkConfig();
        nm.NetworkConfig.NetworkTransport = utp;
        nmGo.AddComponent<NetworkLauncherUI>();

        // Session 1 Task 4 - scene-placed networked cube with a synced colour
        var cube = Prim(PrimitiveType.Cube, "ColorCube", new Vector3(-1f, 1f, 1.5f), Vector3.one * 0.6f, Mat("NetCube", Color.white));
        cube.AddComponent<NetworkObject>();
        cube.AddComponent<NetworkColorSync>();

        // Session 2 Task 1 - PlayerAvatar prefab
        var avatar = Prim(PrimitiveType.Capsule, "PlayerAvatar", Vector3.zero, new Vector3(0.45f, 0.85f, 0.45f), Mat("Avatar", new Color(0.55f, 0.35f, 0.95f)));
        var arb = avatar.AddComponent<Rigidbody>(); arb.isKinematic = true;
        avatar.AddComponent<NetworkObject>();
        avatar.AddComponent<NetworkTransform>();
        avatar.AddComponent<PlayerAvatarDriver>();
        var avatarPrefab = SavePrefab(avatar, "PlayerAvatar");

        // Register the prefab in the network prefab list used by this NetworkManager
        var list = AssetDatabase.FindAssets("t:NetworkPrefabsList").Select(g => AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(AssetDatabase.GUIDToAssetPath(g))).FirstOrDefault();
        if (list == null)
        {
            list = ScriptableObject.CreateInstance<NetworkPrefabsList>();
            AssetDatabase.CreateAsset(list, "Assets/DefaultNetworkPrefabs.asset");
        }
        if (!list.PrefabList.Any(p => p.Prefab == avatarPrefab)) list.Add(new NetworkPrefab { Prefab = avatarPrefab });
        EditorUtility.SetDirty(list);
        if (!nm.NetworkConfig.Prefabs.NetworkPrefabsLists.Contains(list)) nm.NetworkConfig.Prefabs.NetworkPrefabsLists.Add(list);

        // Session 2 Task 2 - spawner
        var spawner = nmGo.AddComponent<AvatarSpawner>();
        spawner.playerAvatarPrefab = avatarPrefab.GetComponent<NetworkObject>();

        // Session 2 Task 3 - shared pushable crate
        var crate = Prim(PrimitiveType.Cube, "PushableCrate", new Vector3(1.2f, 0.5f, 1.5f), Vector3.one, Mat("Crate", new Color(0.75f, 0.5f, 0.25f)));
        crate.AddComponent<Rigidbody>().mass = 3f;
        crate.AddComponent<NetworkObject>();
        crate.AddComponent<NetworkTransform>();
        crate.AddComponent<PushableCrateNetwork>();
        SaveScene(s, "Lab11_Network");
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
