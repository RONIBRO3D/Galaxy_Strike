using UnityEngine;
using TMPro;

public class ScoreBoard : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    int score = 0;

    public void AddScore(int Amount)
    {
        score += Amount;
        scoreText.text = score.ToString();
    }
}
