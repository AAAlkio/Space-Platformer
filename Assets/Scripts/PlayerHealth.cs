using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth = 0;

    private Animator anim;

    public Image[] hearts;
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHearts();

        anim = GetComponent<Animator>(); 

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        UpdateHearts();

        if (currentHealth > 0)
        {
            anim.SetTrigger("isDamaged");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].enabled = true;
            }

            else
            {
                hearts[i].enabled =false;
            }
        }
    }

    void Die()
    {
        Debug.Log("Öldün!");
        
        Destroy(gameObject);
    }


}
