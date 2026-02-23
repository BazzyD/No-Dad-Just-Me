using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private GameInput gameInput;
    [SerializeField] private SpriteRenderer characterSprite;
    [SerializeField] private float maxScreenY = 48f;
    [SerializeField] private float minScreenY = -48f;


    private bool isMoving;

    private void Update()
    {
        Vector2 inputVector = gameInput.GetMovementVectorNormalized();

        Vector3 moveDir = new(inputVector.x, inputVector.y, 0);
        Vector3 nextPosition = transform.position + moveSpeed * Time.deltaTime * moveDir;

        nextPosition.y = Mathf.Clamp(nextPosition.y, minScreenY, maxScreenY);
        transform.position = nextPosition;

        isMoving = moveDir != Vector3.zero;

        if (inputVector.x > 0) {
        // Face Right
        transform.localScale = new Vector3(1, 1, 1);
        } 
        else if (inputVector.x < 0) {
            // Face Left
            transform.localScale = new Vector3(-1, 1, 1);
        }

        characterSprite.sortingOrder = (int)(transform.position.y * -100);
    }

    public bool IsMoving()
    {
        return isMoving;
    }
}
