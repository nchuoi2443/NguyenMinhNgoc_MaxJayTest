using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private Button damageButton;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float damagePerClick = 10f;

    private float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;

        if (damageButton != null)
        {
            damageButton.onClick.AddListener(TakeDamageFromButton);
        }

        NotifyHealthChanged();
    }

    private void OnDestroy()
    {
        if (damageButton != null)
        {
            damageButton.onClick.RemoveListener(TakeDamageFromButton);
        }
    }

    public void TakeDamageFromButton()
    {
        TakeDamage(damagePerClick);
    }

    public void TakeDamage(float damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - damage, 0f, maxHealth);
        NotifyHealthChanged();
    }

    private void NotifyHealthChanged()
    {
        if (healthText != null)
        {
            healthText.text = $"HP: {currentHealth:0}/{maxHealth:0}";
        }

        Subject<HealthChangedInfo>.Notify(new HealthChangedInfo(currentHealth, maxHealth));
    }
}
