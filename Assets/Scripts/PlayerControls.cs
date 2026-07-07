using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    public float jumpHeight;
    public float fallRotation;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {

    }

    void OnJump(InputValue input)
    {
        if (input.isPressed)
        {
            Jump();
        }
    }

    void Jump()
    {
        // Always set the vertical velocity back to 0 before jumping
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpHeight, ForceMode.Impulse);
    }
}
