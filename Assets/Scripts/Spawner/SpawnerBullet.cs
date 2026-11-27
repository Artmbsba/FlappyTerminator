using System.Collections.Generic;
using UnityEngine;

public class SpawnerBullet : MonoBehaviour
{
    [SerializeField] private Bullet _prefab;

    [SerializeField] private int _poolCapacity = 10;
    [SerializeField] private int _poolMaxSize = 10;

    private GenericPool<Bullet> _pool;

    private void Awake()
    {
        _pool = new GenericPool<Bullet>(_prefab, _poolCapacity, _poolMaxSize);
    }

    public void Reset()
    {
        List<Bullet> tempPool = _pool.GetActiveObjectsCopy();

        foreach (Bullet bullet in tempPool)
            RelaseToPool(bullet);
    }

    public void Shoot(Transform shootPoint, OwnerType owner, Vector2 direction)
    {
        Spawn(_pool, shootPoint, owner, direction);
    }
    private void Spawn(GenericPool<Bullet> pool,
                       Transform shootPoint, OwnerType owner, Vector2 direction)
    {
        Bullet bullet = pool.Get();

        bullet.ReturnToPool += RelaseToPool;

        bullet.transform.position = shootPoint.position;
        bullet.transform.rotation = shootPoint.rotation;

        bullet.SetOwner(owner);

        bullet.GetFlight(direction);
    }

    private void RelaseToPool(Bullet bullet)
    {
        bullet.ReturnToPool -= RelaseToPool;

        _pool.Release(bullet);
    }
}