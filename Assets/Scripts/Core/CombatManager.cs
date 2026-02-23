using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using System;

public class CombatManager : MonoBehaviour {
    // Singleton pattern
    public static CombatManager Instance;

    private bool isWaiting;

    private void Awake() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Call this whenever a hit connects
    public void RequestHitEffects(float duration, float timeScale) {
        if (isWaiting) return;
        StartCoroutine(DoHitStop(duration, timeScale));
    }


    private IEnumerator DoHitStop(float duration, float timeScale) {
        isWaiting = true;
        
        float originalTimeScale = Time.timeScale;
        Time.timeScale = timeScale; // Usually 0.05f or 0

        // Use WaitForSecondsRealtime because timeScale is 0!
        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = originalTimeScale;
        isWaiting = false;
    }


}