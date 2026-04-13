using UnityEngine;
[CreateAssetMenu(fileName = "NewAttack", menuName = "Combat/AttackData")]
public class AttackData : ScriptableObject 
{
    public string animationName;
    public float lockoutTime;
    public float totalDuration;
    public float damage;
    // We can add knockback, SFX, etc. later
}