using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private SpriteRenderer characterSprite;
    [SerializeField] private float maxScreenY = 48f;
    [SerializeField] private float minScreenY = -48f;

    private Vector3 moveDir;
    private bool isMoving;
    private void Awake()
    {
        characterSprite = GetComponent<SpriteRenderer>();
    }
    
    public void SetMovementDirection(Vector2 direction)
    {
        moveDir = (Vector3)direction;
        isMoving = moveDir != Vector3.zero;
    }

    private void Update()
    {
        Vector3 nextPosition = transform.position + moveSpeed * Time.deltaTime * moveDir;
        nextPosition.y = Mathf.Clamp(nextPosition.y, minScreenY, maxScreenY);
        transform.position = nextPosition;

        // Face Right
        if (moveDir.x > 0) transform.localScale = new Vector3(1, 1, 1);
        
        // Face Left
        else if (moveDir.x < 0)  transform.localScale = new Vector3(-1, 1, 1);

        characterSprite.sortingOrder = (int)(transform.position.y * -100);
    }

    public bool IsMoving() => isMoving;
    
}
