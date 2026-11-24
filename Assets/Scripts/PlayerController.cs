using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private float speed = 8f;
    private float horizontalInput;
    private PlayerInput playerInput;
    private InputAction moveAction;
    [SerializeField] private Transform orientation;
    private bool isGrounded;
    private Transform GroundCheck;
    private Vector3 GroundCheckSize;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(horizontalInput * speed, rb.linearVelocity.y, 0 );
    }
    void Update()
    {
        horizontalInput = moveAction.ReadValue<Vector2>().x;

        UpdateOrientation();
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
}
