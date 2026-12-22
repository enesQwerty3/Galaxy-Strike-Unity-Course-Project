using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapons : MonoBehaviour
{
    
    [SerializeField] GameObject laserRightObject;
    [SerializeField] GameObject laserLeftObject;
    ParticleSystem.EmissionModule emissionModuleRight;
    ParticleSystem.EmissionModule emissionModuleLeft;
    bool isAttacking = false;
    Vector3 TargetPoint;
    [SerializeField] RectTransform CursorTransform;
    float targetDistance = 300f;
    PlayerMovement playerMovement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        emissionModuleRight = laserRightObject.GetComponent<ParticleSystem>().emission;
        emissionModuleLeft = laserLeftObject.GetComponent<ParticleSystem>().emission;
        playerMovement = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        MoveCursor();
        ProcessAttack();
        RotateLasersTowardsCursor();
    }

      public void OnAttack(InputValue Value)
    {
        float attackValue = Value.Get<float>();
        
        if(attackValue == 1f)
        {
            isAttacking = true;
        }

        else
        {
            isAttacking = false;
        }

    }
    void ProcessAttack()
    {
        emissionModuleRight.enabled = isAttacking;
        emissionModuleLeft.enabled = isAttacking;
    }

    void MoveCursor() {
        if (!playerMovement.ctrlPressed)
        {
            //eğer ctrl basılı ise cursoru mouse pozisyonuna taşı, değilse cursoru playerın önüne taşı
            Vector3 mousePos = Mouse.current.position.ReadValue();
            CursorTransform.position = mousePos;
            TargetPoint = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, targetDistance));    
        }

        else
        {
            CursorTransform.position = new Vector2(Screen.width / 2f, Screen.height / 2f + 200f);
        }

        //Debug.DrawLine(laserRightObject.transform.position, TargetPoint, Color.red, 1f);

    }

    void RotateLasersTowardsCursor()
    {
        if(!playerMovement.ctrlPressed)
        {
            Vector3 direction = TargetPoint - laserRightObject.transform.position; //laserRightObject.transform.position
            Quaternion rotation = Quaternion.LookRotation(direction);
            laserRightObject.transform.rotation = rotation;
            
            direction = TargetPoint - laserLeftObject.transform.position;  //laserLeftObject.transform.position
            rotation = Quaternion.LookRotation(direction);
            laserLeftObject.transform.rotation = rotation;
        }
        
        else
        {
            //Debug.Log("Ctrl basılı, lazerler cursora bakmıyor");
            laserRightObject.transform.rotation = laserRightObject.transform.parent.rotation;
            laserLeftObject.transform.rotation = laserLeftObject.transform.parent.rotation;
        }
        //Debug.DrawLine(laserRightObject.transform.position, laserRightObject.transform.position + laserRightObject.transform.forward * targetDistance, Color.cyan, 1f);
        //Debug.DrawLine(laserRightObject.transform.position, TargetPoint, Color.red, 1f); 
    }

    void DrawRay(Vector3 Start, Vector3 direction, float length)
    {
        Debug.DrawRay(transform.position, direction, Color.cyan);

    }

  

}
