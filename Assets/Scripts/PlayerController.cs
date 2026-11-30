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

    private bool isGrounded;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector3 groundCheckSize;
    [SerializeField] private LayerMask groundLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
    }

    void FixedUpdate()
    {
        CheckGround();

        if (jumpRequested)
        {
            if (isGrounded)
            {
              rb.AddForce (Vector3.up * jumpForce, ForceMode.Impulse);  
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
