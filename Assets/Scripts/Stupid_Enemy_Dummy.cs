using UnityEngine;

public class Stupid_Enemy_Dummy : MonoBehaviour, IDamageable
{
    private int stepCounter = 0;
    private int moveSpeed = 5;
    [SerializeField] private float maxScreenY = 48f;
    [SerializeField] private float minScreenY = -48f;
     
    [SerializeField] private float health = 100f;

    
    private void Update()
    {
        Vector3 moveDir;
        stepCounter ++;

        if(stepCounter > 10000)
        {
            stepCounter =1;
            moveDir = new Vector3(1, 0, 0); // Move right
        }
        else
        {
            moveDir = new Vector3(-1, 0, 0); // Move left
        }
        Vector3 nextPosition = transform.position + moveSpeed * Time.deltaTime * moveDir;

        nextPosition.y = Mathf.Clamp(nextPosition.y, minScreenY, maxScreenY);
        transform.position = nextPosition;

    }
    
    
    
    public void TakeDamage(float damageAmount)
    {
        //health -= damageAmount;
        Debug.Log($"Enemy Dummy took {damageAmount} damage. Remaining health: {health}");

        // if (health <= 0)
        // {
        //     Die();
        // }
    }

    private void Die()
    {
        Debug.Log("Enemy Dummy has died.");
        // Add death logic here (e.g., play animation, disable object, etc.)
        gameObject.SetActive(false);
    }
}