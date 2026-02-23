using Unity.Cinemachine;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CinemachineImpulseSource))]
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

    [Header("Audio")]
    [SerializeField] private AudioClip[] lightHitSounds; // Array for multiple sounds!
    [SerializeField] private AudioClip[] heavyHitSound;
    [SerializeField] private AudioClip[] landHitSound;

    private bool isInvunerable = false;
    private Coroutine activeFlashRoutine;
    private SpriteRenderer spriteRenderer;

    private void Start() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(Vector3 hitDirection, float damageAmount, int comboStep = 0){
        if(isInvunerable) return;

        // Calculate if hit is from left or right relative to player position
        float pushDir = (transform.position.x - hitDirection.x > 0) ? 1f : -1f;
        Vector3 impactDir = new Vector3(pushDir, 0, 0);
        
        //health -= damageAmount;
        Debug.Log($"Enemy Dummy took {damageAmount} damage. Remaining health: {health}");

        // if (health <= 0){
        //     Die();
        //     return;
        // }

        if (activeFlashRoutine != null) {
            StopCoroutine(activeFlashRoutine);
        }

        if(comboStep == 3){
            if (heavyHitSound.Length > 0) {
                int randomIdx = Random.Range(0, heavyHitSound.Length);
                AudioManager.Instance.PlaySFX(heavyHitSound[randomIdx]);
            }
            GetComponent<CinemachineImpulseSource>().GenerateImpulse(1.0f);
            activeFlashRoutine = StartCoroutine(KnockUpCoroutine(impactDir)); // Knock up on finisher

        }
        else{
            // Standard small flinch pushback
            if (lightHitSounds.Length > 0) {
                int randomIdx = Random.Range(0, lightHitSounds.Length);
                AudioManager.Instance.PlaySFX(lightHitSounds[randomIdx]);
            }
            transform.position += impactDir * (knockBackDistance /2); 
            activeFlashRoutine =StartCoroutine(HitFlashRoutine());
        }
    }
    
    private IEnumerator HitFlashRoutine() {
        spriteRenderer.material = flashMaterial;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.material = defaultMaterial;
    }

    private IEnumerator KnockUpCoroutine(Vector3 hitDirection){
        isInvunerable = true; // Make the dummy invulnerable during the knock-up effect
        spriteRenderer.material = flashMaterial;

        Vector3 startPos = transform.position;
        Vector3 landPos = startPos + new Vector3(hitDirection.x * knockBackDistance, 0, 0);

        float elapsedTime = 0f;
        while (elapsedTime < totalFlightTime)
        {
            elapsedTime += Time.unscaledDeltaTime;; 
            float t = elapsedTime / totalFlightTime;
            
            // Every 0.05 seconds, swap between Solid White and Normal
            spriteRenderer.material = (Time.time % 0.1f > 0.05f) ? flashMaterial : defaultMaterial;

            // Use a Sine wave to create a smooth arc in one loop
            float xPos = Mathf.Lerp(startPos.x, landPos.x, t);
            // Parabolic arc math: 4 * height * t * (1 - t) formula for a clean jump arc
            float yOffset = 4 * knockUpHeight * t * (1 - t);
            
            transform.position = new Vector3(xPos, startPos.y + yOffset, 0);
        
            yield return null;
        }

        // Finalize
        transform.position = landPos;
        spriteRenderer.material = defaultMaterial;
        if (landHitSound.Length > 0) {
            int randomIdx = Random.Range(0, landHitSound.Length);
            AudioManager.Instance.PlaySFX(landHitSound[randomIdx]);
        }
        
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