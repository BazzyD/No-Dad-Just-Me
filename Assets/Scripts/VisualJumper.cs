using UnityEngine;
using System.Collections;

public class VisualJumper : MonoBehaviour
{
    [Header("Jump Settings")]
    [SerializeField] private AnimationCurve jumpCurve; // Create an arc in the Inspector

    public void ExecuteVisualJump(float height, float duration)
    {
        // Stop current jump if we are already in the air (for juggling)
        StopAllCoroutines();
        StartCoroutine(JumpRoutine(height, duration));
    }

    private IEnumerator JumpRoutine(float height, float duration)
    {
        float elapsed = 0f;
        // Start from local (0,0,0) relative to the Root
        //Vector3 startPos = transform.localPosition;
        Vector3 startPos = Vector3.zero;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = elapsed / duration;
            
            // Get the height multiplier from the curve (0 to 1 and back to 0)
            float curveValue = jumpCurve.Evaluate(percent);
            
            // Move the child sprite UP on the local Y axis
            transform.localPosition = new Vector3(startPos.x, startPos.y + (curveValue * height), startPos.z);
            
            yield return null;
        }

        // Snap back to ground level
        transform.localPosition = startPos;
        GetComponentInParent<PlayerBrain>().OnGrounded();
        
    }
}

