using System.Collections;
using UnityEngine;

public class AnimationEventProxy : MonoBehaviour
{
    private ItemInteractor itemInteractor;
    private ComboHandler comboHandler;
    private CharacterCombat characterCombat;
    private VisualJumper visualJumper;
    private Animator anim;
    private void Awake()
    {
        itemInteractor = GetComponentInParent<ItemInteractor>();
        comboHandler = GetComponentInParent<ComboHandler>();
        characterCombat = GetComponentInParent<CharacterCombat>();
        visualJumper = GetComponentInParent<VisualJumper>();
        anim = GetComponentInParent<Animator>();
    }

    public void ExecuteAttack()
    {
        if (characterCombat != null)
        {
            characterCombat.ExecuteAttack();
        }
    }
    public void OnPickupAnimationGrab()
    {
        if (itemInteractor != null)
        {
            itemInteractor.OnPickupAnimationGrab();
        }
    }
    public void OnThrowAnimationRelease()
    {
        if (itemInteractor != null)
        {
            itemInteractor.OnThrowAnimationRelease();
        }
    }
    public void OnAnimationFinished(string moveName)
    {
        if (comboHandler != null)
        {
            comboHandler.OnAnimationFinished(moveName);
        }
    }
    public void TriggerVisualHeavyJump(float height) 
    {
        StartCoroutine(HeavyJumpRoutine(height));
    }
    private IEnumerator HeavyJumpRoutine(float height)
    {
        float duration = anim.GetCurrentAnimatorStateInfo(0).length;
        visualJumper.ExecuteVisualJump(height, duration-0.2f);

        yield return new WaitForSeconds(duration + 0.3f);

        OnAnimationFinished("HeavyRunAttack");
    }
    public void TriggerVisualLightJump(float height) 
    {
        // Find how long the CURRENT animation clip is
        
        float duration = anim.GetCurrentAnimatorStateInfo(0).length;
        visualJumper.ExecuteVisualJump(height, duration+0.4f);
    }
    public void TriggerJuggling(float height) 
    {
        float duration = anim.GetCurrentAnimatorStateInfo(0).length;
        if(comboHandler.ExecuteJuggling())
            visualJumper.ExecuteVisualJump(height, duration);
    }
}
