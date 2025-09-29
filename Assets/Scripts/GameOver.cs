using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void PlayAgain()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame(); // reset coins and lives
        }

        SceneManager.LoadScene("Level1");
    }

    public void Quit()
    {
        Application.Quit();
    }

}
