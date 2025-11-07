using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private PlayerController playerController; 

    private int score = 0;
    private bool isDead = false;

    private void Start()
    {
        if (scoreText != null)
            scoreText.text = "0";
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isDead)
        {
            Debug.Log("Cannot increase score when dead");
            return;
        }

        if (other.CompareTag("pointTrigger"))
        {
            score++;
            if (scoreText != null)
                scoreText.text = score.ToString();

          
            if (playerController != null)
                playerController.PlayPointSound();
        }
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        score = 0;

        if (scoreText != null)
            scoreText.text = "0";
    }

    public void Restart()
    {
        isDead = false;
        score = 0;

        if (scoreText != null)
            scoreText.text = "0";
    }
}
