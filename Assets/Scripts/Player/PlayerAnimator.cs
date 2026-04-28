using UnityEngine;
[RequireComponent(typeof(CharacterAnimator))]
public class PlayerAnimator : MonoBehaviour
{
    private CharacterAnimator animatorTool;
    private bool juggleToggle = false;
    private void Awake(){
        animatorTool = GetComponent<CharacterAnimator>();
    }

    public void SwitchAnimation(PlayerState currentState, bool isHolding=false){
        switch (currentState)
        {
            case PlayerState.Idle:
                animatorTool.Play(isHolding ? "Idle_Holding" : "Idle");
                break;
            case PlayerState.Walking:
                animatorTool.Play(isHolding ? "Walk_Holding" : "Walk");
                break;
            case PlayerState.Running:
                animatorTool.Play(isHolding ? "Run_Holding" : "Run");
                break;
            case PlayerState.PickingUp:
                animatorTool.Play("Pickup", false);
                break;
            case PlayerState.Throwing:
                animatorTool.Play("Throwing", false);
                break;
            case PlayerState.Attacking:
                break;
            case PlayerState.Hurt:
                animatorTool.Play("Hurt", false);
                break;
            case PlayerState.Death:
                animatorTool.Play("Death", false);
                break;
        }
    }
    
    public void PlayAttackAnimation(string animationName) 
    {
        string stateToPlay = animationName;
        if (animationName == "Juggling") 
    {
        stateToPlay = juggleToggle ? "Juggling_A" : "Juggling_B";
        juggleToggle = !juggleToggle; 
    }
        animatorTool.Play(stateToPlay,false);
    }
}