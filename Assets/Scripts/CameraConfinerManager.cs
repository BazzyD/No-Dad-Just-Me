using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineConfiner2D))]
public class CameraConfinerManager : MonoBehaviour
{
    private CinemachineConfiner2D confiner;

    private void Awake()
    {
        confiner = GetComponent<CinemachineConfiner2D>();
    }

    private void OnEnable()
    {
        // Listen for when the Arena starts
        LevelEvents.OnArenaStarted += LockCamera;
        // Listen for when the Arena is cleared
        LevelEvents.OnArenaCleared += UnlockCamera;
    }

    private void OnDisable()
    {
        LevelEvents.OnArenaStarted -= LockCamera;
        LevelEvents.OnArenaCleared -= UnlockCamera;
    }

    private void LockCamera(PolygonCollider2D arenaBounds)
    {
        // Tell the camera: "You can only stay inside THIS box now"
        confiner.BoundingShape2D = arenaBounds;
        
        // This is the "magic" line that prevents a glitchy snap
        confiner.InvalidateBoundingShapeCache();
    }

    private void UnlockCamera()
    {
        // Tell the camera: "You are free to follow the player anywhere"
        confiner.BoundingShape2D = null;
        
        // Clear the cache again for a smooth transition
        confiner.InvalidateBoundingShapeCache();
    }
}