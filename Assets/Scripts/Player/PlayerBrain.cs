using UnityEngine;

[RequireComponent(typeof(CharacterMovement))]
[RequireComponent(typeof(CharacterCombat))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(ItemInteractor))]
[RequireComponent(typeof(ComboHandler))]
[RequireComponent(typeof(InputHandler))]
public class PlayerBrain : MonoBehaviour
{
    public PlayerState CurrentState { get; private set; } = PlayerState.Idle;
    private InputHandler inputHandler;
    private PlayerAnimator playerAnim;
    private CharacterMovement movement;
    private ItemInteractor itemInteractor;
    private Health health;
    private ComboHandler comboHandler;

    private bool isRunLatched = false;
    private Vector2 latchedRunDirection;
    private void Awake(){
        inputHandler = GetComponent<InputHandler>();
        movement = GetComponent<CharacterMovement>();
        playerAnim = GetComponentInChildren<PlayerAnimator>();
        health = GetComponent<Health>();
        itemInteractor = GetComponent<ItemInteractor>();
        comboHandler = GetComponent<ComboHandler>();
    }
    private void Start(){
        movement.SetCanMove();
    }
    private void OnEnable() {
        inputHandler.OnAttackPerformed += OnAttackPerformed;
        inputHandler.OnRunStarted += HandleRunStarted;
        LevelEvents.OnArenaCleared += SetMaxScreenX; // Reset the screen bounds when the arena is cleared
        health.OnDeath += () => TransitionToState(PlayerState.Death);
    }
    private void OnDisable() {
        inputHandler.OnAttackPerformed -= OnAttackPerformed;
        inputHandler.OnRunStarted -= HandleRunStarted;
        LevelEvents.OnArenaCleared -= SetMaxScreenX;
    }
    private void SetMaxScreenX(){
        movement.SetMaxScreenX(5000f);
    }
    private void Update(){
        if(Time.timeScale ==0f) return;

        if (CurrentState == PlayerState.Attacking ||
            CurrentState == PlayerState.Hurt || 
            comboHandler.IsCurrentlyAttacking)
        {
            movement.SetMovementDirection(Vector2.zero);
            return; 
        }

        Vector2 inputVector = inputHandler.GetMovementVectorNormalized();
        if (isRunLatched)
        {
            // Check if the player is trying to turn around or stop
            CheckRunInterrupts(inputVector);
        }
            if (isRunLatched)
        {
            // STICKY LOGIC: Override the horizontal input with our latched direction,
            // but allow the vertical input (Up/Down) to work normally.
            inputVector.x = latchedRunDirection.x;
            
            movement.SetRunSpeed(true);
            TransitionToState(PlayerState.Running);
        }
        else
        {
            movement.SetRunSpeed(false);
            if (inputVector.magnitude > 0)
                TransitionToState(PlayerState.Walking);
            else
                TransitionToState(PlayerState.Idle);
        }

        movement.SetMovementDirection(inputVector);
    }
    
    private void HandleRunStarted(Vector2 direction)
    {
        // We only start a run if we are in a state that allows it (Idle/Walking)
        if (!itemInteractor.IsHoldingItem &&
            (CurrentState == PlayerState.Idle || CurrentState == PlayerState.Walking))
        {
            isRunLatched = true;
            latchedRunDirection = direction;
            TransitionToState(PlayerState.Running);
        }
    }

    private void OnAttackPerformed(AttackType attackType){
        if (CurrentState == PlayerState.Hurt ||
            CurrentState == PlayerState.Death || 
            CurrentState == PlayerState.PickingUp || 
            CurrentState == PlayerState.Throwing) 
            {
                return; 
            }
        
        bool wasRunning = isRunLatched;
        if(wasRunning)
            StopRunning();

        if (!wasRunning &&( itemInteractor.CanInteract(out bool isThrowing) || itemInteractor.IsHoldingItem)){
            if (isThrowing || itemInteractor.IsHoldingItem) {
                TransitionToState(PlayerState.Throwing);
            }
            else {
                TransitionToState(PlayerState.PickingUp);
            }
            return;
        }

        comboHandler.ProcessInput(attackType,wasRunning);
        TransitionToState(PlayerState.Attacking);
    }

    public void TransitionToState(PlayerState newState){
        if (CurrentState == newState) return;
        //Debug.Log($"Transitioning from {CurrentState} to {newState}");

        CurrentState = newState;
        bool isHoldingItem = itemInteractor.IsHoldingItem;
        playerAnim.SwitchAnimation(CurrentState, isHoldingItem);
        if(CurrentState == PlayerState.Death){
            GameManager.Instance.EndGame();
        }
    }
    private void CheckRunInterrupts(Vector2 currentInput)
    {
        // 1. If the player pushes in the OPPOSITE direction, kill the run.
        if (currentInput.x != 0 && Mathf.Sign(currentInput.x) != Mathf.Sign(latchedRunDirection.x))
        {
            StopRunning();
        }
    }
    private void StopRunning()
    {
        // 1. Unlatch the logic
        isRunLatched = false;
        latchedRunDirection = Vector2.zero;

        // 2. Tell the movement component to slow down
        // (Assuming your Movement script has a SetRunSpeed or similar)
        movement.SetRunSpeed(false); 

        // 3. Update the state machine back to Idle or Walking
        // We check the input to see if we should be walking or idling
        if (inputHandler.GetMovementVectorNormalized() == Vector2.zero)
        {
            TransitionToState(PlayerState.Idle);
        }
        else
        {
            TransitionToState(PlayerState.Walking);
        }
    }
}