using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerEnemy : MonoBehaviour
{
    [SerializeField] private float _minDelay = 2f;
    [SerializeField] private float _maxDelay = 10f;
    [SerializeField] private SpawnerBullet _spawnerBullet;
    [SerializeField] private Enemy[] _enemyPrefabs;
    [SerializeField] private SpawnerEnemyPoint[] _spawnerPoints;
    [SerializeField] private int _poolCapacity = 10;
    [SerializeField] private int _poolMaxSize = 10;
    [SerializeField] private Vector2 _directionEnemy = Vector2.left;

    private Dictionary<Enemy, GenericPool<Enemy>> _pools = new();
    private Dictionary<Enemy, GenericPool<Enemy>> _enemyToPool = new();

    private Coroutine _coroutine;

    public event Action Kiiled;

    private void Awake()
    {
        foreach (var prefab in _enemyPrefabs)
            _pools[prefab] = new GenericPool<Enemy>(prefab, _poolCapacity, _poolMaxSize);
    }

    private void Start()
    {
        PrepareEnemy();

        _coroutine = StartCoroutine(DelaySpawn());
    }

    public void Reset()
    {
        StopCoroutine(_coroutine);

        List<Enemy> activeEnemys = new List<Enemy>(_enemyToPool.Keys);

        foreach (Enemy enemy in activeEnemys)
            OnDespawn(enemy);

        _enemyToPool.Clear();

        _coroutine = StartCoroutine(DelaySpawn());
    }

    private IEnumerator DelaySpawn()
    {
        while (enabled)
        {
            float delay = UnityEngine.Random.Range(_minDelay, _maxDelay);
            float timer = 0f;

            while (timer < delay)
            {
                timer += Time.deltaTime;

                yield return null;
            }

            PrepareEnemy();
        }
    }

    private void PrepareEnemy()
    {
        SpawnerEnemyPoint randomPoint = GetRandomSpawnerPoint();

        if (randomPoint == null)
            return;

        Enemy randomEnemy = _enemyPrefabs[GetRandomNumber(_enemyPrefabs.Length)];

        Enemy enemy = _pools[randomEnemy].Get();

        _enemyToPool[enemy] = _pools[randomEnemy];
        enemy.SetSpawnerBullet(_spawnerBullet);

        randomPoint.Occupy(enemy);

        enemy.Died += OnKilled;
        enemy.Despawned += OnDespawn;

        enemy.transform.rotation = Quaternion.identity;
        enemy.transform.position = DefinePosition(randomPoint);
        enemy.SetDirection(_directionEnemy);
    }

    private void OnKilled(Enemy enemy)
    {
        Kiiled?.Invoke();

        ReturnToPool(enemy);
    }

    private void OnDespawn(Enemy enemy)
    {
        ReturnToPool(enemy);
    }

    private void ReturnToPool(Enemy enemy)
    {
        enemy.Despawned -= OnDespawn;
        enemy.Died -= OnKilled;

        if (_enemyToPool.TryGetValue(enemy, out var pool))
        {
            pool.Release(enemy);

            _enemyToPool.Remove(enemy);
        }
    }

    private SpawnerEnemyPoint GetRandomSpawnerPoint()
    {
        List<SpawnerEnemyPoint> freePoints = new List<SpawnerEnemyPoint>();

        foreach (SpawnerEnemyPoint point in _spawnerPoints)
            if (point.Occupied == false)
                freePoints.Add(point);

        if (freePoints.Count == 0)
            return null;

        return freePoints[GetRandomNumber(freePoints.Count)];
    }

    private int GetRandomNumber(int maxRandomNumber)
    {
        int minRandomNumber = 0;

        return UnityEngine.Random.Range(minRandomNumber, maxRandomNumber);
    }

    private Vector3 DefinePosition(SpawnerEnemyPoint spawnerPoint)
    {
        return spawnerPoint.transform.position;
    }

#if UNITY_EDITOR
    [ContextMenu("Refresh Child Array")]
    private void RefreshChildArray()
    {
        int pointCount = transform.childCount;
        _spawnerPoints = new SpawnerEnemyPoint[pointCount];

        for (int i = 0; i < pointCount; i++)
            _spawnerPoints[i] = transform.GetChild(i).GetComponent<SpawnerEnemyPoint>();
    }
#endif
}
