using UnityEngine;
using TMPro;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Health UI")]
    public TMP_Text healthText;

    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        if (healthText == null)
            return;

        healthText.text = $"HP: {currentHealth:0} / {maxHealth:0}";
    }
}