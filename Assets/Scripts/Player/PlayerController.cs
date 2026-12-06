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
    [SerializeField] public const float default_Move_Acceleration = 1000;
    [SerializeField] public const float max_Speed = 100;
    [SerializeField] public const float default_Jump_Height = 250;
    [SerializeField] public const float default_Grounded_Drag = 5;
    [SerializeField] public const float air_Drag = 2;
    [SerializeField] public const float max_Speed_Drag = 5;

    [Header("Settings changed by other scripts")]
    [SerializeField] public float move_Acceleration;
    [SerializeField] public float jump_Height;
    [SerializeField] public float grounded_Drag;

    private float move_Forward_Amount;
    private float move_Strafe_Amount;
    private float jump;

    private Vector3 movement;

    private Vector3 Velocity;
    public float absolute_Velocity;

    void Awake()
    {
        move_Acceleration = default_Move_Acceleration;
        jump_Height = default_Jump_Height;
        grounded_Drag = default_Grounded_Drag;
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
        absolute_Velocity = Mathf.Abs(rb.linearVelocity.x) + Mathf.Abs(rb.linearVelocity.y) + Mathf.Abs(rb.linearVelocity.z);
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
        else if (gd.isGrounded && Velocity.x + Velocity.z < -0.5f && Velocity.x + Velocity.z > 0.5 && movement == Vector3.zero) rb.AddForce(new Vector3(Velocity.x * -grounded_Drag * 5, 0, Velocity.z * -grounded_Drag * 5));
        else rb.AddForce(new Vector3(Velocity.x * -air_Drag, 0, Velocity.z * -air_Drag));
        if (Velocity.x + Velocity.z > max_Speed) rb.AddForce(new Vector3(movement.x * -max_Speed_Drag, 0f, movement.z * -max_Speed_Drag));
        if ((Velocity.x + Velocity.z > -0.5f && Velocity.x + Velocity.z < 0.5) && movement == Vector3.zero) rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);

    }

    public void Modify_Player_Controller(string variable_To_Change, float changed_Value) // Used to change a modifiable value i.e: Modify_Player_Controller(move_Acceleration, 200)
    {
        if (variable_To_Change == "move_Acceleration") move_Acceleration = changed_Value;
        else if (variable_To_Change == "jump_Height") jump_Height = changed_Value;
        else if (variable_To_Change == "grounded_Drag") grounded_Drag = changed_Value;
        else Debug.Log("ERROR: variable_To_Change is invalid");
    }
}
