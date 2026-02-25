using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterMovement))]
[RequireComponent(typeof(Health))]
public class EnemyBrainRoaming : MonoBehaviour{
    [SerializeField] private EnemyState currentState = EnemyState.Idle;

    [Header("Roaming Settings")]
    [SerializeField] private float roamRadius = 10f;
    [SerializeField] private float idleWaitTime = 2f; // How long to wait at each spot
    [SerializeField] private float originalHurtStunDuration = 0.5f; // How long to stay stunned when hurt
    [SerializeField] private float stopDistance = 0.2f; // How close is "close enough"?

    private CharacterMovement movement;
    private Health health;
    private Vector2 startPosition;
    private Vector2 currentTarget;
    private float stateTimer;
    private float hurtStunDuration;


    private void Awake()
    {
        movement = GetComponent<CharacterMovement>();
        health = GetComponent<Health>();
        // Lock in the starting position
        startPosition = transform.position;
    }
    private void OnEnable()
    {
        // Listen for damage to trigger the Hurt state
        health.OnTakeDamage += HandleHit;
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnTakeDamage -= HandleHit;
        health.OnDeath -= HandleDeath;
    }
    private void Start()
    {
        TransitionToState(EnemyState.Idle);
    }

    private void Update()
    {
        switch (currentState)
        {
            case EnemyState.Idle:
                UpdateIdleState();
                break;
            case EnemyState.Roaming:
                UpdateRoamingState();
                break;
            case EnemyState.Hurt:
                UpdateHurtState();
                break;
            case EnemyState.Dead:
                // Do nothing! We don't want to update the state at all if we're dead!
                break;
        }
        
    }
    private void TransitionToState(EnemyState newState)
    {
       // If we get hit while already hurt, we want to reset the stun timer!
    if (currentState == newState && newState != EnemyState.Hurt) return;
        
        currentState = newState;

        switch (currentState)
        {
            case EnemyState.Idle:
                stateTimer = idleWaitTime;
                movement.SetMovementDirection(Vector2.zero);
                break;
            case EnemyState.Hurt:
                stateTimer = hurtStunDuration;
                movement.SetMovementDirection(Vector2.zero);
                break;
        }
    }

    private void UpdateIdleState()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0)
        {
            PickNewTarget();
            TransitionToState(EnemyState.Roaming);
        }
    }
    private void UpdateRoamingState()
    {
        Vector2 currentPos = transform.position;
        // Calculate direction to the target

        float distanceToTarget = Vector2.Distance(currentPos, currentTarget);
        if (distanceToTarget > stopDistance)
        {
            // Calculate the direction vector and tell the Motor to move
            Vector2 dir = (currentTarget - currentPos).normalized;
            movement.SetMovementDirection(dir);
        }
        else
        {
            TransitionToState(EnemyState.Idle);
        }
    }

    private void PickNewTarget()
    {
        // gives a random point with a distance between 0-1 and a random angle
        // Multiplying it by roamRadius gives a random point within a circle of radius roamRadius
        Vector2 randomPoint = Random.insideUnitCircle * roamRadius;
        currentTarget = startPosition + randomPoint;
    }
    private void UpdateHurtState()
    {
        // Just wait for the stun to wear off
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0)
        {
            TransitionToState(EnemyState.Idle);
        }
    }

    private void HandleHit(Vector3 dir, float damage, int combo)
    {
        // Whenever we get hit, force the state to Hurt!
        if (combo == 3)
        {
            hurtStunDuration = 2*originalHurtStunDuration;
        }
        else
        {
            hurtStunDuration = originalHurtStunDuration;
        }

        TransitionToState(EnemyState.Hurt);
    }
    private void HandleDeath()
    {
        TransitionToState(EnemyState.Dead);
    }

    // Helpful for the developer to see the "Leash" area in the Scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        // If the game is running, use startPosition; otherwise, use current pos
        Vector3 center = Application.isPlaying ? (Vector3)startPosition : transform.position;
        Gizmos.DrawWireSphere(center, roamRadius);
        
        if(Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, currentTarget);
            Gizmos.DrawSphere(currentTarget, 0.3f);
        }
    }
}