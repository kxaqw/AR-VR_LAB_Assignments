using UnityEngine;
 
public class TrackingLossDetector : MonoBehaviour
{
    public Transform trackedCamera;
    public float maxPlausibleSpeed = 8f; // m/s -- faster than a human head moves
 
    private Vector3 lastPosition;
    private bool hasLastPosition;
 
    void Update()
    {
        if (trackedCamera == null) return;
 
        if (hasLastPosition)
        {
            float delta = (trackedCamera.position - lastPosition).magnitude;
            float speed = delta / Time.deltaTime;
            if (speed > maxPlausibleSpeed)
            {
                string msg = $"Possible tracking loss: " +
                    $"implied speed {speed:F1} m/s this frame.";
                Debug.LogWarning(msg);
            }
        }
 
        lastPosition = trackedCamera.position;
        hasLastPosition = true;
    }
}
