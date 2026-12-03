using UnityEngine;

// Week 4 extension: scales the object up and down smoothly, frame-rate independent.
public class Pulser : MonoBehaviour
{
    public float pulseAmount = 0.15f;
    public float pulseSpeed = 1.5f;
    private Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        float k = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = baseScale * k;
    }
}
