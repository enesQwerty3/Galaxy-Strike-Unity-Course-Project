using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject DestroyParticles;
    [SerializeField] int health = 6;
    [SerializeField] int scoreValue = 5;
    Scoreboard Scoreboard;
    GameObject ScoreboardObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ScoreboardObject = GameObject.FindGameObjectWithTag("Scoreboard");
        Scoreboard = ScoreboardObject.GetComponent<Scoreboard>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnParticleCollision(GameObject other)
    {
        health--;
        if (health == 0)
        {
            Scoreboard.IncreaseScore(scoreValue);
            KillEnemy();
        }
        
    }

    private void KillEnemy()
    {
        if (DestroyParticles)
            Instantiate(DestroyParticles, gameObject.transform.position, gameObject.transform.rotation);

        Destroy(gameObject);
        //Debug.Log("Particle collided with enemy!");
    }
}
