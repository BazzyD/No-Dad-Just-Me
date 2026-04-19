using UnityEngine;

public class AnimationEventProxy : MonoBehaviour
{
    private ItemInteractor itemInteractor;
    private ComboHandler comboHandler;
    private CharacterCombat characterCombat;
    private void Awake()
    {
        itemInteractor = GetComponentInParent<ItemInteractor>();
        comboHandler = GetComponentInParent<ComboHandler>();
        characterCombat = GetComponentInParent<CharacterCombat>();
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
}
