using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private InputAction moveAction;
    [SerializeField] private InputAction jumpAction;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GroundCheck gd;

    [Header("Base Settings")] //these values do not change during gameplay
    [SerializeField] private float moveAcceleration;
    [SerializeField] private float maxSpeed;
    [SerializeField] private float jumpHeight;
    [SerializeField] private float groundedDrag;
    [SerializeField] private float airDrag;
    [SerializeField] private float maxSpeedDrag;


    private float moveForwardAmount;
    private float moveStrafeAmount;
    private float jump;

    private Vector3 movement;

    public Vector3 Velocity;

    void Awake()
    {
        moveAction = actions.FindAction("Move");
        jumpAction = actions.FindAction("Jump");
    }

    void Update()
    {
        moveForwardAmount = moveAction.ReadValue<Vector2>().y;
        moveStrafeAmount = moveAction.ReadValue<Vector2>().x;

        if (jumpAction.WasPressedThisFrame() && gd.isGrounded) jump = 1f;

        movement = transform.forward * moveForwardAmount + transform.right * moveStrafeAmount;

        Velocity = rb.linearVelocity;
    }

    private void FixedUpdate()
    {
        rb.AddForce(movement * moveAcceleration * Time.fixedDeltaTime);

        if (jump == 1f)
        {
            rb.AddForce(transform.up * jump * jumpHeight);
            jump = 0f;
        }

        if (gd.isGrounded && Velocity.x + Velocity.z < -0.5f && Velocity.x + Velocity.z > 0.5) rb.AddForce(new Vector3(Velocity.x * -groundedDrag, 0, Velocity.z * -groundedDrag));
        else rb.AddForce(new Vector3(Velocity.x * -airDrag,0, Velocity.z * -airDrag));
        if (Velocity.x + Velocity.z > maxSpeed) rb.AddForce(new Vector3(movement.x * -maxSpeedDrag, 0f, movement.z * -maxSpeedDrag));
        if ((Velocity.x + Velocity.z > -0.05f && Velocity.x + Velocity.z < 0.05) && movement == Vector3.zero) rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);

    }
}
