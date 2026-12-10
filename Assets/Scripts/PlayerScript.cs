using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{

    //movement related fields
    private Vector2 input;
    [SerializeField] private float moveSpeed = 8f;
    private CharacterController controller;
    private float gravity = -9.81f;
    [SerializeField] private float gravityMultiplier = 3f;
    private float velocity;
    [SerializeField] private float jumpPower = 14f;
    [SerializeField] private float coyoteTime = 0.1f;
    private float lastGroundedTime = -99f;


    public void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    public void Move(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>();
    }

    private void ApplyMovement()
    {
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move *= moveSpeed;
        move.y = velocity;

        controller.Move(move * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        if (controller.isGrounded && velocity < 0f)
        {
            velocity = -1;
            lastGroundedTime = Time.time;
        }

        else
        {
            velocity += gravity * gravityMultiplier * Time.deltaTime;
        }
    }


    private void Update()
    {
        ApplyGravity();
        ApplyMovement();
    }


    public void Jump(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        if (!controller.isGrounded && Time.time - lastGroundedTime > coyoteTime) return;

        velocity = jumpPower;
        lastGroundedTime = -99f;

    }

    public void ResetMotion()
    {
        velocity = 0f;
        input = Vector2.zero;
    }

}
