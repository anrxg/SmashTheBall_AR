using UnityEngine;

public class BallManager : MonoBehaviour
{
    private ScoreManager scoreManager;
    void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }
   private void OnCollisionEnter(Collision collision)
   {
       if (collision.gameObject.CompareTag("Stumps"))
       {
          Debug.Log("Ball hit the stumps!");
          Destroy(gameObject);
          scoreManager.LoseLife();
       }
       else if(collision.gameObject.CompareTag("Bat"))
       {
          Debug.Log("Ball hit the bat!");
          scoreManager.AddScore(10);
       }
   }
}
