using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerCollisionHandler : MonoBehaviour
{
    [SerializeField] int Health = 5;
    PlayerMovement PlayerMovement;
    BoxCollider PlayerCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerCollider = GetComponent<BoxCollider>();
        PlayerMovement = GetComponent<PlayerMovement>();
        Invoke("EnableCollider", 2f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            //Debug.Log("Player collided with Enemy");
            GetDamage(1);
        }

        else if (collision.gameObject.CompareTag("Terrain"))
        {
            //Debug.Log("Player collided with Terrain");
            GetDamage(1);
        }

    }

    void EnableCollider()
    {
        PlayerCollider.enabled = true;
    }

    void GetDamage(int damage)
    {
        Health -= damage;
        if (Health == 0)
        {
            // Handle player death
            //Debug.Log("Movement disabled.");
            PlayerMovement.SetMovementEnabled(false);
            Destroy(gameObject, 2f);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
