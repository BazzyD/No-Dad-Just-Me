using System.Collections;
using UnityEngine;

public class Enemy_Dummy : MonoBehaviour, IDamageable
{
    [SerializeField] private float health = 100f;

    [Header("Visuals")]
    [SerializeField] private Material defaultMaterial; 
    [SerializeField] private Material flashMaterial;

    [Header("Combat Settings")]
    [SerializeField] private float knockUpHeight = 4f;
    [SerializeField] private float knockBackDistance = 3f;
    [SerializeField] private float totalFlightTime = 0.4f;

    private bool isInvunerable = false;
    private Coroutine activeFlashRoutine;
    private SpriteRenderer spriteRenderer;

    private void Start() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    public void TakeDamage(Vector3 hitDirection, float damageAmount, int comboStep = 0)
    {
        if(isInvunerable) return;

        // Calculate if hit is from left or right relative to player position
        // If player is at (0,0) and enemy is at (2,0), push direction is (1,0)
        float pushDir = (transform.position.x - hitDirection.x > 0) ? 1f : -1f;
        Vector3 impactDir = new Vector3(pushDir, 0, 0);
        
        //health -= damageAmount;
        Debug.Log($"Enemy Dummy took {damageAmount} damage. Remaining health: {health}");

        // if (health <= 0)
        // {
        //     Die();
        //     return;
        // }

        if (activeFlashRoutine != null) 
        {
            StopCoroutine(activeFlashRoutine);
        }

        if(comboStep == 3)
        {
            activeFlashRoutine = StartCoroutine(KnockUpCoroutine(impactDir)); // Knock up on finisher
        }
        else
        {
            // Standard small flinch pushback
            transform.position += impactDir * (knockBackDistance /2); 
            activeFlashRoutine =StartCoroutine(HitFlashRoutine());
        }
    }
    
    private IEnumerator HitFlashRoutine() {
        spriteRenderer.material = flashMaterial;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.material = defaultMaterial;
    }

    private IEnumerator KnockUpCoroutine(Vector3 hitDirection)
    {
        isInvunerable = true; // Make the dummy invulnerable during the knock-up effect
        spriteRenderer.material = flashMaterial;

        Vector3 startPos = transform.position;
        // The Landing: Full distance, back to original Y
        Vector3 landPos = startPos + new Vector3(hitDirection.x * knockBackDistance, 0, 0);

        // --- PHASE 1: JUMPING UP ---
        float elapsedTime = 0f;
        while (elapsedTime < totalFlightTime) // Total duration (up + down)
        {
            elapsedTime += Time.unscaledDeltaTime;; 
            float t = elapsedTime / totalFlightTime;
            
            // Every 0.05 seconds, swap between Solid White and Normal
            spriteRenderer.material = (Time.time % 0.1f > 0.05f) ? flashMaterial : defaultMaterial;

            // Use a Sine wave to create a smooth arc in one loop
            float xPos = Mathf.Lerp(startPos.x, landPos.x, t);
            // Parabolic arc math: 4 * height * t * (1 - t)
            // This is a standard math formula for a clean jump arc
            float yOffset = 4 * knockUpHeight * t * (1 - t);
            
            transform.position = new Vector3(xPos, startPos.y + yOffset, 0);
        
            yield return null;
        }

        // Finalize
        transform.position = landPos;
        spriteRenderer.material = defaultMaterial;
        
        yield return new WaitForSeconds(0.2f); // Recovery time
        isInvunerable = false;
    }

    private void Die()
    {
        Debug.Log("Enemy Dummy has died.");
        // Add death logic here (e.g., play animation, disable object, etc.)
        gameObject.SetActive(false);
    }
    
}