using UnityEngine;
[RequireComponent(typeof(CharacterAnimator))]
public class PlayerAnimator : MonoBehaviour
{
    private CharacterAnimator animatorTool;
    private void Awake(){
        animatorTool = GetComponent<CharacterAnimator>();
    }

    public void SwitchAnimation(PlayerState currentState){
        switch (currentState)
        {
            case PlayerState.Idle:
                animatorTool.Play("Idle");
                break;
            case PlayerState.Walking:
                animatorTool.Play("Walk");
                break;
            case PlayerState.Attacking:
                animatorTool.Play("Player_Punch_01");
                break;
            case PlayerState.Hurt:
                animatorTool.Play("Hurt", false);
                break;
            case PlayerState.Death:
                animatorTool.Play("Death", false);
                break;
        }
    }
}