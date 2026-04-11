using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SimpleThrowableItem : MonoBehaviour, IThrowable, IPickupable
{
    protected bool isThrowing = false;
    private float damage = 5f;
    [SerializeField] protected LayerMask impactLayers; 
    protected Rigidbody2D rb;


    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static; 
    }

    public virtual void Pickup(Transform holdPoint)
    {
        isThrowing = false;
        rb.bodyType = RigidbodyType2D.Static;
        rb.linearVelocity = Vector2.zero;
        
        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
    }
    public virtual void Drop()
    {
        transform.SetParent(null);
    }
    public virtual void Throw(Vector2 direction, float force)
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        Drop();

        rb.simulated = true;                   
        rb.WakeUp();
        rb.linearVelocity = Vector2.zero;
        isThrowing = true;

        Vector2 throwVector = (direction.normalized + Vector2.up * 0.5f).normalized;
        rb.AddForce(throwVector * force, ForceMode2D.Impulse);
    }
    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isThrowing) return;

        if (((1 << collision.gameObject.layer) & impactLayers) != 0)
        {
            Debug.Log($"{collision.gameObject.name}");
            isThrowing = false;
            OnImpact(collision.collider);
        }
    }

    protected virtual void OnImpact(Collider2D hit)
    {
        if (hit.TryGetComponent<IDamageable>(out var damageable)) {
            damageable.TakeDamage(transform.position,damage);
        }
        
    }
}
