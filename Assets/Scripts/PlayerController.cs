using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private float speed = 8f;
    private float horizontalInput;
    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;
    [SerializeField] private float jumpForce = 6.5f;
    private bool jumpRequested;
    [SerializeField] private float fallMultiplier = 2f;
    [SerializeField] private Transform orientation;
    private int jumpsRemaining;
    [SerializeField] private int maxJumps = 2;

    private bool isGrounded;
    private bool wasGrounded;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector3 groundCheckSize;
    [SerializeField] private LayerMask groundLayer;
    

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
        jumpsRemaining = Mathf.Max(1, maxJumps);
    }

    void FixedUpdate()
    {
        CheckGround();

        //Reset jumps when the player lands on the ground
        if(!wasGrounded && isGrounded)
        {
            jumpsRemaining = Mathf.Max(1, maxJumps);
        }
        wasGrounded = isGrounded;

        if (jumpRequested)
        {
            if (jumpsRemaining > 0)
            {
                rb.linearVelocity = new Vector3 (rb.linearVelocity.x, 0, rb.linearVelocity.z);
                rb.AddForce (Vector3.up *jumpForce, ForceMode.Impulse);
                jumpsRemaining--;
            }
            jumpRequested = false;
        } 
        IncreaseGravity();
        
        rb.linearVelocity = new Vector3(horizontalInput * speed, rb.linearVelocity.y, 0 );
    }
    void Update()
    {
        horizontalInput = moveAction.ReadValue<Vector2>().x;

        UpdateOrientation();

        if (jumpAction.WasPressedThisFrame())
        {
            jumpRequested = true;
        }
    }

    void UpdateOrientation()
    {
        //Voltea al personaje 180° sobre el eje Y.
        if(horizontalInput < 0)
        {
            orientation.localRotation = Quaternion.Euler(0, 180, 0);
        }
        else if(horizontalInput > 0)
        {
            orientation.localRotation = Quaternion.Euler(0,0,0);
        }
    }

    void CheckGround()
    {
        isGrounded = Physics.CheckBox(
            groundCheck.position,
            groundCheckSize/2,
            groundCheck.rotation,
            groundLayer
        );
    }
    // Increases the gravitational force applied to the player.
    void IncreaseGravity()
    {
        if(!isGrounded && rb.linearVelocity.y < 0)
        {
            rb.AddForce(Physics.gravity * (fallMultiplier - 1), ForceMode.Acceleration);
        }
    }

}
