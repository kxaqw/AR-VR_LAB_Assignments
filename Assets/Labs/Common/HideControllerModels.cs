using UnityEngine;

// Desktop-capture helper: hides the controller models and rays of the XR rig and the
// XR Interaction Simulator's on-screen panel, so screenshots show only the scene.
public class HideControllerModels : MonoBehaviour
{
    public bool hideRays = true;

    void LateUpdate()
    {
        foreach (var r in GetComponentsInChildren<Renderer>(true))
        {
            if (r is LineRenderer && !hideRays) continue;
            if (r.enabled) r.enabled = false;
        }
        var sim = GameObject.Find("XR Interaction Simulator");
        if (sim) foreach (var c in sim.GetComponentsInChildren<Canvas>(true)) if (c.enabled) c.enabled = false;
    }
}
