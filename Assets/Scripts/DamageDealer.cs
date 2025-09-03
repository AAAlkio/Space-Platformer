using System.Collections;
using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    public int damageAmount = 1;
    public float damageCoolDown = 2f;
    public bool canTakeDamage = true;



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);

                canTakeDamage = false;
                StartCoroutine(DamageCooldawn());
            }
        }
    }

    IEnumerator DamageCooldawn()
    {
        yield return new WaitForSeconds(damageCoolDown);

        canTakeDamage = true;
    }
}
