using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(AudioSource))]
public class BirdController : MonoBehaviour
{
    [Header("Flight")]
    public float jumpVelocity = 5f;
    public float rotateUpAngle = 25f;
    public float rotateDownAngle = -70f;
    public float rotateLerpSpeed = 5f;

    [Header("Audio")]
    public AudioClip flapClip;
    public AudioClip hitClip;

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private bool isDead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        rb.simulated = false;
    }

    private void Update()
    {
        HandleInput();
        RotateBird();
    }

    private void HandleInput()
    {
        if (!IsJumpPressed())
        {
            return;
        }

        if (GameManager.Instance == null)
        {
            return;
        }

        if (GameManager.Instance.State == GameState.Ready)
        {
            rb.simulated = true;
            GameManager.Instance.StartGame();
            Flap();
            return;
        }

        if (GameManager.Instance.State == GameState.Playing)
        {
            Flap();
            return;
        }

        if (GameManager.Instance.State == GameState.GameOver)
        {
            GameManager.Instance.Restart();
        }
    }

    private bool IsJumpPressed()
    {
        return Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space);
    }

    private void Flap()
    {
        if (isDead)
        {
            return;
        }

        rb.velocity = new Vector2(0f, jumpVelocity);

        if (flapClip != null)
        {
            audioSource.PlayOneShot(flapClip);
        }
    }

    private void RotateBird()
    {
        if (!rb.simulated)
        {
            return;
        }

        float targetAngle = rb.velocity.y > 0f ? rotateUpAngle : rotateDownAngle;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotateLerpSpeed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground") || collision.collider.CompareTag("Pipe"))
        {
            Die();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Pipe"))
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        if (hitClip != null)
        {
            audioSource.PlayOneShot(hitClip);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}
