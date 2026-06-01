using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int score = 0;
    private int lives = 5;

    public void AddScore(int points)
    {
        score += points;
        Debug.Log("Score: " + score);
    }
    public void LoseLife()
    {
        lives--;
        Debug.Log("Lives: " + lives);
    }

    public int GetScore()
    {
        return score;
    }

    public int GetLives()
    {
        return lives;
    }
}
