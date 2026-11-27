using UnityEngine;

public class Shooter : MonoBehaviour
{
    [SerializeField] private ShootPoint _shootPoint;
    [SerializeField] private float _coolDown = 2f;

    private SpawnerBullet _spawnerBullet;

    private float _lastShootTime;

    public void MakeShot(OwnerType owner, Vector2 direction)
    {
        if (Time.time - _lastShootTime < _coolDown)
            return;

        if (_spawnerBullet != null)
        {
            _lastShootTime = Time.time;
            _spawnerBullet.Shoot(_shootPoint.transform, owner, direction);
        }
    }

    public void SetSpawnerBullet(SpawnerBullet spawnerBullet)
    {
        _spawnerBullet = spawnerBullet;
    }
}
