using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject retryPanel;
    private bool player1Dead = false;
    private bool player2Dead = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void PlayerDied(int playerID)
    {
        if (playerID == 1) player1Dead = true;
        if (playerID == 2) player2Dead = true;

        if (player1Dead && player2Dead)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        Time.timeScale = 0;
        if (retryPanel != null)
            retryPanel.SetActive(true);
    }

    public void RetryGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}
