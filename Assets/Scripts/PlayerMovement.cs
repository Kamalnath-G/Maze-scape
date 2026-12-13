using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float sprintSpeedMultiplier = 2f; // Multiplier for sprinting speed
    [SerializeField] private float jumpHeight = .5f;
    [SerializeField] private CharacterController controller;
    [SerializeField] private float gravity = -9.81f;

    public float footstepInterval = 0.05f; // Interval between each footstep sound
    public float walkSpeedThreshold = 0.05f; // Threshold speed for playing footstep sounds

    private float lastFootstepTime;

    private bool isGrounded;
    private Vector3 velocity;

    private void Start()
    {
        lastFootstepTime = Time.time; // Initialize the last footstep time

    }

    void Update()
    {
        if (!GameManager.Instance.isGameOver)
        {
            // Check if the player is grounded
            isGrounded = controller.isGrounded;


            // Get the input from arrow keys
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");

            // Calculate the movement direction
            Vector3 move = transform.right * x + transform.forward * z;

            // Apply sprinting
            if (Input.GetKey(KeyCode.LeftShift))
            {
                move *= sprintSpeedMultiplier;
            }

            float playbackSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeedMultiplier : 1.0f;

            // Move the player
            controller.Move(move * speed * Time.deltaTime);

            // Check for jumping
            if (isGrounded && Input.GetButtonDown("Jump"))
            {
                // Calculate jump velocity to achieve desired jump height
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            // Apply gravity
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);

            if (move.magnitude > 0 && Time.time - lastFootstepTime > footstepInterval)
            {
                // Play footstep sound if player is moving and enough time has passed since the last footstep
                AudioManager.Instance.PlayFootStepSound(playbackSpeed);
                lastFootstepTime = Time.time; // Update the last footstep time
            }

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Exit"))
        {
            GameManager.Instance.victoryWindow.SetActive(true);
            GameManager.Instance.isGameOver = true;
            GameManager.Instance.isMenuActive = true;
            // Handle game over logic here
        }
    }
}
