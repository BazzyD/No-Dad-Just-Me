using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterMovement))]
[RequireComponent(typeof(CharacterCombat))]
[RequireComponent(typeof(PlayerAnimator))]
[RequireComponent(typeof(Health))]
public class PlayerBrain : MonoBehaviour
{
    public PlayerState CurrentState { get; private set; } = PlayerState.Idle;
    private PlayerInputActions playerInputActions;
    private CharacterMovement movement;
    private CharacterCombat combat;
    private PlayerAnimator playerAnim;
    private Health health;
    private void Awake(){
        playerInputActions = new PlayerInputActions();
        movement = GetComponent<CharacterMovement>();
        combat = GetComponent<CharacterCombat>();
        playerAnim = GetComponent<PlayerAnimator>();
        health = GetComponent<Health>();
    }
    private void Start()
    {
        movement.SetCanMove();
    }
    private void OnEnable() {
        playerInputActions.Player.Enable();
        // Listen for the Attack button here!
        playerInputActions.Player.Attack.performed += OnAttackPerformed;
        LevelEvents.OnArenaCleared += SetMaxScreenX; // Reset the screen bounds when the arena is cleared
        health.OnDeath += () => TransitionToState(PlayerState.Death);
    }

    private void OnDisable() {
        playerInputActions.Player.Attack.performed -= OnAttackPerformed;
        playerInputActions.Player.Disable();
        LevelEvents.OnArenaCleared -= SetMaxScreenX;
    }
    private void SetMaxScreenX()
    {
        movement.SetMaxScreenX(5000f);
    }
    private void Update()
    {
        if(Time.timeScale ==0f) return;

        if (CurrentState == PlayerState.Attacking || CurrentState == PlayerState.Hurt)
        {
            movement.SetMovementDirection(Vector2.zero);
            return; 
        }
        Vector2 inputVector = GetMovementVectorNormalized();
        movement.SetMovementDirection(inputVector);
        if (inputVector.magnitude > 0)
            TransitionToState(PlayerState.Walking);
        else
            TransitionToState(PlayerState.Idle);
    }
    private void OnAttackPerformed(InputAction.CallbackContext context){
        if (combat.CanAttack() && CurrentState != PlayerState.Hurt && CurrentState != PlayerState.Death && CurrentState != PlayerState.Attacking) {
            TransitionToState(PlayerState.Attacking);
        }
    }
    public void OnAttackAnimationHit()
    {
        combat.ExecuteAttack();
        BackToIdle();
    }
    public void TransitionToState(PlayerState newState)
    {
        if (CurrentState == newState) return;

        CurrentState = newState;
        playerAnim.SwitchAnimation(CurrentState);
        if(CurrentState == PlayerState.Death)
        {
            GameManager.Instance.EndGame();
        }
    }
    public void BackToIdle() => TransitionToState(PlayerState.Idle);

    private Vector2 GetMovementVectorNormalized()
    {
        Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>();

        inputVector =  inputVector.normalized;
        return inputVector;
    }
}
