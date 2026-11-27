using System;
using UnityEngine;

public class HitHandler : MonoBehaviour
{
    private OwnerType _ownerType;

    public event Action<Collider2D> Collided;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsNotFriendly(collision))
            Collided.Invoke(collision);
    }

    public void SetOwner(OwnerType ownerType)
    {
        _ownerType = ownerType;
    }

    private bool IsNotFriendly(Collider2D collision)
    {
        if (_ownerType == OwnerType.Bird && collision.TryGetComponent<Bird>(out _))
            return false;
        else if (_ownerType == OwnerType.Enemy && collision.TryGetComponent<Enemy>(out _))
            return false;
        else
            return true;
    }
}