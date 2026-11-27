using System;
using UnityEngine;

[RequireComponent(typeof(LifeTimeCounter))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(LinearMover))]
[RequireComponent(typeof(Shooter))]
public class Enemy : MonoBehaviour, IHazard
{
    [SerializeField] private float _lifeTime = 30f;
    [SerializeField] private float _speed = -1f;

    private LifeTimeCounter _timer;
    private Health _health;
    private LinearMover _linearMover;
    private Shooter _shooter;
    private Vector2 _direction;

    public Health Health => _health;

    public event Action<Enemy> Died;
    public event Action<Enemy> Despawned;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _timer = GetComponent<LifeTimeCounter>();
        _linearMover = GetComponent<LinearMover>();
        _shooter = GetComponent<Shooter>();
    }

    private void OnEnable()
    {
        _health.Died += OnDeath;
        _timer.TimeUped += OnDespawned;

        _timer.StartCounter(_lifeTime);
    }

    private void Update()
    {
        _linearMover.Move(_direction, _speed);
        Shoot();
    }

    private void OnDisable()
    {
        _health.Died -= OnDeath;
        _timer.TimeUped -= OnDespawned;
    }

    public void SetDirection(Vector2 direction)
    {
        _direction = direction;
    }

    public void SetSpawnerBullet(SpawnerBullet spawnerBullet)
    {
        _shooter.SetSpawnerBullet(spawnerBullet);
    }

    private void OnDespawned()
    {
        Despawned?.Invoke(this);
    }

    private void OnDeath()
    {
        Died?.Invoke(this);
    }

    private void Shoot()
    {
        _shooter.MakeShot(OwnerType.Enemy,_direction);
    }
}