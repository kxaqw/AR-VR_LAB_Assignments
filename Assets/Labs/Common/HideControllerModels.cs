using UnityEngine;

// Desktop-capture helper: hides the controller/hand models of the XR rig (the rays stay visible),
// so screenshots show the scene rather than the simulator's controller meshes.
public class HideControllerModels : MonoBehaviour
{
    public bool hideRays = false;

    void LateUpdate()
    {
        foreach (var r in GetComponentsInChildren<Renderer>(true))
        {
            if (r is LineRenderer && !hideRays) continue;
            if (r.enabled) r.enabled = false;
        }
    }
}
