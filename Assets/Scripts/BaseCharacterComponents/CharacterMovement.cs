using System;
using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private float runSpeedMultiplier = 2f;
    private bool isRunning = false;
    private SpriteRenderer characterSprite;
    [SerializeField] private float maxScreenY = 15.5f;
    [SerializeField] private float minScreenY = -15.5f;
    [SerializeField] private float minScreenX = -16.5f;
    [SerializeField] private float maxScreenX = -16.5f;
    [SerializeField] private float wallOffset = 2f;
    private bool canMove = false;

    private Vector3 moveDir;
    private bool isMoving;
    private void Awake()
    {
        characterSprite = GetComponent<SpriteRenderer>();
    }
    private void OnEnable()
    {
        LevelEvents.OnArenaStarted += UpdateScreenBounds;
    }
    private void OnDisable()
    {
        LevelEvents.OnArenaStarted -= UpdateScreenBounds;
    }

    public void SetMovementDirection(Vector2 direction)
    {
        moveDir = (Vector3)direction;
        isMoving = moveDir != Vector3.zero;
        
    }

    private void UpdateScreenBounds(PolygonCollider2D d)
    {
        canMove = true;
        minScreenX = d.bounds.min.x + wallOffset;
        maxScreenX = d.bounds.max.x - wallOffset;
    }
    public void SetCanMove()
    {
        canMove= true;
    }
    public void SetMaxScreenX(float newMaxScreenX)
    {
        maxScreenX = newMaxScreenX;
    }


    private void Update()
    {
        if (!canMove) return;
        
        float currentSpeed = isRunning ? moveSpeed * runSpeedMultiplier : moveSpeed;

        Vector3 nextPosition = transform.position + currentSpeed * Time.deltaTime * moveDir;
        nextPosition.y = Mathf.Clamp(nextPosition.y, minScreenY, maxScreenY);
        nextPosition.x = Mathf.Clamp(nextPosition.x, minScreenX, maxScreenX);
        transform.position = nextPosition;

        // Face Right
        if (moveDir.x > 0) transform.localScale = new Vector3(Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        
        // Face Left
        else if (moveDir.x < 0)  transform.localScale = new Vector3(-Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        characterSprite.sortingOrder = (int)(transform.position.y * -100);
    }

    public bool IsMoving() => isMoving;
    public void SetRunSpeed(bool isRunning)
    {
        this.isRunning = isRunning;
    }
    
}
