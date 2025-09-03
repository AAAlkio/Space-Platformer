using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] int scoreValue = 10;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
           ScoreManager.instance.AddScore(scoreValue);

            Destroy(gameObject);
        }
    }
}
