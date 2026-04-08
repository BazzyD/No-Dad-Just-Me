using UnityEngine;
public interface IPickupable
{
    void Pickup(Transform holdPoint);
    void Drop();
}
