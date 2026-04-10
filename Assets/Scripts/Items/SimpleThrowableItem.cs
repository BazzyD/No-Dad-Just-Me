using UnityEngine;

public class SimpleThrowableItem : MonoBehaviour, IThrowable, IPickupable
{
    bool isThrowing = false;
    float currentThrowForce = 0f;
    float maxThrowForce = 0f;
    Vector3 throwDir = Vector3.zero;

    // Update is called once per frame
    void Update()
    {
        if (isThrowing)
        {
            transform.position += currentThrowForce * Time.deltaTime * throwDir;
            currentThrowForce -= Time.deltaTime; // Simulate drag
            if (currentThrowForce <= 0f)
            {
                Reset();
            }
        }

    }
    public void Pickup(Transform holdPoint)
    {
        transform.SetParent(holdPoint);
        transform.position = holdPoint.position;
        Reset();
    }
    public void Drop()
    {
        transform.SetParent(null);
    }
    public void Throw(Vector2 direction, float force)
    {
        Drop();
        isThrowing = true;
        maxThrowForce = force;
        currentThrowForce = maxThrowForce;
        throwDir = direction;
    }
    private void Reset()
    {
        isThrowing = false;
        currentThrowForce = 0f;
        maxThrowForce = 0f;
        throwDir = Vector3.zero;
    }
}
