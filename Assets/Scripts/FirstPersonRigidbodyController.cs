using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class FirstPersonRigidbodyController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 9f;
    public float jumpForce = 5f;

    [Header("Mouse Look")]
    public Transform playerCamera;
    public float mouseSensitivityX = 2f;
    public float mouseSensitivityY = 2f;
    public float minimumY = -90f;
    public float maximumY = 90f;

    [Header("Ground Detection")]
    public float groundCheckRayLength = 0.2f;

    // internal
    private float rotationY = 0f;
    private Rigidbody rb;
    private CapsuleCollider capsule;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        // Freeze rotation so physics doesn't tip us over
        rb.freezeRotation = true;
        // Use physics for gravity etc
    }

    private void Start()
    {
        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleMouseLook();
        HandleMovementInput();
        UpdateAnimatorParameters();
    }

    private void FixedUpdate()
    {
        CheckGround();
        HandleMovementPhysics();
    }

    private void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivityX;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivityY;

        // rotate the player body around Y
        transform.Rotate(Vector3.up * mouseX);

        // rotate the camera pitch
        rotationY -= mouseY;
        rotationY = Mathf.Clamp(rotationY, minimumY, maximumY);
        playerCamera.localEulerAngles = new Vector3(rotationY, 0, 0);
    }

    private Vector3 moveInput;
    private bool wantJump;

    private void HandleMovementInput()
    {
        float horiz = Input.GetAxis("Horizontal");
        float vert = Input.GetAxis("Vertical");
        bool sprint = Input.GetKey(KeyCode.LeftShift);

        moveInput = transform.right * horiz + transform.forward * vert;
        moveInput.Normalize();

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            wantJump = true;
        }

        // Adjust speed if sprinting
        float targetSpeed = sprint ? sprintSpeed : moveSpeed;
        moveInput *= targetSpeed;
    }

    private void HandleMovementPhysics()
    {
        // preserve current vertical velocity from physics (gravity, jump)
        Vector3 currentVel = rb.linearVelocity;
        Vector3 horizontalVel = moveInput;
        horizontalVel.y = 0f;

        Vector3 newVel = horizontalVel;
        newVel.y = currentVel.y;

        rb.linearVelocity = newVel;

        if (wantJump)
        {
            // apply jump
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            wantJump = false;
        }
    }

    private void CheckGround()
    {
        // compute feet position: the bottom of the capsule
        float colliderHeight = capsule.height;
        Vector3 center = capsule.center;
        float radius = capsule.radius;

        // world position of collider center
        Vector3 worldCenter = transform.TransformPoint(center);
        // feet position = center.y - (height/2) + radius (capsule's bottom)
        Vector3 feetPos = worldCenter + Vector3.down * ((colliderHeight / 2f) - radius);

        // cast a small ray downward from feet to detect ground
        Ray ray = new Ray(feetPos, Vector3.down);
        isGrounded = Physics.Raycast(ray, groundCheckRayLength, ~0);  
        // ~0 mask means all layers
    }

    // Animator
    private Animator animator;
    private readonly int hashSpeed = Animator.StringToHash("Speed");
    private readonly int hashIsGrounded = Animator.StringToHash("IsGrounded");
    private readonly int hashJump = Animator.StringToHash("JumpTrigger");

    private void OnEnable()
    {
        animator = GetComponent<Animator>();
    }

    private void UpdateAnimatorParameters()
    {
        if (animator == null) return;

        // Horizontal speed magnitude ignoring Y
        Vector3 horizontalVel = rb.linearVelocity;
        horizontalVel.y = 0f;
        float speed = horizontalVel.magnitude;

        animator.SetFloat(hashSpeed, speed);
        animator.SetBool(hashIsGrounded, isGrounded);

        if (wantJump)
        {
            animator.SetTrigger(hashJump);
        }
    }
}
