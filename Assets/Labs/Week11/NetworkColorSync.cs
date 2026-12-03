using UnityEngine;
using Unity.Netcode;
 
public class NetworkColorSync : NetworkBehaviour
{
    private NetworkVariable<Color> syncedColor =
        new NetworkVariable<Color>(Color.white);
 
    private Renderer rend;
 
    void Awake()
    {
        rend = GetComponent<Renderer>();
    }
 
    public override void OnNetworkSpawn()
    {
        ApplyColor(syncedColor.Value);
        syncedColor.OnValueChanged += OnColorChanged;
    }
 
    public override void OnNetworkDespawn()
    {
        syncedColor.OnValueChanged -= OnColorChanged;
    }
 
    private void OnColorChanged(Color oldC, Color newC)
    {
        ApplyColor(newC);
    }
 
    private void ApplyColor(Color c)
    {
        if (rend != null) rend.material.color = c;
    }
 
    [ServerRpc(RequireOwnership = false)]
    public void RandomizeColorServerRpc()
    {
        // bright random colour so the change is easy to see in both windows
        syncedColor.Value = Random.ColorHSV(0f, 1f, 0.75f, 1f, 0.85f, 1f);
    }
 
    void OnGUI()
    {
        if (!IsSpawned) return;
        GUILayout.BeginArea(new Rect(20, 140, 230, 50));
        if (GUILayout.Button("Randomize Color"))
            RandomizeColorServerRpc();
        GUILayout.EndArea();
    }
}
