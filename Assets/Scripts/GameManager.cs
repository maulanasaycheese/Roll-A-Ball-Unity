using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Text scoreText;
    [SerializeField] private Text messageText;
    [SerializeField] private int totalCollectibles = 10;

    private int score;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        UpdateScore();
        if (messageText != null)
            messageText.text = "Collect all the pickups!";
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScore();

        if (score >= totalCollectibles && messageText != null)
            messageText.text = "YOU WIN!";
    }

    private void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score + " / " + totalCollectibles;
    }
}
