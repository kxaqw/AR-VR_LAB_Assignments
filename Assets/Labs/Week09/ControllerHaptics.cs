using UnityEngine;
using UnityEngine.XR;
 
public class ControllerHaptics : MonoBehaviour
{
    public XRNode controllerNode = XRNode.RightHand;
    public float amplitude = 0.6f;
    public float duration = 0.15f;
 
    // Wire this to the SAME interaction event as AudioCue.PlayCue().
    public void PlayHapticPulse()
    {
        // UnityEvents still call methods on a disabled component, so the A/B test
        // (unticking the component) only works with this guard.
        if (!isActiveAndEnabled) return;
        var device = InputDevices.GetDeviceAtXRNode(controllerNode);
        if (!device.isValid) return;
 
        if (device.TryGetHapticCapabilities(out var caps) && caps.supportsImpulse)
        {
            device.SendHapticImpulse(0, amplitude, duration);
        }
    }
}
