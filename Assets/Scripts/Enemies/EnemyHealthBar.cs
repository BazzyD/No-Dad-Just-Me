using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Slider fill;
    [SerializeField] private Gradient gradient;
    [SerializeField] private Image fillImage;
    [SerializeField] private Image portraitDisplay; // The UI Image on the bar
    
    public Health TrackedHealth { get; private set; }
    private float hideTimer;
    private const float DisplayDuration = 5f;
    public void Initialize(Health health, Sprite portrait)
    {
        TrackedHealth = health;
        portraitDisplay.sprite = portrait;
        
        fill.maxValue = health.MaxHealth;
        UpdateVisuals();
        
        gameObject.SetActive(true);
        hideTimer = DisplayDuration;
    }

    public void UpdateVisuals()
    {
        if (TrackedHealth == null) return;

        fill.value = TrackedHealth.CurrentHealth; // Fix: Don't divide if maxValue is MaxHealth
        fillImage.color = gradient.Evaluate(fill.normalizedValue);
        hideTimer = DisplayDuration; // Reset timer on every hit
    }

    private void Update()
    {
        if (TrackedHealth == null) return;

        hideTimer -= Time.deltaTime;
        if (hideTimer <= 0 || TrackedHealth.CurrentHealth <= 0)
        {
            Clear();
        }
    }

    public void Clear()
    {
        TrackedHealth = null;
        gameObject.SetActive(false);
    }

    
}
