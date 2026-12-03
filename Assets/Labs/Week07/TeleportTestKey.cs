using UnityEngine;

// Week 7 Task 4 helper: press T to jump the XR Origin 5 m in one frame,
// producing the "physically impossible" pose change TrackingLossDetector should flag.
public class TeleportTestKey : MonoBehaviour
{
    public Transform xrOrigin;
    public Vector3 jump = new Vector3(0f, 0f, 5f);

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T)) Jump();
    }

    public void Jump()
    {
        if (xrOrigin != null) xrOrigin.position += jump;
    }
}
