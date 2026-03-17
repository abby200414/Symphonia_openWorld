using UnityEngine;
using UnityEngine.UI;

namespace Symphony.FinalCharacterController {
    public class PlayerHealth : MonoBehaviour {
        [Header("Health Settings")]
        public int maxHealth = 100;
        public int currentHealth;

        [Header("Death Settings")]
        public bool isDead = false;

        [Header("UI References")]
        [SerializeField] private Image healthBarImage; // Assign in Inspector

        private void Awake()
        {
            currentHealth = maxHealth;
            UpdateHealthBar();
        }

        public void TakeDamage(int damage)
        {
            if (isDead) return;

            currentHealth -= damage;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
            UpdateHealthBar();
            Debug.Log("Player took damage, current health: " + currentHealth);

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            isDead = true;
            Debug.Log("Player has died!");
            // Add game over screen or respawn logic here
        }

        public void Heal(int amount)
        {
            if (isDead) return;

            currentHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
            UpdateHealthBar();
            Debug.Log("Player healed, current health: " + currentHealth);
        }

        private void UpdateHealthBar()
        {
            if (healthBarImage != null)
            {
                healthBarImage.fillAmount = (float)currentHealth / maxHealth;
            }
            else
            {
                Debug.LogError("HealthBar UI not assigned in PlayerHealth!");
            }
        }
    }
}
