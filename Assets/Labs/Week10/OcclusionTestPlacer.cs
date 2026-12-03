using System.Collections;
using System.Linq;
using Meta.XR.MRUtilityKit;
using UnityEngine;

// Week 10 Task 3 test rig: once MRUK has loaded the room, put the test cube so it
// straddles the wall in front of the viewer — half inside the room, half behind the wall.
// With EffectMesh using DepthOnlyOccluderMat, the half behind the wall must disappear.
public class OcclusionTestPlacer : MonoBehaviour
{
    public Transform testObject;
    public Transform viewer;

    IEnumerator Start()
    {
        while (MRUK.Instance == null || MRUK.Instance.GetCurrentRoom() == null) yield return null;
        yield return null; // let EffectMesh build its meshes first
        var room = MRUK.Instance.GetCurrentRoom();
        var walls = room.GetWallAnchors();
        var v = viewer != null ? viewer : Camera.main.transform;
        var wall = walls.OrderByDescending(w => Vector3.Dot((w.transform.position - v.position).normalized, v.forward)).First();
        Vector3 p = wall.transform.position;
        p.y = v.position.y;                                  // at eye height
        testObject.position = p;
        testObject.rotation = wall.transform.rotation;
        Debug.Log($"OcclusionTest: cube placed across wall '{wall.name}' at {p} (wall faces {wall.transform.forward})");
    }
}
