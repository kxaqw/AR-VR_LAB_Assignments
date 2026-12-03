using UnityEngine;
using TMPro;
using Meta.XR.MRUtilityKit;
 
public class EnvironmentalTagger : MonoBehaviour
{
    public GameObject infoTagPrefab;
 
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
        if (room == null) return;
 
        var floor = room.GetFloorAnchor();
        if (floor != null)
        {
            SpawnTag(floor.transform.position + Vector3.up * 0.4f,
                "Floor", "room footprint tracked");
        }
 
        var walls = room.GetWallAnchors();
        foreach (var wall in walls)
        {
            SpawnTag(wall.transform.position,
                "Wall", "est. heat-loss: moderate");
        }
 
        Debug.Log($"EnvironmentalTagger: placed 1 floor tag and {walls.Count} wall tag(s).");
    }
 
    void SpawnTag(Vector3 position, string title, string subtitle)
    {
        if (infoTagPrefab == null) return;
        var go = Instantiate(infoTagPrefab, position, Quaternion.identity);
        // Task 3: billboard once at spawn time so the text faces the viewer.
        var cam = Camera.main;
        if (cam != null)
        {
            go.transform.LookAt(cam.transform.position);
            go.transform.Rotate(0f, 180f, 0f);
        }
        var texts = go.GetComponentsInChildren<TMP_Text>();
        if (texts.Length > 0) texts[0].text = $"{title}\n{subtitle}";
    }
}
