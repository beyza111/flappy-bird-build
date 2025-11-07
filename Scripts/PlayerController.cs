using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 5f;
    public bool isPlayer2 = false;

    [Header("Sesler")]
    public AudioClip deathSound;
    public AudioClip pointSound; 

    private bool isDead = false;
    private Rigidbody2D rb;
    private ScoreManager scoreManager;
    private AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        scoreManager = GetComponent<ScoreManager>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (isDead) return;

        if (!isPlayer2 && Input.GetKeyDown(KeyCode.Space))
            Jump();
        else if (isPlayer2 && Input.GetKeyDown(KeyCode.UpArrow))
            Jump();
    }

    void Jump()
    {
        rb.linearVelocity = Vector2.up * jumpForce;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Obstacle") || collision.gameObject.CompareTag("Ground"))
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
        }

        if (audioSource != null && deathSound != null)
            audioSource.PlayOneShot(deathSound);

        if (scoreManager != null)
            scoreManager.Die();

        if (GameManager.Instance != null)
            GameManager.Instance.PlayerDied(isPlayer2 ? 2 : 1);
    }

    public void Restart()
    {
        isDead = false;

        if (rb != null)
        {
            rb.gravityScale = 1f;
            rb.linearVelocity = Vector2.zero;
        }

        transform.position = Vector3.zero;

        if (scoreManager != null)
            scoreManager.Restart();
    }

    
    public void PlayPointSound()
    {
        if (audioSource != null && pointSound != null)
            audioSource.PlayOneShot(pointSound);
    }
}
