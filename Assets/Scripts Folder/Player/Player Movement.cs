using UnityEngine;
using Unity.Netcode.Components;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] CharacterController controller;
    private Vector2 movementInput;
    private Vector3 velocity;
    Animator animator;

    [Header("Player Stats")]
    Player player;
    [SerializeField] float maxSpeed = 10f;
    [SerializeField] float maxStamina = 100f;
    [SerializeField] float jumpHeight = 2f;
    [SerializeField] float gravity = -9.81f;

    private float currentSpeed = 0;
    private float currentStamina;
    private float moveSpeed = 5f;

    [Header("Jump Settings")]
    [SerializeField] float jumpCooldown = 0.5f;
    public bool hasJumpAnim = false;
    private float jumpTimer = 0f;

    [Header("Networking")]
    [SerializeField] private NetworkAnimator networkAnimator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentStamina = maxStamina;
        moveSpeed = maxSpeed;
        currentSpeed = maxSpeed;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpTimer > 0f)
        {
            jumpTimer -= Time.deltaTime;
        }

    }

    public void SetPlayer(Player p)
    {
        player = p;
    }

    public void SetAnimator(Animator anim)
    {
        animator = anim;
    }

   public void Move()
    {
      
        moveSpeed = currentSpeed;
    
        // Convert input into movement direction
        Vector3 move = transform.right * movementInput.x +
                transform.forward * movementInput.y;

        // Normalize so moving diagonally isn't faster
        if (move.magnitude > 1f)
        {
            move.Normalize();
        }

        // Apply horizontal movement
        controller.Move(move * moveSpeed * Time.deltaTime);

        // Keep player grounded
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpTimer <= 0f)
        {


            if (hasJumpAnim == true)
            {
                player.GetNetworkAnimator().SetTrigger("Jump");
            }
            else
                Jump();

            // Start jump cooldown
            jumpTimer = jumpCooldown;
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;

        // Apply vertical movement
        controller.Move(velocity * Time.deltaTime);

        animator.SetFloat("MoveX", movementInput.x, 0.1f, Time.deltaTime);
        animator.SetFloat("MoveY", movementInput.y, 0.1f, Time.deltaTime);
    }

    public void Jump()
    {
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    //Movement Code
    public void StopPlayerMovement()
    {
        currentSpeed = 0f;
    }

    public void ResumePlayerMovement()
    {
        currentSpeed = maxSpeed;
    }

    public void CutSpeed(float duration, float strength)
    {
        currentSpeed -= strength;
        Invoke(nameof(ResetSpeed), duration);
    }

    private void ResetSpeed()
    {
        currentSpeed = maxSpeed;
    }

    public void SetMovementInput(Vector2 input)
    {
        movementInput = input;
    }

    public void ReadLocalInput()
    {
        if (Keyboard.current == null)
            return;

        movementInput = new Vector2(
            (Keyboard.current.dKey.isPressed ? 1 : 0) -
            (Keyboard.current.aKey.isPressed ? 1 : 0),

            (Keyboard.current.wKey.isPressed ? 1 : 0) -
            (Keyboard.current.sKey.isPressed ? 1 : 0)
        );

        if (movementInput.sqrMagnitude > 1f)
            movementInput.Normalize();
    }
}
