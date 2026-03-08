using UnityEngine;
using System;

public static class LevelEvents{
    // This is the "Channel" for Arenas. 
    // It carries a PolygonCollider2D as its "message".
    public static event Action<PolygonCollider2D> OnArenaStarted;
    public static event Action OnArenaCleared;

    public static void RaiseArenaStarted(PolygonCollider2D newBounds)
    {
        OnArenaStarted?.Invoke(newBounds);
    }
    public static void RaiseArenaCleared()
    {
        OnArenaCleared?.Invoke();
    }
}
