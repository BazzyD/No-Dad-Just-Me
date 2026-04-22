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
        //Debug.Log($"Animation Event: {moveName} finished");
        if (comboHandler != null)
        {
            comboHandler.OnAnimationFinished(moveName);
        }
    }
    public void TriggerVisualJump(float height) 
    {
        // Find how long the CURRENT animation clip is
        float duration = anim.GetCurrentAnimatorStateInfo(0).length;
        visualJumper.ExecuteVisualJump(height, duration);
    }
}
