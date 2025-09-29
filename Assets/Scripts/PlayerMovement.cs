using UnityEngine;


[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public Transform cam;

    public float moveSpeed = 6f;
    public float sprintSpeed = 12f;
    public float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;

    private float currentSpeed;

    public float jumpHeight = 2f;
    public float gravity = -50f;
    private Vector3 velocity;
    private bool isGrounded;

    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundMask;

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask); //check if the player is on the ground

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        //movement input
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            float targetSpeed = (Input.GetKey(KeyCode.LeftShift)) ? sprintSpeed : moveSpeed;

            if (isGrounded)
            {
                currentSpeed = targetSpeed;
            }

            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDamp(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, targetAngle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * currentSpeed * Time.deltaTime);
        }

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        if (!isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);
        Debug.Log(isGrounded);
    }

    public void Bounce(Vector3 force)
    {
        velocity.y = force.y;
        velocity.x = force.x;
        velocity.z = force.z;
    }
}
