using UnityEngine;
using UnityEngine.SceneManagement;
public class GamanManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        if(GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            Invoke("ReloadScene", 3f);
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Game is exiting");
            Application.Quit();
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
