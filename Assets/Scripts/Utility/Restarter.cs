using UnityEngine;

public class Restarter : MonoBehaviour
{
    [SerializeField] private Bird _bird;
    [SerializeField] private SpawnerEnemy _spawnerEnemy;
    [SerializeField] private SpawnerBullet _spawnerBulletEnemy;
    [SerializeField] private SpawnerBullet _spawnerBulletBird;
    [SerializeField] private SpawnerEnemyPoint[] _spawnerEnemyPoints;

    public void Reset()
    {
        _bird.Reset();
        _spawnerEnemy.Reset();
        _spawnerBulletEnemy.Reset();
        _spawnerBulletBird.Reset();

        foreach (var point in _spawnerEnemyPoints)
            point.Reset();
    }

#if UNITY_EDITOR
    [ContextMenu("Refresh Child Array")]
    private void RefreshChildArray()
    {
        int pointCount = transform.childCount;
        _spawnerEnemyPoints = new SpawnerEnemyPoint[pointCount];

        for (int i = 0; i < pointCount; i++)
            _spawnerEnemyPoints[i] = transform.GetChild(i).GetComponent<SpawnerEnemyPoint>();
    }
#endif
}