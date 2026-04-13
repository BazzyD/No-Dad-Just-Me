using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ComboEntry
{
    public List<AttackType> sequence; // The buttons (e.g., Light, Light, Heavy)
    public AttackData data;           // The ScriptableObject file
}

[RequireComponent(typeof(PlayerAnimator))]
public class ComboHandler : MonoBehaviour
{
    [SerializeField] private float comboExpiryTime = 0.8f;
    [SerializeField] private List<ComboEntry> allAttacks; // Assign your 16 ScriptableObjects in the Inspector
    
    // This will hold your 16 ScriptableObjects
    // Key: The sequence (e.g. "Light", "LightLight", "LightHeavy")
    private Dictionary<string, AttackData> comboTree = new();


    private List<AttackType> currentSequence = new();
    private AttackType? bufferedInput = null;
    
    private bool isCurrentlyAttacking = false;
    public bool IsCurrentlyAttacking => isCurrentlyAttacking;
    private float lastInputTime;
    private float lastAttackStartTime;
    private AttackData currentMoveData;

    // We'll need these to talk to the other components
    private PlayerBrain brain; 
    private CharacterCombat combat;
    private PlayerAnimator playerAnimator;

    private void Awake()
    {
        brain = GetComponent<PlayerBrain>();
        combat = GetComponent<CharacterCombat>();
        playerAnimator = GetComponent<PlayerAnimator>();
        
        // Initialize your dictionary here (or via Inspector later)
        InitializeComboTree();
    }

    private void InitializeComboTree()
    {
        comboTree.Clear();
        foreach (var entry in allAttacks)
        {
            // Convert the list of enums to a string key (e.g., "LightLightHeavy")
            string key = string.Join("", entry.sequence);
            
            if (!comboTree.ContainsKey(key))
            {
                comboTree.Add(key, entry.data);
            }
            else
            {
                Debug.LogWarning($"Duplicate combo sequence found: {key}");
            }
        }
    }

    public void ProcessInput(AttackType type, bool wasRunning) 
    {
        lastInputTime = Time.time;

        if (!isCurrentlyAttacking) 
        {
            // START NEW COMBO
            currentSequence.Clear();
            currentSequence.Add(type);
            ExecuteMove(GetMoveFromSequence(currentSequence));
        }
        else 
        {
            // TRY TO BUFFER NEXT STEP
            float timeSinceStart = Time.time - lastAttackStartTime;

            if (timeSinceStart >= currentMoveData.lockoutTime && timeSinceStart < currentMoveData.totalDuration) 
            {
                bufferedInput = type;
                Debug.Log($"Buffered {type} attack!");
            }
        }
    }

    private void ExecuteMove(AttackData data)
    {
        if (data == null) {
            isCurrentlyAttacking = false;
            brain.TransitionToState(PlayerState.Idle);
            return;
        }

        currentMoveData = data;
        lastAttackStartTime = Time.time;
        isCurrentlyAttacking = true;
        bufferedInput = null; // Clear buffer when move starts

        playerAnimator.PlayAttackAnimation(data.animationName);
        // Note: CharacterCombat.ExecuteAttack will still be called by the Animation Event
    }

    // This is called by the Animation Event at the VERY END of the clip
    public void OnAnimationFinished(string moveName)
    {
        // If the move that just finished isn't the one we are currently tracking, 
        // it's a "ghost" event from the previous move. IGNORE IT.
        if (!isCurrentlyAttacking || currentMoveData == null || string.IsNullOrEmpty(moveName) || moveName != currentMoveData.animationName) 
        {
            return;
        }
        if (bufferedInput.HasValue)
        {
            currentSequence.Add(bufferedInput.Value);
            ExecuteMove(GetMoveFromSequence(currentSequence));
        }
        else
        {
            isCurrentlyAttacking = false;
            Debug.Log($"AnimationFinished back to idle");
            brain.TransitionToState(PlayerState.Idle);
        }
    }

    private void Update() 
    {
        if (currentSequence.Count > 0 && Time.time - lastInputTime > comboExpiryTime) 
        {
            ResetCombo();
        }
    }

    public void ResetCombo() 
    {
        currentSequence.Clear();
        isCurrentlyAttacking = false;
        bufferedInput = null;
    }

    private AttackData GetMoveFromSequence(List<AttackType> sequence)
    {
        // Convert the list to a string key like "LightHeavy"
        string key = string.Join("", sequence);
        if (comboTree.TryGetValue(key, out AttackData data)) return data;
        
        return null; // Move not found
    }
}