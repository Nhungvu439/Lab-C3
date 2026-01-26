using UnityEngine;
using TMPro;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthText;

    public void UpdateUI(int health)
    {
        healthText.text = "Health: " + health;
    }
}
