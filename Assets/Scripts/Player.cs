using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveForce = 10f;
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float jumpingForce = 5f;

    private Rigidbody rb;
    private Vector2 movementInput;
    private bool isTouchingFloor;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Inputs();
        CheckGround();
    }

    private void FixedUpdate()
    {
        Movement();
    }

    private void Inputs()
    {
        movementInput = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
            movementInput.x += 1;

        if (Keyboard.current.sKey.isPressed)
            movementInput.x -= 1;

        if (Keyboard.current.dKey.isPressed)
            movementInput.y -= 1;

        if (Keyboard.current.aKey.isPressed)
            movementInput.y += 1;

        movementInput = movementInput.normalized;

        if (Keyboard.current.spaceKey.isPressed && isTouchingFloor == true)
        {
            Jump();
        }
    }

    private void Movement()
    {
        Vector3 movement = new Vector3(movementInput.x, 0f, movementInput.y);

        rb.AddForce(movement * moveForce, ForceMode.Force);

        Vector3 velocity = rb.linearVelocity;

        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

        if (horizontalVelocity.magnitude > maxSpeed)
        {
            horizontalVelocity =
                horizontalVelocity.normalized * maxSpeed;

            rb.linearVelocity = new Vector3(horizontalVelocity.x, velocity.y, horizontalVelocity.z);
        }
    }

    private void Jump()
    {
        Vector3 jumpForce = new Vector3 (0f, jumpingForce, 0f);
        
        rb.AddForce(jumpForce);
        isTouchingFloor = false;
    }

    private void CheckGround()
    {
        isTouchingFloor = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
    }
}