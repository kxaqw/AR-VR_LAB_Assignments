using UnityEngine;

// Week 7 Task 3: desktop-testable placement. Casts a ray from the camera (mouse
// position in the Editor) against the EffectMesh colliders and spawns content
// flush with the hit surface. Press P or left-click to place.
public class SurfacePlacer : MonoBehaviour
{
    public Camera rayCamera;
    public AnchorPersistence anchors;     // Task 4: placement goes through the anchor saver
    public GameObject fallbackPrefab;     // used if anchors is not assigned
    public float maxDistance = 20f;

    void Start()
    {
        if (anchors != null) anchors.LoadSavedAnchor();   // Task 4: reload at startup
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P) || Input.GetMouseButtonDown(0))
        {
            var cam = rayCamera != null ? rayCamera : Camera.main;
            PlaceFromRay(cam.ScreenPointToRay(Input.mousePosition));
        }
    }

    public bool PlaceFromRay(Ray ray)
    {
        if (!Physics.Raycast(ray, out var hit, maxDistance)) return false;
        // Orient the object's up axis to the surface normal so it sits flush.
        Quaternion rot = Quaternion.FromToRotation(Vector3.up, hit.normal);
        Vector3 pos = hit.point;
        if (anchors != null) anchors.CreateAndSaveAnchor(pos, rot);
        else if (fallbackPrefab != null) Instantiate(fallbackPrefab, pos, rot);
        Debug.Log($"SurfacePlacer: placed on '{hit.collider.name}' at {pos} normal {hit.normal}");
        return true;
    }
}
