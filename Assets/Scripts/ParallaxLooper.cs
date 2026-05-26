using UnityEngine;

public class ParallaxLooper : MonoBehaviour
{
    public float speed = 1f;
    public float loopWidth = 5f;
    public bool stopWhenGameOver;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (stopWhenGameOver && GameManager.Instance != null && GameManager.Instance.State == GameState.GameOver)
        {
            return;
        }

        transform.position += Vector3.left * speed * Time.deltaTime;

        float offset = startPosition.x - transform.position.x;
        if (offset >= loopWidth)
        {
            transform.position = new Vector3(startPosition.x, transform.position.y, transform.position.z);
        }
    }
}
