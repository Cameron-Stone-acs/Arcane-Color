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
    [SerializeField] private float move_Acceleration;
    [SerializeField] private float max_Speed;
    [SerializeField] private float jump_Height;
    [SerializeField] private float grounded_Drag;
    [SerializeField] private float air_Drag;
    [SerializeField] private float max_Speed_Drag;


    private float move_Forward_Amount;
    private float move_Strafe_Amount;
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
        move_Forward_Amount = moveAction.ReadValue<Vector2>().y;
        move_Strafe_Amount = moveAction.ReadValue<Vector2>().x;

        if (jumpAction.WasPressedThisFrame() && gd.isGrounded) jump = 1f;

        movement = transform.forward * move_Forward_Amount + transform.right * move_Strafe_Amount;

        Velocity = rb.linearVelocity;
    }

    private void FixedUpdate()
    {
        rb.AddForce(movement * move_Acceleration * Time.fixedDeltaTime);

        if (jump == 1f)
        {
            rb.AddForce(transform.up * jump * jump_Height);
            jump = 0f;
        }

        if (gd.isGrounded && Velocity.x + Velocity.z < -0.5f && Velocity.x + Velocity.z > 0.5) rb.AddForce(new Vector3(Velocity.x * -grounded_Drag, 0, Velocity.z * -grounded_Drag));
        else rb.AddForce(new Vector3(Velocity.x * -air_Drag, 0, Velocity.z * -air_Drag));
        if (Velocity.x + Velocity.z > max_Speed) rb.AddForce(new Vector3(movement.x * -max_Speed_Drag, 0f, movement.z * -max_Speed_Drag));
        if ((Velocity.x + Velocity.z > -0.05f && Velocity.x + Velocity.z < 0.05) && movement == Vector3.zero) rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);

    }
}
