using UnityEngine;

[RequireComponent(typeof(CharacterMovement))]
[RequireComponent(typeof(Health))]
public abstract class EnemyBrainBase : MonoBehaviour{
    [SerializeField] protected EnemyState currentState = EnemyState.Idle;
    [SerializeField] protected Sprite portrait;
    public EnemyState CurrentState => currentState;
    [Header("Base Settings")]
    [SerializeField] protected float hurtStunDuration = 0.5f; // How long to stay stunned when hurt
    protected CharacterMovement movement;
    protected Health health;
    protected float stateTimer;


    protected virtual void Awake()
    {
        movement = GetComponent<CharacterMovement>();
        health = GetComponent<Health>();
    }
    protected virtual void OnEnable()
    {
        // Listen for damage to trigger the Hurt state
        health.OnTakeDamage += HandleHit;
        health.OnDeath += HandleDeath;
    }
    protected virtual void OnDisable()
    {
        health.OnTakeDamage -= HandleHit;
        health.OnDeath -= HandleDeath;
    }
    protected virtual void Update()
    {
        switch (currentState)
        {
            case EnemyState.Hurt:
                movement.SetCanMove();
                UpdateHurtState();
                break;
            case EnemyState.Dead:
                // Do nothing! We don't want to update the state at all if we're dead!
                break;
            default:
                UpdateLogic(); // Children will define what happens in Idle/Roaming/Chase
                break;
        }
    }
    protected abstract void UpdateLogic();// This is the "Empty" method children will fill with their unique AI
    protected abstract void TransitionToStateLogic(EnemyState newState);// This is the "Empty" method children will fill with their unique AI
    protected virtual void TransitionToState(EnemyState newState)
    {
        if (currentState == EnemyState.Dead) return;
        // If we get hit while already hurt, we want to reset the stun timer!
        if (currentState == newState && newState != EnemyState.Hurt) return;
        
        currentState = newState;

        switch (currentState)
        {
            case EnemyState.Hurt:
                stateTimer = hurtStunDuration;
                movement.SetMovementDirection(Vector2.zero);
                break;
            case EnemyState.Dead:
                movement.SetMovementDirection(Vector2.zero);
                break;
            default:
                TransitionToStateLogic(currentState); // Children will define what happens in Idle/Roaming/Chase
                break;
        }
    }
    protected virtual void UpdateHurtState()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0) TransitionToState(EnemyState.Idle);
    }
    protected virtual void HandleHit(Vector3 dir, float dmg, int combo) {   
        TransitionToState(EnemyState.Hurt);
        EnemyEvents.RaiseEnemyHit(health, portrait);
    }
    protected virtual void HandleDeath() => TransitionToState(EnemyState.Dead);
}