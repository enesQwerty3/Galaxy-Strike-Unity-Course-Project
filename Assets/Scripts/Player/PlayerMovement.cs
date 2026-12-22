using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    Rigidbody Rb;
    Vector2 MovementDirection;
    Vector2 RotationDirection;
    public bool ctrlPressed = false;
    [SerializeField] float movementSpeed = 100f;
    [SerializeField] float rotationSpeed = 100f;
    bool movementEnabled = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rb = GetComponent<Rigidbody>();
        Rb.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        if(movementEnabled)
        {
            ProcessMovement();
            ProcessRotation();
        }
    }

    public void OnMove(InputValue Value)
    {
        MovementDirection = Value.Get<Vector2>();
    }

    public void OnLook(InputValue Value)
    {
        RotationDirection = Value.Get<Vector2>();
        RotationDirection.Normalize();
    }

    public void OnInteract(InputValue Value)
    {
        ctrlPressed = Value.Get<float>() / 1 == 1 ? true : false; 
    }

    void ProcessMovement()
    {       //eski haraket
        //Vector3 CurrentPos = transform.position;
        //Debug.Log("Processing Movement:  " + MovementDirection.y);
        //float yOffset = MovementDirection.y * movementSpeed * Time.fixedDeltaTime;
        //transform.position = CurrentPos + transform.forward * yOffset;
            
            //yeni haraket  
        float yOffset = 1 * movementSpeed * Time.fixedDeltaTime;
        Rb.linearVelocity = transform.forward * yOffset;
    }

    void ProcessRotation()
    {
        if (ctrlPressed)
        {
            //Rb.freezeRotation = true;
            Quaternion newRotation = transform.rotation * Quaternion.Euler(RotationDirection.y * -1f * rotationSpeed * Time.deltaTime, MovementDirection.x * rotationSpeed * Time.deltaTime, RotationDirection.x * -1f * rotationSpeed * Time.deltaTime);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, newRotation, Time.deltaTime * rotationSpeed);
      
            //slowes down while close to target rotation, but not smooth enough
            // Quaternion newRotation = transform.rotation * Quaternion.Euler(RotationDirection.y * 1f * rotationSpeed * Time.deltaTime, 0f, RotationDirection.x * -1f * rotationSpeed * Time.deltaTime);
            // transform.rotation = Quaternion.Lerp(transform.rotation, newRotation, Time.deltaTime * rotationSpeed);
            
            //Rb.freezeRotation = false;
            //y rotation with q and e buttons maybe?          

        }

    }
    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;
    }
    public bool GetMovementEnabled()
    {
        return movementEnabled;
    }

}
