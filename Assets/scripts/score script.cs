using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    private int score = 0;

    public void AddPoints(int points)
    {
        score += points;

        if (score > 300)
            score = 300;

        scoreText.text = "Очки: " + score + " / 300";

        if (score >= 300)
        {
            Match3Game.resultMessage = "Station Cleared!";
            SceneManager.LoadScene("restart");
        }
    }

    internal void AddPoints()
    {
        throw new NotImplementedException();
    }
}
