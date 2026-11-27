using System;
using UnityEngine;

[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(ScoreCounter))]
[RequireComponent(typeof(CollisionHandler))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Shooter))]
public class Bird : MonoBehaviour
{
    [SerializeField] private SpawnerBullet _spawnerBullet;

    private Shooter _shooter;
    private InputReader _inputReader;
    private Mover _mover;
    private ScoreCounter _counterScore;
    private CollisionHandler _collisionHandler;
    private Health _health;

    public Health Health => _health;

    public event Action Died;

    private void Awake()
    {
        _shooter = GetComponent<Shooter>();
        _inputReader = GetComponent<InputReader>();
        _mover = GetComponent<Mover>();
        _counterScore = GetComponent<ScoreCounter>();
        _collisionHandler = GetComponent<CollisionHandler>();
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        _collisionHandler.CollisionDetected += OnDeath;
        _inputReader.ClickedJump += Jump;
        _inputReader.ClickedShot += OnShoot;
        _health.Died += OnDeath;
    }

    private void OnDisable()
    {
        _collisionHandler.CollisionDetected -= OnDeath;
        _inputReader.ClickedJump -= Jump;
        _inputReader.ClickedShot -= OnShoot;
        _health.Died -= OnDeath;
    }

    public void Reset()
    {
        _counterScore.Reset();
        _mover.Reset();
    }

    public void SetScore()
    {
        _counterScore.Add();
    }

    private void Jump()
    {
        _mover.Jump();
    }

    private void OnShoot()
    {
        _shooter.SetSpawnerBullet(_spawnerBullet);
        _shooter.MakeShot(OwnerType.Bird, transform.right);
    }

    private void OnDeath()
    {
        Died?.Invoke();
    }
}
