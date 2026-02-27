using UnityEngine;
[RequireComponent(typeof(CharacterCombat))]
public class EnemyBrainFighter : EnemyBrainRoaming
{
    [Header("Warrior Settings")]
    [SerializeField] private float detectionRange = 7f;
    [SerializeField] private float loseTargetRange = 10.5f;
    [SerializeField] private float chaseStopDistance = 1.2f;
    [SerializeField] private float maxLeashDistance = 12f; // How far can he chase from Home?

    private Transform player;
    private CharacterCombat combat;
    private bool isReturningHome = false;

    protected override void Awake()
    {
        base.Awake();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        combat = GetComponent<CharacterCombat>();
        if (playerObj != null) player = playerObj.transform;
    }

    protected override void UpdateLogic()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        float distanceFromHome = Vector2.Distance(transform.position, startPosition);

        // --- THE DECISION TREE ---
        if (distanceFromHome > maxLeashDistance)
        {
            isReturningHome = true;
        }

        // We use a small buffer (80% of leash) so they don't re-aggro the second they touch the line
        if (isReturningHome && distanceFromHome < (maxLeashDistance * 0.8f))
        {
            isReturningHome = false;
        }

        if (isReturningHome)
        {
            // Ignore the player and walk home
            TransitionToState(EnemyState.Roaming); 
            Vector2 dirToHome = (startPosition - (Vector2)transform.position).normalized;
            movement.SetMovementDirection(dirToHome);
            return; // EXIT EARLY - DO NOT CHECK PLAYER RANGE
        }

        // State Machine Logic
        switch (currentState)
        {
            case EnemyState.Idle:
                // Check for player while idling
                if (distanceToPlayer <= detectionRange && distanceFromHome < maxLeashDistance) 
                    TransitionToState(EnemyState.Chase);
                else UpdateIdleState(); // Use parent's idle roaming
                break;

            case EnemyState.Roaming:
                // Check for player while roaming
                if (distanceToPlayer <= detectionRange && distanceFromHome < maxLeashDistance) 
                    TransitionToState(EnemyState.Chase);
                else UpdateRoamingState(); // Use parent's roaming
                break;

            case EnemyState.Chase:
                UpdateChaseState(distanceToPlayer);
                break;
        }
    }

    private void UpdateChaseState(float distanceToPlayer)
    {
        if (distanceToPlayer > loseTargetRange) // Lost the player
        {
            TransitionToState(EnemyState.Idle);
        }
        else if (distanceToPlayer <= chaseStopDistance)
        {
            movement.SetMovementDirection(Vector2.zero);
            if(combat.CanAttack()) combat.ExecuteAttack();
        }
        else
        {
            Vector2 dir = (player.position - transform.position).normalized;
            movement.SetMovementDirection(dir);
        }
    }
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        // 1. Detection Range (Yellow = "I see you!")
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // 2. Lose Target Range (orange = "I'm losing you...")
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, loseTargetRange);

        // 3. Stop Distance (Red = "I'm punching you!")
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseStopDistance);
        
        // 4. Max Leash (Blue = "The invisible fence")
        if (Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(startPosition, maxLeashDistance);
        }
    }

}
