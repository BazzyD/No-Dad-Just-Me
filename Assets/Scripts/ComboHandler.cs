using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ComboEntry
{
    public List<AttackType> sequence; // The buttons (e.g., Light, Light, Heavy)
    public AttackData data;           // The ScriptableObject file
}

public class ComboHandler : MonoBehaviour
{

    private PlayerBrain brain; 
    private PlayerAnimator playerAnimator;
    private CharacterMovement movement;
    private VisualJumper visualJumper;

    [Header("Combo Settings")]   
    [SerializeField] private float comboExpiryTime = 0.8f;
    [SerializeField] private List<ComboEntry> allAttacks;
    [SerializeField] private AttackData heavyRunAttack;
    [SerializeField] private AttackData lightRunAttack;
    [SerializeField] private AttackData juggle;

    
    private Dictionary<string, AttackData> comboTree = new();
    private List<AttackType> currentSequence = new();
    private AttackType? bufferedInput = null;
    private bool isCurrentlyAttacking = false;
    public bool IsCurrentlyAttacking => isCurrentlyAttacking;
    private float lastInputTime;
    private float lastAttackStartTime;
    private AttackData currentMoveData;
    private void Awake()
    {
        brain = GetComponent<PlayerBrain>();
        playerAnimator = GetComponentInChildren<PlayerAnimator>();
        movement = GetComponent<CharacterMovement>();
        visualJumper = GetComponentInChildren<VisualJumper>();

        InitializeComboTree();
        lastInputTime = 0;
    }

    private void InitializeComboTree(){
        comboTree.Clear();
        foreach (var entry in allAttacks)
        {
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
        // If we are ALREADY attacking (even if it was a run attack), 
        // we should try to buffer regardless of the 'wasRunning' flag.
        
        if (isCurrentlyAttacking) 
        {
            float timeSinceStart = Time.time - lastAttackStartTime;
            if (timeSinceStart >= currentMoveData.lockoutTime && timeSinceStart < currentMoveData.totalDuration && !bufferedInput.HasValue) 
            {
                bufferedInput = type;
                Debug.Log($"Buffered {type}");
            }
            return; // Exit after buffering
        }

        // If we aren't attacking yet, then check if we should start a Run Attack or Normal
        if (wasRunning)
        {
            ExecuteRunAttack(type);
        }
        else
        {
            // START NEW COMBO
            currentSequence.Clear();
            currentSequence.Add(type);
            ExecuteMove(GetMoveFromSequence(currentSequence));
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
    }

    private void ExecuteRunAttack(AttackType type)
    {
        if (type == AttackType.Heavy)
        {
            currentMoveData = heavyRunAttack;
        }
        else if (type == AttackType.Light)
        {
            currentMoveData = lightRunAttack;
        }
        else if(type == AttackType.Juggle)
        {
            currentMoveData = juggle;
            Debug.Log("Executing juggling attack");
        }
        lastAttackStartTime = Time.time;
        isCurrentlyAttacking = true;
        bufferedInput = null;
        Debug.Log($"Executing {currentMoveData.animationName}");
        playerAnimator.PlayAttackAnimation(currentMoveData.animationName);
    }

    public void OnAnimationFinished(string moveName){
        // If the move that just finished isn't the one we are currently tracking, 
        // it's a "ghost" event from the previous move. IGNORE IT.
        Debug.Log($"{!isCurrentlyAttacking} {currentMoveData == null} {string.IsNullOrEmpty(moveName)} {moveName != currentMoveData.animationName}");
        Debug.Log($"{isCurrentlyAttacking} {currentMoveData} {moveName} {currentMoveData.animationName}");
        if (!isCurrentlyAttacking || currentMoveData == null || string.IsNullOrEmpty(moveName) || moveName != currentMoveData.animationName) 
        {
            Debug.Log("got here");
            if(moveName.Contains("Run") || moveName.Contains("Juggling")){
                Debug.Log("dident get here");
                isCurrentlyAttacking = false;
                brain.TransitionToState(PlayerState.Idle);
                return;
            }
        }

        if (bufferedInput.HasValue)
        {
            currentSequence.Add(bufferedInput.Value);
            ExecuteMove(GetMoveFromSequence(currentSequence));
        }
        else
        {
            isCurrentlyAttacking = false;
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
    public bool ExecuteJuggling()
    {
        if (bufferedInput.HasValue && bufferedInput.Value == AttackType.Light)
        {
            isCurrentlyAttacking = true;
            bufferedInput = null;
            Debug.Log("true");
            ExecuteRunAttack(AttackType.Juggle);
            return true;
        }
        else {
            Debug.Log("false");
            isCurrentlyAttacking = false;
            bufferedInput = null;
            OnAnimationFinished("Juggling");
            return false;
        }
    }
    public bool IsInJuggableState()
    {
        // Only return true if we are currently mid-LightRun or already Juggling
        return isCurrentlyAttacking && (currentMoveData == lightRunAttack || currentMoveData == juggle);
    }
}