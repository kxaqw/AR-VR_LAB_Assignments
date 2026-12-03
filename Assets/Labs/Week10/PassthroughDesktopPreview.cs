using System.Collections;
using Meta.XR.MRUtilityKit;
using UnityEngine;
using UnityEngine.XR;

// Week 10 desktop preview. On the Quest the transparent clear colour shows the passthrough
// camera feed. In the Editor there is no feed, so this script (Editor only, no headset):
//  - fills the background with a sky colour as a stand-in for the real room video,
//  - lifts the rig to standing eye height (1.6 m),
//  - draws a floor inside the room so the scene has a reference,
//  - W toggles the room walls between the real depth-only occluder and a see-through preview.
public class PassthroughDesktopPreview : MonoBehaviour
{
    public Camera centerEye;
    public Transform rigRoot;
    public Material occluderMaterial;
    public Material wallPreviewMaterial;
    public Material floorMaterial;
    public static PassthroughDesktopPreview Instance;
    bool active, showWalls;

    void Awake() { Instance = this; }

    IEnumerator Start()
    {
        active = Application.isEditor && !XRSettings.isDeviceActive;
        if (!active) yield break;
        centerEye.clearFlags = CameraClearFlags.SolidColor;
        centerEye.backgroundColor = new Color(0.42f, 0.62f, 0.86f, 1f);
        rigRoot.position = new Vector3(rigRoot.position.x, 1.6f, rigRoot.position.z);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "PreviewFloor";
        floor.transform.position = new Vector3(0, 0.003f, 0);
        floor.transform.localScale = Vector3.one * 3f;
        Destroy(floor.GetComponent<Collider>());
        floor.GetComponent<Renderer>().sharedMaterial = floorMaterial;
        while (MRUK.Instance == null || MRUK.Instance.GetCurrentRoom() == null) yield return null;
        yield return null;
        SetWalls(false);
    }

    void Update()
    {
        if (active && Input.GetKeyDown(KeyCode.W)) SetWalls(!showWalls);
    }

    public void SetWalls(bool show)
    {
        showWalls = show;
        foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            if (r.sharedMaterial == occluderMaterial || r.sharedMaterial == wallPreviewMaterial)
                r.sharedMaterial = show ? wallPreviewMaterial : occluderMaterial;
    }

    void OnGUI()
    {
        if (!active) return;
        LabHud.Set("Desktop preview (no headset): sky colour = passthrough video\n" + (showWalls ? "Walls: shown as see-through preview" : "Walls: DEPTH-ONLY occluder (invisible)"));
        return;
        GUI.Box(new Rect(10, 10, 430, 46), "");
        GUI.Label(new Rect(20, 14, 420, 20), "Desktop preview: sky colour = where the passthrough video appears");
        GUI.Label(new Rect(20, 32, 420, 20), showWalls ? "Walls: VISIBLE preview   |   W = depth-only" : "Walls: DEPTH-ONLY (invisible)   |   W = show walls");
    }
}
