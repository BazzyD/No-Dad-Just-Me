using System;
using Unity.Mathematics;
using UnityEngine;
public class CharacterMovement : MonoBehaviour
{
    private SpriteRenderer characterSprite;


    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float maxScreenY = 15.5f;
    [SerializeField] private float minScreenY = -15.5f;
    [SerializeField] private float minScreenX = -16.5f;
    [SerializeField] private float maxScreenX = -16.5f;
    [SerializeField] private float wallOffset = 2f;
    [SerializeField] private float slideFriction = 1f;
    
    private float runSpeedMultiplier = 2f;
    private bool isRunning = false;
    private bool canMove = false;
    public bool CanMove = false;

    private bool isMoving;
    private Vector3 moveDir;
    private Vector3 slideVelocity;

    private void Awake(){
        characterSprite = GetComponentInChildren<SpriteRenderer>();
    }
    private void OnEnable(){
        LevelEvents.OnArenaStarted += UpdateScreenBounds;
    }
    private void OnDisable(){
        LevelEvents.OnArenaStarted -= UpdateScreenBounds;
    }
    public void SetMovementDirection(Vector2 direction){
        moveDir = (Vector3)direction;
        if(slideVelocity.magnitude > 0.01f){
            moveDir = Vector3.zero;
            CanMove =false;
            return;
        }
        isMoving = moveDir != Vector3.zero; 
    }
    private void UpdateScreenBounds(PolygonCollider2D d){
        canMove = true;
        minScreenX = d.bounds.min.x + wallOffset;
        maxScreenX = d.bounds.max.x - wallOffset;
    }
    public void SetCanMove(){
        canMove= true;
    }
    public void SetMaxScreenX(float newMaxScreenX){
        maxScreenX = newMaxScreenX;
    }
    private void Update(){
        if (!canMove) return;
        
        float currentSpeed = isRunning ? moveSpeed * runSpeedMultiplier : moveSpeed;
        Vector3 inputMovement = currentSpeed * moveDir;

        if (slideVelocity.magnitude > 0.01f)
        {
            slideVelocity = Vector3.MoveTowards(slideVelocity, Vector3.zero, slideFriction * Time.deltaTime);
        }
        else
        {
            CanMove=true;
            slideVelocity = Vector3.zero;
        }

        Vector3 finalVelocity = slideVelocity.magnitude == 0f? inputMovement : slideVelocity;
        Vector3 nextPosition = transform.position + finalVelocity * Time.deltaTime;
        nextPosition.y = Mathf.Clamp(nextPosition.y, minScreenY, maxScreenY);
        nextPosition.x = Mathf.Clamp(nextPosition.x, minScreenX, maxScreenX);
        transform.position = nextPosition;
        // Face Right
        if(slideVelocity.magnitude == 0f){
        if (moveDir.x > 0) 
            transform.localScale = new Vector3(Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        // Face Left
        else if (moveDir.x < 0)
            transform.localScale = new Vector3(-Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        characterSprite.sortingOrder = (int)(transform.position.y * -100);
    }
    public void ApplySlide(Vector2 runDir, float slideForce){
        slideVelocity = (Vector3)runDir * slideForce;
    }

    public bool IsMoving() => isMoving;
    public void SetRunSpeed(bool isRunning){
        this.isRunning = isRunning;
    }
    
}
