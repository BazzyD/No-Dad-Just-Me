using System;
using UnityEngine;

public class Health : MonoBehaviour,  IDamageable {
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    public bool IsInvincible { get; set; } = false;
    public float TotalFlightTime { get; private set; } = 0.4f;

    public event Action<Vector3, float, int> OnTakeDamage;
    public event Action OnDeath;

    private void Start(){
        currentHealth= maxHealth;
    }

    public void TakeDamage(Vector3 hitDirection, float damageAmount, int comboStep = 0){
        if(IsInvincible) return;
        
        currentHealth -= damageAmount;
        Debug.Log($"Enemy Dummy took {damageAmount} damage. Remaining health: {currentHealth}");

        OnTakeDamage?.Invoke(hitDirection, damageAmount, comboStep);

        if (currentHealth <= 0){
            Die();
        }
    }

    private void Die()
    {
        OnDeath?.Invoke();
        gameObject.SetActive(false);
    }
}
