using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour {
    [SerializeField] private Image healthImage; // Assign this in the Inspector

    public void UpdateHealthBarAmount(float percentHealth)
    {
        if (healthImage != null)
        {
            healthImage.fillAmount = percentHealth; // Set the health bar fill amount
        }
        else
        {
            Debug.LogError("HealthImage is not assigned in HealthBar! Assign it in the Inspector.");
        }
    }
}
