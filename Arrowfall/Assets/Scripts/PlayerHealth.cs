// PlayerHealth.cs
// Rayan Alduhaiman
// IT 485/585 - ArrowFall

using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;

    [Header("UI")]
    public Slider healthBar;
    public Image fillImage;
    public GameOverScreen gameOverScreen;

    [Header("Bar colors")]
    public Color fullColor = Color.green;
    public Color halfColor = Color.yellow;
    public Color emptyColor = Color.red;

    [Header("Testing")]
    public bool allowTestKeys = true;

    private int currentHealth;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.minValue = 0;
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
            healthBar.interactable = false;
        }

        UpdateBar();
    }

    void Update()
    {
        if (!allowTestKeys)
            return;

        if (Input.GetKeyDown(KeyCode.K))
            TakeDamage(10);

        if (Input.GetKeyDown(KeyCode.H))
            Heal(10);
    }

    public void TakeDamage(int amount)
    {
        if (isDead)
            return;

        currentHealth = Mathf.Max(
            currentHealth - amount, 0);

        UpdateBar();

        if (currentHealth == 0)
            Die();
    }

    // Damage from a failed castle quiz.
    public void TakeQuizDamage()
    {
        int damage = Mathf.CeilToInt(maxHealth / 3f);

        TakeDamage(damage);

        Debug.Log("Quiz damage: " + damage +
                  " HP. Remaining health: " + currentHealth);
    }

    public void Heal(int amount)
    {
        if (isDead)
            return;

        currentHealth = Mathf.Min(
            currentHealth + amount, maxHealth);

        UpdateBar();
    }

    public int GetHealth()
    {
        return currentHealth;
    }

    void UpdateBar()
    {
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        if (fillImage != null)
        {
            float t = (float)currentHealth / maxHealth;

            if (t > 0.5f)
            {
                fillImage.color = Color.Lerp(
                    halfColor, fullColor,
                    (t - 0.5f) * 2f);
            }
            else
            {
                fillImage.color = Color.Lerp(
                    emptyColor, halfColor, t * 2f);
            }
        }
    }

    void Die()
    {
        isDead = true;

        Debug.Log("Player died");

        PlayerMovement movement =
            GetComponent<PlayerMovement>();

        if (movement != null)
            movement.enabled = false;

        PlayerLook look =
            GetComponentInChildren<PlayerLook>();

        if (look != null)
            look.enabled = false;

        BowShoot bow =
            GetComponentInChildren<BowShoot>();

        if (bow != null)
            bow.enabled = false;

        if (gameOverScreen != null)
            gameOverScreen.Show();
    }
}