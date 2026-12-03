using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private InputAction lookAction;

    [Header("Settings")]
    public float Sensitivity
    {
        get { return sensitivity; }
        set { sensitivity = value; }
    }
    [Range(0.1f, 9f)][SerializeField] float sensitivity = 2f;
    [Range(0f, 90f)][SerializeField] float yRotationLimit = 89.9f;
    [SerializeField] bool upDown;
    [SerializeField] bool leftRight;


    Vector2 rotation = Vector2.zero;
    void Awake()
    {
        lookAction = actions.FindAction("Look");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (upDown)
        {
            rotation.y += lookAction.ReadValue<Vector2>().y * sensitivity;
            rotation.y = Mathf.Clamp(rotation.y, -yRotationLimit, yRotationLimit);
            //var yQuat = Quaternion.AngleAxis(rotation.y, Vector3.left);
        }
        else if (leftRight)
        {
            rotation.x += lookAction.ReadValue<Vector2>().x * sensitivity;
            //var xQuat = Quaternion.AngleAxis(rotation.x, Vector3.up);
        }
        
        
        
        
        

        transform.localRotation = Quaternion.AngleAxis(rotation.x, Vector3.up) * Quaternion.AngleAxis(rotation.y, Vector3.left);
    }
}
