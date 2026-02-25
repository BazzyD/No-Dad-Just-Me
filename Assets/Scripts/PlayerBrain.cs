using UnityEngine;

[RequireComponent(typeof(CharacterMovement))]
public class PlayerBrain : MonoBehaviour
{
    private PlayerInputActions playerInputActions;
    private CharacterMovement movement;
    private void Awake(){
        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();
        movement = GetComponent<CharacterMovement>();
    }
    private void Update()
    {
        // Get the input
        Vector2 inputVector = GetMovementVectorNormalized();
        
        // Tell the motor to move!
        movement.SetMovementDirection(inputVector);
    }
    public Vector2 GetMovementVectorNormalized()
    {
        Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>();

        inputVector =  inputVector.normalized;
        return inputVector;
    }
}
