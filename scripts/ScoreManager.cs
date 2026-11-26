using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public TMP_Text ScoreText;
    private int score = 0;

    private void Awake()
    {
        Instance = this;
        UpdateText();
    }

    public void AddPoints(int amount)
    {
        score += amount;
        UpdateText();
    }

    private void UpdateText()
    {
        if (ScoreText != null)
            ScoreText.text = "Puntos: " + score;
    }
}