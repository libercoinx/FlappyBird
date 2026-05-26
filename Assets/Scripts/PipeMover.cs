using UnityEngine;

public class PipeMover : MonoBehaviour
{
    public float moveSpeed = 2.5f;
    public float destroyX = -6f;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.State == GameState.GameOver)
        {
            return;
        }

        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}
