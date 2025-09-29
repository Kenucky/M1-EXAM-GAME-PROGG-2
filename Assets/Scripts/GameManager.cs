using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    //coin & lives
    public int coins = 0;
    public int lives = 3;

    //last checkpoint position
    public Vector3 respawnPoint; 

    //UI
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI livesText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddCoins(int amount = 1)
    {
        coins += amount;
    }


    public void LoseLife()
    {
        lives--;
        Update();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

    private void Update()
    {
        // Update UI each frame
        if (coinText != null)
            coinText.text = "Coins: " + coins;

        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }
    
    public void ResetGame()
    {
        coins = 0;
        lives = 3;
    }


}
