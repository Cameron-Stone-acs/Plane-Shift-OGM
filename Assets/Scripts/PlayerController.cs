using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private InputAction move_Action;
    [SerializeField] private InputAction jump_Action;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GroundCheck gd;

    [Header("Settings")]
    [SerializeField] private float move_Acceleration = 1000;
    [SerializeField] private float max_Speed = 100;
    [SerializeField] private float jump_Height = 250;
    [SerializeField] private float grounded_Drag = 5;
    [SerializeField] private float air_Drag = 2;
    [SerializeField] private float max_Speed_Drag = 5;
    [SerializeField] private bool sprint;
    [SerializeField] private bool crouch;


    private float move_Forward_Amount;
    private float move_Strafe_Amount;
    private float jump;

    private Vector3 movement;

    private Vector3 Velocity;
    public float absolute_Velocity;

    void Awake()
    {
        move_Action = actions.FindAction("Move");
        jump_Action = actions.FindAction("Jump");
    }

    void Update()
    {
        move_Forward_Amount = move_Action.ReadValue<Vector2>().y;
        move_Strafe_Amount = move_Action.ReadValue<Vector2>().x;

        if (jump_Action.WasPressedThisFrame() && gd.isGrounded) jump = 1f;

        movement = transform.forward * move_Forward_Amount + transform.right * move_Strafe_Amount;

        Velocity = rb.linearVelocity;
        absolute_Velocity = Mathf.Abs(rb.linearVelocity.x) + Mathf.Abs(rb.linearVelocity.y) + Mathf.Abs(rb.linearVelocity.z);
    }

    void FixedUpdate()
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
