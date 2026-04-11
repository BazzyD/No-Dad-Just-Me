using UnityEngine;

[RequireComponent(typeof(Animator))]
public class SimpleExplodableItem : SimpleThrowableItem{
    [SerializeField] private float explosionRadius =3f;
    [SerializeField] private float explosionForce = 50f;
    [SerializeField] private float hitStopDuration = 1.5f;
    [SerializeField] private float hitStopTimeScale = 0f;
    [SerializeField] private LayerMask hurtableLayers;

    private Animator anim;
    protected override void Awake(){
        base.Awake();
        anim = GetComponent<Animator>();
    }

    protected override void OnImpact(Collider2D hit)
    {
        Explode();
    }

    public void Explode(){
        anim.Play("Explode");
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius, hurtableLayers);
        foreach(Collider2D enemy in hits)
        {
            if (enemy.TryGetComponent<IDamageable>(out var damageable)) {
                damageable.TakeDamage(transform.position,explosionForce,3);
                CombatManager.Instance.RequestHitEffects(hitStopDuration, hitStopTimeScale); // Hit-stop!
            }
        }
        Destroy(gameObject, 0.5f); // Delay destroy to allow explosion animation to play
    }

    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }

   
}
