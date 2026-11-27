using System;
using UnityEngine;

[RequireComponent(typeof(LifeTimeCounter))]
[RequireComponent(typeof(HitHandler))]
[RequireComponent(typeof(LinearMover))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float _lifeTime = 5f;
    [SerializeField] private float _speed = 10f;

    private LifeTimeCounter _timer;
    private HitHandler _hitHandler;
    private LinearMover _linearMover;

    public event Action<Bullet> ReturnToPool;

    private void Awake()
    {
        _timer = GetComponent<LifeTimeCounter>();
        _hitHandler = GetComponent<HitHandler>();
        _linearMover = GetComponent<LinearMover>();
    }

    private void OnEnable()
    {
        _hitHandler.Collided += OnHandlerHit;

        _timer.TimeUped += OnEndOfLife;

        _timer.StartCounter(_lifeTime);
    }

    private void OnDisable()
    {
        _hitHandler.Collided -= OnHandlerHit;

        _timer.TimeUped -= OnEndOfLife;
    }

    public void SetOwner(OwnerType owner)
    {
        _hitHandler.SetOwner(owner);
    }

    public void GetFlight(Vector2 direction)
    {
        _linearMover.Move(direction, _speed);
    }

    private void OnEndOfLife()
    {
        ReturnToPool?.Invoke(this);
    }

    private void OnHandlerHit(Collider2D collision)
    {
        if (collision.TryGetComponent(out Health health))
            health.TakeDamage();

        OnEndOfLife();
    }
}
