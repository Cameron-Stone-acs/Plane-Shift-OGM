using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private InputAction look_Action;
    [SerializeField] private Transform camera_Transform;

    [Header("Settings")]
    public float X_Sensitivity
    {
        get { return x_Sensitivity; }
        set { x_Sensitivity = value; }
    }
    public float Y_Sensitivity
    {
        get { return y_Sensitivity; }
        set { y_Sensitivity = value; }
    }
    [Range(0.1f, 20f)][SerializeField] float x_Sensitivity = 2f;
    [Range(0.1f, 20f)][SerializeField] float y_Sensitivity = 2f;
    [Range(0f, 90f)][SerializeField] float yRotationLimit = 89.9f;
    [SerializeField] bool upDown;
    [SerializeField] bool leftRight;


    Vector2 rotation = Vector2.zero;
    void Awake()
    {
        look_Action = actions.FindAction("Look");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (upDown)
        {
            rotation.y += look_Action.ReadValue<Vector2>().y * y_Sensitivity * Time.fixedDeltaTime;
            rotation.y = Mathf.Clamp(rotation.y, -yRotationLimit, yRotationLimit);
            //var yQuat = Quaternion.AngleAxis(rotation.y, Vector3.left);
        }
        if (leftRight)
        {
            rotation.x += look_Action.ReadValue<Vector2>().x * x_Sensitivity * Time.fixedDeltaTime;
            //var xQuat = Quaternion.AngleAxis(rotation.x, Vector3.up);
        }

        transform.localRotation = Quaternion.AngleAxis(rotation.x, Vector3.up);
        camera_Transform.localRotation = Quaternion.AngleAxis(rotation.y, Vector3.left);
    }
}
