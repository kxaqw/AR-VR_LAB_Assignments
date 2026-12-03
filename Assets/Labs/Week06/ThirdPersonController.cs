using UnityEngine;
 
[RequireComponent(typeof(Rigidbody))]
public class ThirdPersonController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 6f;
    public Transform cameraTransform;
    public LayerMask groundMask;
 
    private Rigidbody rb;
    private bool isGrounded;
    private bool jumpRequested;
 
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
 
    void Update()
    {
        // Input is polled every RENDER frame, here in Update() --
        // but it is only ever APPLIED to the Rigidbody inside
        // FixedUpdate(), on the physics clock. See the diagram.
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }
    }
 
    void FixedUpdate()
    {
        isGrounded = Physics.CheckSphere(
            transform.position - new Vector3(0f, 1f, 0f), 0.15f, groundMask);
 
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
 
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();
 
        Vector3 moveDir = camForward * v + camRight * h;
        if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();
 
        Vector3 flatVelocity = moveDir * moveSpeed;
        rb.linearVelocity = new Vector3(
            flatVelocity.x, rb.linearVelocity.y, flatVelocity.z);
 
        if (moveDir.sqrMagnitude > 0.01f)
        {
            transform.forward = moveDir;
        }
 
        if (jumpRequested)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            jumpRequested = false;
        }
    }
}
