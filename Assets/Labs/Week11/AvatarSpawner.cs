using UnityEngine;
using Unity.Netcode;

// Week 11 Session 2 Task 2: the server spawns one PlayerAvatar per connected client,
// owned by that client (InstantiateAndSpawn with ownerClientId).
public class AvatarSpawner : MonoBehaviour
{
    public NetworkObject playerAvatarPrefab;

    void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
    }

    void OnClientConnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        playerAvatarPrefab.InstantiateAndSpawn(NetworkManager.Singleton, ownerClientId: clientId);
        Debug.Log($"AvatarSpawner: spawned avatar for client {clientId}");
    }
}
