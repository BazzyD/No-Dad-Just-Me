using System;
using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private SpriteRenderer characterSprite;
    [SerializeField] private float maxScreenY = 16.5f;
    [SerializeField] private float minScreenY = -16.5f;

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
        if (moveDir.x > 0) transform.localScale = new Vector3(Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        
        // Face Left
        else if (moveDir.x < 0)  transform.localScale = new Vector3(-Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        characterSprite.sortingOrder = (int)(transform.position.y * -100);
    }

    public bool IsMoving() => isMoving;
    
}
