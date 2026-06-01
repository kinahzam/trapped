using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("UI")]
    [SerializeField] private HealthBar healthBar;

    [Header("Game Systems")]
    [SerializeField] private GameTimer gameTimer; // 🔥 sambung timer

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
        }
        else
        {
            Debug.LogError("PlayerHealth: HealthBar belum di-assign!");
        }

        if (gameTimer == null)
        {
            Debug.LogWarning("PlayerHealth: GameTimer belum di-assign!");
        }
    }

    // 🩸 Player kena damage
    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBar != null)
        {
            healthBar.SetHealth(currentHealth);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // 💊 Heal
    public void Heal(float amount)
    {
        if (isDead) return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBar != null)
        {
            healthBar.SetHealth(currentHealth);
        }
    }

    // ☠ Player mati
    void Die()
    {
        isDead = true;
        Debug.Log("Player Died");

        // ⏱ Stop timer bila player mati
        if (gameTimer != null)
        {
            gameTimer.StopTimerOnPlayerDeath();
        }

        // ❌ Disable player
        gameObject.SetActive(false);

        // Contoh tambahan:
        // Time.timeScale = 0f;
        // Show Fail UI
    }
}