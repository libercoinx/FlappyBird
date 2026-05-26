using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ScoreZone : MonoBehaviour
{
    private bool consumed;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (consumed)
        {
            return;
        }

        if (other.GetComponentInParent<BirdController>() == null)
        {
            return;
        }

        consumed = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore();
        }
    }
}
