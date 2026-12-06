using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Player player;
    private PlayerControls controls;
    private CharacterController characterController;
    private Animator animator;


    [Header("Movement Info")]
    [SerializeField] private float walkSpeed; 
    [SerializeField] private float runSpeed;
    [SerializeField] private float turnSpeed;
    private float speed;
    private float verticalVelocity;

    private Vector3 movementDirection;
    public Vector2 moveInput { get; private set; }
    
    private bool isRunning;

    private void Start()
    {
        player = GetComponent<Player>();

        characterController = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        speed = walkSpeed;

        AssignInputEvents();
    }

    private void Update()
    {
        if (player.health.isDead)
            return;

        ApplyMovement();
        ApplyRotation();
        AnimatePlayer();
    }

    private void AnimatePlayer()
    {
        // define a variabale named xVelocity and zVelocity to store the velocity of the player
        // in the x and z directions for animation direction
        
        float xVelocity = Vector3.Dot(movementDirection.normalized, transform.right);
        float zVelocity = Vector3.Dot(movementDirection.normalized, transform.forward);
        
        // Get the animator parameters and SetFloat of them to the variable that i have 
        // And make between every animatoin a period of time which is .1f * with the delta time 
        animator.SetFloat("xVelocity", xVelocity, .1f, Time.deltaTime);
        animator.SetFloat("zVelocity", zVelocity, .1f, Time.deltaTime);

        // If the player presse the left shift key then the player is running and the animator parameter isRunning is set to true
        // Stop the animation of the player not pressing the left shift key and change the animator parameter from true to false
        bool playRunAimation = isRunning && movementDirection.magnitude > 0;
        animator.SetBool("isRunning", playRunAimation);
    }

    private void ApplyRotation()
    {
        // calculate the direction from the player to the hit point, ignoring the y-axis
        Vector3 lookingDirection = player.aim.GetMouseHitInfo().point - transform.position;
        // set the y component of the direction vector to 0 to ignore vertical differences
        lookingDirection.y = 0f;
        // normalize the direction vector to get a unit vector
        lookingDirection.Normalize();

        // Make a smooth Rotation
        Quaternion desiredRotation = Quaternion.LookRotation(lookingDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, turnSpeed * Time.deltaTime);
    }

    private void ApplyMovement()
    {
        movementDirection = new Vector3(moveInput.x, 0, moveInput.y);
        ApplyGravity();

        if (movementDirection.magnitude > 0)
        {
            characterController.Move(movementDirection * Time.deltaTime * speed);
        }
    }

    private void ApplyGravity()
    {
        if (!characterController.isGrounded)
        {
            verticalVelocity -= 9.81f * Time.deltaTime;
            movementDirection.y = verticalVelocity;
        }
        else
            verticalVelocity = 0.5f;
    }


    private void AssignInputEvents()
    {
        controls = player.controls;

        controls.Character.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Character.Movement.canceled += ctx => moveInput = Vector2.zero;

        controls.Character.Run.performed += ctx =>
        {
            speed = runSpeed;
            isRunning = true;
        };
        
        controls.Character.Run.canceled += ctx =>
        {
            speed = walkSpeed;
            isRunning = false;
        };
    }
}


// TODO Add a a fuel for the car that decreases over time as the car moves. When the fuel is zero the car shouldn't be able to move anymore.
// TODO Also add a station system with the fuel that allows the player to refull the car
// TODO Also make a percentage display of the fuel remaining on the UI.
// TODO Make a system that allows the player to upgrade the car's maximum speed, acceleration, and fuel limit also change the car's appearance based on the upgrades. The upgrades should be purchasable with in-game currency that the player can earn by completing missions or collecting items in the game world.
// TODO Make a system for percentage rate for the loot and items that the player can collect in the game world. The loot and items should have different rarities and values, and the player should be able to sell them for in-game currency. The system should also allow for random events that can affect the player's progress, such as weather conditions or enemy encounters.
// TODO Also make the staions like abondon there's no one there and the player can't refuel the car with the car the player can only find the gas can in the world via exploration and it might be a station that can refuel the gas can but it's rare

