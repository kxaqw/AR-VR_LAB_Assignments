using UnityEngine;

// Week 11 helper: lets a desktop instance move its camera (WASD + Q/E turn) so
// PlayerAvatarDriver has something to follow. Only reads input while the window has focus.
public class DesktopMover : MonoBehaviour
{
    public float speed = 2.5f;
    public float turnSpeed = 90f;

    void Update()
    {
        if (!Application.isFocused) return;
        float h = Input.GetAxisRaw("Horizontal"), v = Input.GetAxisRaw("Vertical");
        Vector3 f = transform.forward; f.y = 0; f.Normalize();
        Vector3 r = transform.right; r.y = 0; r.Normalize();
        transform.position += (f * v + r * h) * speed * Time.deltaTime;
        float turn = (Input.GetKey(KeyCode.E) ? 1 : 0) - (Input.GetKey(KeyCode.Q) ? 1 : 0);
        transform.Rotate(0f, turn * turnSpeed * Time.deltaTime, 0f, Space.World);
    }
}
