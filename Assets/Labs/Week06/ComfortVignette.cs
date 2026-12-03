using UnityEngine;
 
public class ComfortVignette : MonoBehaviour
{
    public Transform trackedOrigin;    // your XR Origin (or its Camera)
    public CanvasGroup vignetteGroup;  // CanvasGroup on the edge-bar Canvas
    public float speedThreshold = 0.05f; // m/s of SUSTAINED motion to react to
    public float fadeSpeed = 4f;
 
    private Vector3 lastPosition;
    private float targetAlpha;
 
    void Start()
    {
        lastPosition = trackedOrigin.position;
    }
 
    void Update()
    {
        float delta = (trackedOrigin.position - lastPosition).magnitude;
        float speed = delta / Time.deltaTime;
        lastPosition = trackedOrigin.position;
 
        targetAlpha = speed > speedThreshold ? 1f : 0f;
        vignetteGroup.alpha = Mathf.MoveTowards(
            vignetteGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
    }
}
