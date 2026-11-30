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


    private float moveForwardAmount;
    private float moveStrafeAmount;
    private float jump;

    private Vector3 movement;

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
    }

    private void FixedUpdate()
    {
        rb.AddForce(movement * moveAcceleration * Time.fixedDeltaTime);

        if (jump == 1f)
        {
            rb.AddForce(transform.up * jump * jumpHeight);
            jump = 0f;
        }
    }
}
