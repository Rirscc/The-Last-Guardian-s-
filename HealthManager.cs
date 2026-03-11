using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections; 

public class HealthManager : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth = 3;

    [Header("UI Settings")]
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    [Header("Invinvibility (I-frame)")]
    public bool isInvulnerable = false; 

    [Header("Damage Effects")]
    public float invulnerabilityDuration = 1.5f; 
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHearts();
    }

    public void TakeDamage(int damage)
    {

        if (isInvulnerable) return;

        currentHealth -= damage;
        UpdateHearts();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            
            StartCoroutine(DamageRecoveryRoutine());
        }
    }

    IEnumerator DamageRecoveryRoutine()
    {
        isInvulnerable = true;

        int playerLayer = LayerMask.NameToLayer("Player");
        int bossLayer = LayerMask.NameToLayer("Boss");
        if (playerLayer != -1 && bossLayer != -1)
        {
            Physics2D.IgnoreLayerCollision(playerLayer, bossLayer, true);
        }

        float timer = 0;
        float blinkInterval = 0.1f; 
        while (timer < invulnerabilityDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
            timer += blinkInterval;
        }

        spriteRenderer.enabled = true;

        if (playerLayer != -1 && bossLayer != -1)
        {
            Physics2D.IgnoreLayerCollision(playerLayer, bossLayer, false);
        }

        isInvulnerable = false;
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        UpdateHearts();
    }

    void Die()
    {
        Debug.Log("Player Died!");
        if (GameManager.instance != null)
        {
            GameManager.instance.GameOver();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

    }

    public void UpdateHearts()
    {
        if (hearts == null) return;
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth) hearts[i].sprite = fullHeart;
            else hearts[i].sprite = emptyHeart;

            hearts[i].enabled = (i < maxHealth);
        }
    }
}