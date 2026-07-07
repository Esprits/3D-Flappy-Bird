using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    public float moveSpeed;
    public float rotationSpeed;
    public float fallRotation;
    public float jumpHeight;

    [Header("References")]
    public Transform orientation;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    void OnJump(InputValue input)
    {
        if (input.isPressed)
        {
            Jump();
        }
    }

    void MovePlayer()
    {
        Vector3 moveDirection = orientation.forward;
        rb.AddForce(moveDirection.normalized * moveSpeed, ForceMode.Force);

        transform.forward = Vector3.Slerp(transform.forward, moveDirection.normalized, Time.fixedDeltaTime * rotationSpeed);
    }

    void Jump()
    {
        // Always set the vertical velocity back to 0 before jumping
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpHeight, ForceMode.Impulse);
    }
}
