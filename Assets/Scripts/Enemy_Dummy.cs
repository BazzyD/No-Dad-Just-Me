using UnityEngine;

public class Enemy_Dummy : MonoBehaviour, IDamageable
{
    [SerializeField] private float health = 100f;

    public void TakeDamage(float damageAmount)
    {
        //health -= damageAmount;
        Debug.Log($"Enemy Dummy took {damageAmount} damage. Remaining health: {health}");

        // if (health <= 0)
        // {
        //     Die();
        // }
    }

    private void Die()
    {
        Debug.Log("Enemy Dummy has died.");
        // Add death logic here (e.g., play animation, disable object, etc.)
        gameObject.SetActive(false);
    }
}