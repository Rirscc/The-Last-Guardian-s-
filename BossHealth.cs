using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 10;
    private int currentHealth;
    private Animator anim;
    private bool isDead = false;


    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;

        if (anim != null) anim.SetTrigger("Hurt");

        if (currentHealth <= 0) Die();
    }


    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (anim != null) anim.SetBool("IsDead", true);
        if (GetComponent<BossAI>() != null) GetComponent<BossAI>().enabled = false;
        if (GameManager.instance != null) GameManager.instance.Victory();
    }
}