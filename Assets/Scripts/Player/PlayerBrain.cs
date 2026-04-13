using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterMovement))]
[RequireComponent(typeof(CharacterCombat))]
[RequireComponent(typeof(PlayerAnimator))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(ItemInteractor))]
[RequireComponent(typeof(ComboHandler))]
public class PlayerBrain : MonoBehaviour
{
    public PlayerState CurrentState { get; private set; } = PlayerState.Idle;
    private PlayerInputActions playerInputActions;
    private PlayerAnimator playerAnim;
    private CharacterMovement movement;
    private CharacterCombat combat;
    private ItemInteractor itemInteractor;
    private Health health;
    private ComboHandler comboHandler;
    private void Awake(){
        playerInputActions = new PlayerInputActions();
        movement = GetComponent<CharacterMovement>();
        combat = GetComponent<CharacterCombat>();
        playerAnim = GetComponent<PlayerAnimator>();
        health = GetComponent<Health>();
        itemInteractor = GetComponent<ItemInteractor>();
        comboHandler = GetComponent<ComboHandler>();
    }
    private void Start()
    {
        movement.SetCanMove();
    }
    private void OnEnable() {
        playerInputActions.Player.Enable();
        // Listen for the Attack button here!
        playerInputActions.Player.LightAttack.performed += OnLightAttackPerformed;
        playerInputActions.Player.HeavyAttack.performed += OnHeavyAttackPerformed;
        LevelEvents.OnArenaCleared += SetMaxScreenX; // Reset the screen bounds when the arena is cleared
        health.OnDeath += () => TransitionToState(PlayerState.Death);
    }

    private void OnDisable() {
        playerInputActions.Player.LightAttack.performed -= OnLightAttackPerformed;
        playerInputActions.Player.HeavyAttack.performed -= OnHeavyAttackPerformed;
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

        if (CurrentState == PlayerState.Attacking || CurrentState == PlayerState.Hurt || comboHandler.IsCurrentlyAttacking)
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
    private void OnLightAttackPerformed(InputAction.CallbackContext context){
        OnAttackPerformed(AttackType.Light);
    }
    private void OnHeavyAttackPerformed(InputAction.CallbackContext context){
        OnAttackPerformed(AttackType.Heavy);
    }
    private void OnAttackPerformed(AttackType attackType){
        if (CurrentState == PlayerState.Hurt ||
            CurrentState == PlayerState.Death || 
            CurrentState == PlayerState.PickingUp || 
            CurrentState == PlayerState.Throwing) 
            {
                return; 
            }

        if (itemInteractor.CanInteract(out bool isThrowing) || itemInteractor.IsHoldingItem)
        {
            if (isThrowing || itemInteractor.IsHoldingItem) 
            {
                TransitionToState(PlayerState.Throwing);
            }
            else 
            {
                TransitionToState(PlayerState.PickingUp);
            }
            return;
        }

        comboHandler.ProcessInput(attackType);
        TransitionToState(PlayerState.Attacking);

    }

    public void TransitionToState(PlayerState newState)
    {
        if (CurrentState == newState) return;

        CurrentState = newState;
        bool isHoldingItem = itemInteractor.IsHoldingItem;
        playerAnim.SwitchAnimation(CurrentState, isHoldingItem);
        if(CurrentState == PlayerState.Death)
        {
            GameManager.Instance.EndGame();
        }
    }

    private Vector2 GetMovementVectorNormalized()
    {
        Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>();

        inputVector =  inputVector.normalized;
        return inputVector;
    }
}
