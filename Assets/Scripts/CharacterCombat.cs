using UnityEngine;


public class CharacterCombat : MonoBehaviour
{
    // Properties: PascalCase
    [SerializeField] private Transform HitOrigin;       // A child object positioned at the player's "fists"
    [SerializeField] private Vector2 HitBoxSize = new Vector2(2f, 1f); // Width and Depth of the attack
    [SerializeField] private float AttackRate = 0.5f;   // How fast you can punch
    [SerializeField] private LayerMask EnemyLayers;     // Set this to "Enemy" in the inspector

    private float nextAttackTime = 0f;
    private int comboStep = 0;        // Track 1-2-3 combo

    [Header("Juice Settings")]
    [SerializeField] private float hitStopDuration =  0.15f; // Duration of hit-stop effect
    [SerializeField] private float criticalHitStopDuration = 0.25f; // Longer hit-stop for critical hits
    [SerializeField] private float hitStopTimeScale = 0.1f; // Time scale during hit-stop
    
    [Header("Audio")]
    [SerializeField] private AudioClip[] punchWooshSounds;


    public void TryAttack() {
        if (Time.time >= nextAttackTime) {
            ExecuteAttack();
            nextAttackTime = Time.time + AttackRate;
        }
    }

    private void ExecuteAttack() {
        
        if (punchWooshSounds.Length > 0) {
            int randomIdx = Random.Range(0, punchWooshSounds.Length);
            AudioManager.Instance.PlaySFX(punchWooshSounds[randomIdx]);
        }
        // Detection - This finds all colliders inside "Attack Zone"
        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(HitOrigin.position, HitBoxSize, 0f, EnemyLayers);

        foreach (Collider2D enemy in hitEnemies) {
            // Check if they have our interface
            
            if (enemy.TryGetComponent<IDamageable>(out var damageable)) {
                comboStep++;
                if (comboStep > 3) comboStep = 1;

                float damage = (comboStep == 3) ? 20f : 10f; // Finisher does more damage
                damageable.TakeDamage(transform.position,damage,comboStep);

                // 4. Trigger Juice via the Manager
                if (CombatManager.Instance != null) {
                    float duration = comboStep == 3 ? criticalHitStopDuration : hitStopDuration;
                    CombatManager.Instance.RequestHitEffects(duration, hitStopTimeScale); // Hit-stop!
                }
            }
        }
    }

    // Visualizes the hitbox in the Scene View (Very helpful for the Coder!)
    private void OnDrawGizmosSelected() {
        if (HitOrigin == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(HitOrigin.position, HitBoxSize);
    }
}