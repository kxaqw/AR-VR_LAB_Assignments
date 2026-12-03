using UnityEngine;
using Meta.XR.MRUtilityKit;
 
public class SceneQuery : MonoBehaviour
{
    public GameObject floorMarkerPrefab;
 
    // Fix: the lab version subscribed in OnEnable(), which can run before MRUK's own Awake()
    // (MRUK.Instance == null -> NullReferenceException). Start() runs after every Awake(), and
    // RegisterSceneLoadedCallback also fires if the room has already finished loading.
    void Start()
    {
        MRUK.Instance.RegisterSceneLoadedCallback(OnSceneLoaded);
    }
 
    void OnDisable()
    {
        if (MRUK.Instance != null)
            MRUK.Instance.SceneLoadedEvent.RemoveListener(OnSceneLoaded);
    }
 
    void OnSceneLoaded()
    {
        var room = MRUK.Instance.GetCurrentRoom();
        if (room == null)
        {
            Debug.LogWarning("SceneQuery: no room loaded.");
            return;
        }
 
        var floor = room.GetFloorAnchor();
        var walls = room.GetWallAnchors();
 
        Debug.Log($"SceneQuery: found {walls.Count} wall anchor(s).");
 
        if (floor != null && floorMarkerPrefab != null)
        {
            Vector3 floorPos = floor.transform.position;
            Instantiate(floorMarkerPrefab, floorPos, Quaternion.identity);
            Debug.Log($"SceneQuery: floor marker placed at {floorPos}.");
        }
    }
}
