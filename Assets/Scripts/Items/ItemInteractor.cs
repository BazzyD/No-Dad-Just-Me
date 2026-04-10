using UnityEngine;

public class ItemInteractor : MonoBehaviour
{

    [SerializeField] private Transform holdPoint;
    [SerializeField] private float detectionRadius = 1.5f;
    [SerializeField] private LayerMask itemLayer;
    [SerializeField] private float throwForce = 10f;

    private IPickupable currentHeldItem; 
    private IPickupable pendingItem;

    public bool IsHoldingItem => currentHeldItem != null;

    public bool CanInteract(out bool isThrowing)
    {
        isThrowing = IsHoldingItem;
        if (isThrowing) return true;

        // If not holding, check if something is on the ground
        pendingItem = ScanForItems();
        return pendingItem != null;
    }
    private IPickupable ScanForItems()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRadius, itemLayer);
        return hit?.GetComponent<IPickupable>();
    }
    public void OnPickupAnimationGrab()
    {
        if (pendingItem != null)
        {
            currentHeldItem = pendingItem;
            currentHeldItem.Pickup(holdPoint);
            pendingItem = null;
        }
    }

    // Called by Animation Event
    public void OnThrowAnimationRelease()
    {
        Vector2 throwDir = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
        if (currentHeldItem is IThrowable throwable)
        {
            throwable.Throw(throwDir, throwForce);
            currentHeldItem = null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.violet;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}