using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
  

    static MusicPlayer Instance;

    void Awake()
    {
        ManageSingleton();
    }

    void ManageSingleton()
    {
        //int Instance = FindObjectsByType<AudioManager>(FindObjectsSortMode.None).Length;
        // if (Instance > 1)
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    
}
