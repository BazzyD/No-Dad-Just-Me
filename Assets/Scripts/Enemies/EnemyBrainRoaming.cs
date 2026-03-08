using UnityEngine;

public class EnemyBrainRoaming : EnemyBrainBase{
    
    [Header("Roaming Settings")]
    [SerializeField] private float roamRadius = 10f;
    [SerializeField] private float idleWaitTime = 2f; // How long to wait at each spot
    [SerializeField] private float stopDistance = 0.2f; // How close is "close enough"?

    protected Vector2 startPosition;
    private Vector2 currentTarget;

    protected override void Awake(){
        base.Awake();
        // Lock in the starting position
        startPosition = transform.position;
    }

    protected override void UpdateLogic(){
        // The Base handles Hurt and Dead. We only handle Idle and Roaming.
        switch (currentState){
            case EnemyState.Idle:
                
                UpdateIdleState();
                break;
            case EnemyState.Roaming:
                UpdateRoamingState();
                break;
        }
    }
     protected override void TransitionToStateLogic(EnemyState newState)
    {
        switch (currentState){
            case EnemyState.Idle:
                movement.SetMovementDirection(Vector2.zero);
                stateTimer = idleWaitTime;
                break;
        }
    }
    protected override void HandleHit(Vector3 dir, float damage, int combo){
        float originalDuration = hurtStunDuration;

        // Whenever we get hit, force the state to Hurt!
        if (combo == 3) hurtStunDuration *= 2f;

        base.HandleHit(dir, damage, combo);

        hurtStunDuration = originalDuration;
    }
    protected void UpdateIdleState(){
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0)
        {
            PickNewTarget();
            TransitionToState(EnemyState.Roaming);
        }
    }
    protected void UpdateRoamingState(){
        Vector2 currentPos = transform.position;
        // Calculate direction to the target

        float distanceToTarget = Vector2.Distance(currentPos, currentTarget);
        if (distanceToTarget > stopDistance){
            // Calculate the direction vector and tell the Motor to move
            Vector2 dir = (currentTarget - currentPos).normalized;
            movement.SetMovementDirection(dir);
        }

        else TransitionToState(EnemyState.Idle);
    }

    protected void PickNewTarget(){
        // gives a random point with a distance between 0-1 and a random angle
        // Multiplying it by roamRadius gives a random point within a circle of radius roamRadius
        Vector2 randomPoint = Random.insideUnitCircle * roamRadius;
        currentTarget = startPosition + randomPoint;
    }

    protected virtual void OnDrawGizmosSelected(){
        Gizmos.color = Color.white;
        // If the game is running, use startPosition; otherwise, use current pos
        Vector3 center = Application.isPlaying ? (Vector3)startPosition : transform.position;
        Gizmos.DrawWireSphere(center, roamRadius);
        
        if(Application.isPlaying){
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, currentTarget);
            Gizmos.DrawSphere(currentTarget, 0.3f);
        }
    }
}