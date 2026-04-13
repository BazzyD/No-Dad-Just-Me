using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
   private PlayerInputActions playerInputActions;
   public event Action<AttackType> OnAttackPerformed;
   public event Action<Vector2> OnRunStarted; // Notifies the brain to start running

   [Header("Run Settings")]
   [SerializeField] private float tapThreshold = 0.2f; // Max duration of a "short tap"
   [SerializeField] private float gapThreshold = 0.1f; // Max time between taps

   private float lastPressTime;
   private float lastReleaseTime;
   private bool lastPressWasShort;
   private Vector2 lastDirection;
   private float lastHorizontalValue;
   private void Awake(){
      playerInputActions = new PlayerInputActions();
   }
   private void OnEnable() {
      playerInputActions.Player.Enable();
      // Listen for the Attack button here!
      playerInputActions.Player.LightAttack.performed += OnLightAttackPerformed;
      playerInputActions.Player.HeavyAttack.performed += OnHeavyAttackPerformed;
   }
   private void OnDisable() {
      playerInputActions.Player.LightAttack.performed -= OnLightAttackPerformed;
      playerInputActions.Player.HeavyAttack.performed -= OnHeavyAttackPerformed;

      playerInputActions.Player.Disable();
   }
   private void Update()
   {
      // We poll the raw vector to check for state changes on specific axes
      Vector2 currentMove = playerInputActions.Player.Move.ReadValue<Vector2>();
      float currentX = currentMove.x;

      // 1. DETECT HORIZONTAL PRESS (Started)
      if (currentX != 0 && lastHorizontalValue == 0)
      {
         OnHorizontalPressStarted(currentX);
      }
      // 2. DETECT HORIZONTAL RELEASE (Canceled)
      else if (currentX == 0 && lastHorizontalValue != 0)
      {
         OnHorizontalPressCanceled();
      }

      lastHorizontalValue = currentX;
   }
   private void OnHorizontalPressStarted(float directionX)
   {
      float timeSinceLastRelease = Time.time - lastReleaseTime;

      // Now this only cares about Left/Right timing
      if (Mathf.Sign(directionX) == Mathf.Sign(lastDirection.x) && 
         timeSinceLastRelease < gapThreshold && 
         lastPressWasShort)
      {
         OnRunStarted?.Invoke(new Vector2(directionX, 0));
      }

      lastPressTime = Time.time;
   }

   private void OnHorizontalPressCanceled()
   {
      float duration = Time.time - lastPressTime;
      lastPressWasShort = duration < tapThreshold;
      lastReleaseTime = Time.time;
      
      // Store the direction of the release to compare with the next press
      lastDirection = new Vector2(lastHorizontalValue, 0); 
   }
   public Vector2 GetMovementVectorNormalized()
   {
      Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>();
      return inputVector.normalized;
   }
   private void OnLightAttackPerformed(InputAction.CallbackContext context){
      OnAttackPerformed?.Invoke(AttackType.Light);
   }
   private void OnHeavyAttackPerformed(InputAction.CallbackContext context){
      OnAttackPerformed?.Invoke(AttackType.Heavy);
   }
}