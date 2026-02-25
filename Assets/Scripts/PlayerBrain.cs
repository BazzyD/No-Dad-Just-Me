using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterMovement))]
[RequireComponent(typeof(CharacterCombat))]
public class PlayerBrain : MonoBehaviour
{
    private PlayerInputActions playerInputActions;
    private CharacterMovement movement;
    private CharacterCombat combat;
    private void Awake(){
        playerInputActions = new PlayerInputActions();
        movement = GetComponent<CharacterMovement>();
        combat = GetComponent<CharacterCombat>();
    }
    private void OnEnable() {
        playerInputActions.Player.Enable();
        // Listen for the Attack button here!
        playerInputActions.Player.Attack.performed += OnAttackPerformed;
    }

    private void OnDisable() {
        playerInputActions.Player.Disable();
        playerInputActions.Player.Attack.performed -= OnAttackPerformed;
    }

    private void Update()
    {
        Vector2 inputVector = GetMovementVectorNormalized();
        movement.SetMovementDirection(inputVector);
    }
    private void OnAttackPerformed(InputAction.CallbackContext context){
        combat.TryAttack();
    }
    public Vector2 GetMovementVectorNormalized()
    {
        Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>();

        inputVector =  inputVector.normalized;
        return inputVector;
    }
}
