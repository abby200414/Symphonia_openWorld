using UnityEngine;

public class GoblinHealth : MonoBehaviour {
    public int maxHealth = 20;
    private int currentHealth;
    private GoblinLogic goblinLogic;
    private HealthBar healthBar; // Reference to the HealthBar component

    private void Awake()
    {
        // Initialize current health
        currentHealth = maxHealth;
    }

    private void Start()
    {
        // Try to find the HealthBar in children of Goblin
        healthBar = GetComponentInChildren<HealthBar>();

        if (healthBar == null)
        {
            Debug.LogError("HealthBar component not found in children of Goblin! Make sure it's a child object.");
        }

        // Get the GoblinLogic component
        goblinLogic = GetComponent<GoblinLogic>();

        // Update the health bar at the start
        UpdateHealthBar();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            goblinLogic.Die();  // Call GoblinLogic's Die function
        }

        UpdateHealthBar(); // Update the health bar when taking damage
    }

    public int GetCurrentHealth() // <---- ADDED THIS METHOD
    {
        return currentHealth;
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            float percentHealth = (float)currentHealth / maxHealth; // Convert to float for proper division
            healthBar.UpdateHealthBarAmount(percentHealth);
        }
        else
        {
            Debug.LogError("HealthBar is not assigned or found in GoblinHealth!");
        }
    }
}
