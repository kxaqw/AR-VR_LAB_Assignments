using UnityEngine;
 
public class ThreeDofSimulator : MonoBehaviour
{
    public Transform xrRig;      // the object that actually MOVES (XR Origin)
    public bool simulate3Dof = false;
 
    private Vector3 lockedPosition;
    private bool hasLockedPosition;
 
    void Update()
    {
        if (xrRig == null) return;
 
        if (simulate3Dof)
        {
            if (!hasLockedPosition)
            {
                lockedPosition = xrRig.position;
                hasLockedPosition = true;
            }
            // Rotation still comes through untouched -- only position is frozen.
            xrRig.position = lockedPosition;
        }
        else
        {
            hasLockedPosition = false;
        }
    }
}
