using UnityEngine;
using UnityEngine.UI;

public class PlayerMana : MonoBehaviour {
    public float maxMana = 100f;
    public float currentMana;
    public float manaRegenRate = 5f; // Mana regenerated per second
    public float fireballManaCost = 5f; // Mana cost per fireball

    [Header("UI References")]
    [SerializeField] private Image manaBarImage; // Assign in Inspector

    void Start()
    {
        currentMana = maxMana; // Start with full mana
        UpdateManaBar();
    }

    void Update()
    {
        RegenerateMana();
    }

    void RegenerateMana()
    {
        if (currentMana < maxMana)
        {
            currentMana += manaRegenRate * Time.deltaTime;
            currentMana = Mathf.Clamp(currentMana, 0, maxMana);
            UpdateManaBar();
        }
    }

    public bool ConsumeMana(float amount)
    {
        if (currentMana >= amount)
        {
            currentMana -= amount;
            UpdateManaBar();
            return true; // Mana consumption successful
        }
        return false; // Not enough mana
    }

    private void UpdateManaBar()
    {
        if (manaBarImage != null)
        {
            manaBarImage.fillAmount = currentMana / maxMana;
        }
        else
        {
            Debug.LogError("ManaBar UI not assigned in PlayerMana!");
        }
    }
}
