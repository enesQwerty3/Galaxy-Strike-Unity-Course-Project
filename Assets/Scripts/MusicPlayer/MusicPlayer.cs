using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public static MusicPlayer Instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Set(this);
            PlayMusic();
            DontDestroyOnLoad(gameObject);
        }
    }

     // Update is called once per frame
    void Update()
    {
        
    }

    private void Set(MusicPlayer instance)
    {
        Instance = instance;
    }

    public MusicPlayer Get()
    {
        return Instance;
    }

    private void PlayMusic()
    {
        AudioSource MusicSource = GetComponent<AudioSource>();
        if (MusicSource)
        {
            MusicSource.Play(); 
        }
    }
}
