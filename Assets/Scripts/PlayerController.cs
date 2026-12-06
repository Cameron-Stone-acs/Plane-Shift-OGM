using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private InputAction move_Action;
    [SerializeField] private InputAction jump_Action;
    [SerializeField] private InputAction plane_Shift_Action;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GroundCheck gd;
    [SerializeField] private Transform plane_Transform_A;
    [SerializeField] private Transform plane_Transform_B;

    [Header("Settings")]
    [SerializeField] private float move_Acceleration = 1000;
    [SerializeField] private float max_Speed = 100;
    [SerializeField] private float jump_Height = 250;
    [SerializeField] private float grounded_Drag = 5;
    [SerializeField] private float air_Drag = 2;
    [SerializeField] private float max_Speed_Drag = 5;
    [SerializeField] private float phase_Cooldown = 1;


    private float move_Forward_Amount;
    private float move_Strafe_Amount;
    private float jump;
    private float time_Since_Last_Phase;
    public bool plane_Transform_A_Last_Used = false;

    private Vector3 movement;

    private Vector3 Velocity;
    public float absolute_Velocity;

    void Awake()
    {
        move_Action = actions.FindAction("Move");
        jump_Action = actions.FindAction("Jump");
        plane_Shift_Action = actions.FindAction("Plane Shift");
    }

    void Update()
    {
        move_Forward_Amount = move_Action.ReadValue<Vector2>().y;
        move_Strafe_Amount = move_Action.ReadValue<Vector2>().x;

        if (jump_Action.WasPressedThisFrame() && gd.isGrounded) jump = 1f;

        movement = transform.forward * move_Forward_Amount + transform.right * move_Strafe_Amount;

        Velocity = rb.linearVelocity;
        absolute_Velocity = Mathf.Abs(rb.linearVelocity.x) + Mathf.Abs(rb.linearVelocity.y) + Mathf.Abs(rb.linearVelocity.z);

        if (plane_Shift_Action.WasPressedThisFrame() && Time.time - time_Since_Last_Phase >= phase_Cooldown)
        {

            if (!plane_Transform_A_Last_Used) { transform.position = plane_Transform_A.position; plane_Transform_A_Last_Used = true; }
            else { transform.position = plane_Transform_B.position; plane_Transform_A_Last_Used = false; }
            time_Since_Last_Phase = Time.time;
        }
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

}
