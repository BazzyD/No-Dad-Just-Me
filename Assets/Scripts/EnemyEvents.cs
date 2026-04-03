using UnityEngine;
using System;
public static class EnemyEvents 
{
    public static event Action<Health, Sprite> OnEnemyHit;

    public static void RaiseEnemyHit(Health health, Sprite portrait) => OnEnemyHit?.Invoke(health, portrait);
}
