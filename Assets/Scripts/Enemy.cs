using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject DestryedVFX;
    [SerializeField] int HitPoints = 3;
    [SerializeField] int score = 10;

    ScoreBoard scoreBoard;
    MusicPlayer musicPlayer;

    private void Start()
    {
        scoreBoard = FindFirstObjectByType<ScoreBoard>();
        musicPlayer = FindFirstObjectByType<MusicPlayer>();
    }

    void OnParticleCollision(GameObject other)
    {
        HitPoints--;
        if (HitPoints <= 0)
        {
            scoreBoard.AddScore(score);
            Instantiate(DestryedVFX, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }
}
