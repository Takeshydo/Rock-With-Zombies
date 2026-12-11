using UnityEngine;

[RequireComponent(typeof(Rigidbody))]

public class PlayerMovement : MonoBehaviour
{
    //---------VARAIBLES GLOBAL-----------//
    
    //---Movement
    [SerializeField] public float walkSpeed = 15f;
    [SerializeField] public float runSpeed = 30f;
    [SerializeField] public float rotationSpeed = 12f;
      //-----
    [SerializeField] public float acceleration = 20f;
    [SerializeField] public float decceleration = 10f;
      
      
    //---Effet
    [SerializeField] public float tiltAngle = 18f;
    [SerializeField] public float tiltSmoothSpeed = 2f;
    
    //---Utilisable
    private bool isRunning;
    private bool isJumping;
    public bool isGrounded;
    
    private Transform cameraTransform;
    
    //-------VARIABLES MOTEUR---------//
    PlayerInputReader input;
    private Rigidbody rb;
    private GameObject modal;
    private Transform groundCheck;
    private float groundCheckRadius = 0.25f;
    private LayerMask groundLayer;
    
    //-------VARIABLES DEBUG----------//
    private Vector3 previousPos;
    
    void Awake()
    {
        input = GetComponent<PlayerInputReader>();
        rb = GetComponent<Rigidbody>();
        modal = GameObject.Find("Modal");
        groundCheck = GameObject.Find("GroundDetector").transform;
        groundLayer = LayerMask.GetMask("Ground");
        cameraTransform = GetComponentInChildren<Camera>().transform;
    }

    void Start()
    {
        previousPos = transform.position;
    }

    private void Update()
    {
        RunEffect();
    }
    private void FixedUpdate()
    {
        checkGround();
        
        
        Walk(input.Move, Run());
        Jump();
    }

    //--------FUNCTION POUR CE DEPLACER-------------//
    private void Walk(Vector2 dir, float speed) //A étudier pour modifier quelque donnée et mieux comprendre ce qu'il ce passe 
    {
        Vector3 forward = cameraTransform.forward; //Permet d'associer le transform de la cam pour utiliser les donnée pour lier la cam au movement joueur
        Vector3 right = cameraTransform.right;
        
        forward.y = 0;
        right.y = 0;
        
        forward.Normalize();
        right.Normalize();

        Vector3 direction = Vector3.ClampMagnitude(forward * dir.y + right * dir.x, 1f);
        Vector3 targetHorizontalVelocity = direction * speed;
        
        Vector3 currentHorizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float rate = direction.sqrMagnitude > 0.001f ? acceleration : decceleration;

        Vector3 nextHorizontalVelocity = Vector3.MoveTowards(currentHorizontalVelocity, targetHorizontalVelocity,
            rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector3(nextHorizontalVelocity.x, rb.linearVelocity.y, nextHorizontalVelocity.z);
       
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            Quaternion smoothRotation = Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(smoothRotation);
        }
        
        //DEBUG------------------------------
        Vector3 currentPos = transform.position;
        Debug.DrawLine(
            previousPos + Vector3.up * 1f,
            currentPos + Vector3.up * 1f,
            isRunning ? Color.red : Color.black,
            3f // durée en secondes avant disparition de la trace
        );
        previousPos = currentPos;
    }

    private float Run()
    {
        float currentSpeed = input.runActionPressed ? runSpeed : walkSpeed;
        isRunning = input.runActionPressed ? true : false;
        return currentSpeed;
    }

    private void Jump()
    {
        float jumpForce = 7f;
        if (input.jumpActionPressed && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }
    }

    private void RunEffect()
    {
        if (modal == null) return;

        float targetRoll = 0f;

        if (isRunning)
        {
            Vector2 move = input.Move;
            if (Mathf.Abs(move.x) > 0.3f)
            {
                targetRoll = move.x > 0.1f ? -tiltAngle : tiltAngle;
            }
        }
        
        Quaternion targetLocalRot = Quaternion.Euler(0f, 0f, targetRoll);
        modal.transform.localRotation = Quaternion.Slerp(modal.transform.localRotation, targetLocalRot, tiltSmoothSpeed * Time.fixedDeltaTime);
    }

    private void checkGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);
    }
}


