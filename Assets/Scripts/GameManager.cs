using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    private ScoreManager scoreManager;
    private BallManager ballManager;
    [SerializeField] private GameObject spawnObject;
    [SerializeField] private GameObject spawnBatObject;
    [SerializeField] private GameObject fireObject;
    [SerializeField] private GameObject spawnPoint;
    [SerializeField] private Transform stump;

    private GameObject cannonInstance;
    private Transform firePoint;
    private GameObject fireInstance;

    private bool isSpawned = false;
    Rigidbody ballRb;
    [SerializeField] private float fireForce = 50f;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private GameObject gameOverText;
    int lives;

    void Start()
    {
        ballRb = fireObject.GetComponent<Rigidbody>();
        scoreManager = FindFirstObjectByType<ScoreManager>();
        ballManager = FindFirstObjectByType<BallManager>();
        ShowScore();
        ShowLives();
    }
    void Update()
    {
        ShowScore();
        ShowLives();
        if(lives <= 0)
        {
            CancelInvoke(nameof(CannonFire));
            gameOverText.gameObject.SetActive(true);
        }
    }

    public void SpawnObject()
    {
        if (!isSpawned)
        {
            cannonInstance = Instantiate(
                 spawnObject,
                 spawnPoint.transform.position,
                 spawnPoint.transform.rotation
             );
            firePoint = cannonInstance.transform.Find("FirePoint");
            isSpawned = true;
            InvokeRepeating(nameof(CannonFire), 3f, 3f);
        }
    }

    private void CannonFire()
    {
        GameObject ball = Instantiate(
            fireObject,
            firePoint.position,
            firePoint.rotation
        );

        Rigidbody ballRb = ball.GetComponent<Rigidbody>();

        Vector3 direction =
        (stump.position - firePoint.position).normalized;

        direction += Vector3.up * 0.3f;
        direction.Normalize();

        ballRb.AddForce(
            direction * fireForce,
            ForceMode.Impulse
        );
    }
    void ShowScore()
    {
        int score = scoreManager.GetScore();
        scoreText.text = "Score: " + score;
    }
    void ShowLives()
    {   
        lives = scoreManager.GetLives();
        livesText.text = "Lives: " + lives;
    }
}