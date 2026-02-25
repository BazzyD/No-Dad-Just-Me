using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

[RequireComponent(typeof(CinemachineImpulseSource))]
public class KnockbackReceiver : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private float knockUpHeight = 4f;
    [SerializeField] private float knockBackDistance = 3f;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }
    private void OnEnable()
    {
        health.OnTakeDamage += HandleKnockback;
    }
    private void OnDisable()
    {
        health.OnTakeDamage -= HandleKnockback;
    }

    public void HandleKnockback(Vector3 hitDirection, float damageAmount, int comboStep = 0){
        // Calculate if hit is from left or right relative to the hit position
        float pushDir = (transform.position.x - hitDirection.x > 0) ? 1f : -1f;
        Vector3 impactDir = new Vector3(pushDir, 0, 0);


        if(comboStep == 3)
            StartCoroutine(KnockUpCoroutine(impactDir));
        
        else transform.position += impactDir * (knockBackDistance /2); 
        
    }

    private IEnumerator KnockUpCoroutine(Vector3 hitDirection){
        
        health.IsInvincible = true; // Make the dummy invulnerable during the knock-up effect

        Vector3 startPos = transform.position;
        Vector3 landPos = startPos + new Vector3(hitDirection.x * knockBackDistance, 0, 0);

        float elapsedTime = 0f;
        while (elapsedTime < health.TotalFlightTime)
        {
            elapsedTime += Time.unscaledDeltaTime;; 
            float t = elapsedTime / health.TotalFlightTime;
            
            // Use a Sine wave to create a smooth arc in one loop
            float xPos = Mathf.Lerp(startPos.x, landPos.x, t);
            // Parabolic arc math: 4 * height * t * (1 - t) formula for a clean jump arc
            float yOffset = 4 * knockUpHeight * t * (1 - t);
            transform.position = new Vector3(xPos, startPos.y + yOffset, 0);

            yield return null;
        }
        GetComponent<CinemachineImpulseSource>().GenerateImpulse(1.0f);
        // Finalize
        transform.position = landPos;
        
        yield return new WaitForSeconds(0.2f); // Recovery time
        health.IsInvincible = false;
    }
}
