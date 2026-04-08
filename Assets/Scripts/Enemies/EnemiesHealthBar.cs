using UnityEngine;
using UnityEngine.UI;
using System;
using Unity.VisualScripting;
public class EnemiesHealthBar : MonoBehaviour
{
    [SerializeField] private EnemyHealthBar[] slots;

    private void OnEnable() => EnemyEvents.OnEnemyHit += HandleEnemyHit;
    private void OnDisable() => EnemyEvents.OnEnemyHit -= HandleEnemyHit;

    private void Start()
    {
        // Ensure all slots start hidden
        foreach (var slot in slots) slot.Clear();
    }

    private void HandleEnemyHit(Health health, Sprite portrait)
    {
        // 1. Check if we are ALREADY tracking this specific enemy
        foreach (var slot in slots)
        {
            if (slot.TrackedHealth == health)
            {
                slot.UpdateVisuals();
                return;
            }
        }

        // 2. If not, find the first EMPTY slot
        foreach (var slot in slots)
        {
            if (slot.TrackedHealth == null)
            {
                slot.Initialize(health, portrait);
                return;
            }
        }
    }
}
