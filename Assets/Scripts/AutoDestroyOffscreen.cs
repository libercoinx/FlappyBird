using UnityEngine;

public class AutoDestroyOffscreen : MonoBehaviour
{
    public float destroyX = -6f;
    public bool stopWhenGameOver = true;

    private void Update()
    {
        if (stopWhenGameOver && GameManager.Instance != null && GameManager.Instance.State == GameState.GameOver)
        {
            return;
        }

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}
