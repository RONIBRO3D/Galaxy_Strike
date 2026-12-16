using UnityEngine;

public class CollisonHandler : MonoBehaviour
{
    [SerializeField] GameObject DestryedVFX;

    GameSceneManager gameSceneManager;

    void Start()
    {
        gameSceneManager = FindFirstObjectByType<GameSceneManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        ProcessHit();
    }

    private void ProcessHit()
    {
        gameSceneManager.ReloadGameScene();
        Instantiate(DestryedVFX, transform.position, Quaternion.identity);
        Destroy(this.gameObject);

    }
}
