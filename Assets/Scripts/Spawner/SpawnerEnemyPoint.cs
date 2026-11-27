using UnityEngine;

public class SpawnerEnemyPoint : MonoBehaviour
{
    private bool _occupied = false;
    public bool Occupied => _occupied;

    public void Occupy(Enemy enemy)
    {
        enemy.Died += ToFree;
        enemy.Despawned += ToFree;

        _occupied = true;
    }

    public void ToFree(Enemy enemy)
    {
        enemy.Died -= ToFree;
        enemy.Despawned -= ToFree;

        _occupied = false;
    }

    public void Reset()
    {
        _occupied = false;
    }
}