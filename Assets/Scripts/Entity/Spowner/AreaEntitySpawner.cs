using UnityEngine;
public class AreaEntitySpawner : MonoBehaviour
{
    [SerializeField] private EnemyPool _enemyPool;
    [SerializeField] private Transform _player;

    [SerializeField, Min(0f)] private float _spawnDistance = 10f;

    [SerializeField, Min(0f)] private float _resetDistance = 15f;

    private Enemy _currentEnemy;
    private bool _canSpawn = true;

    void Update()
    {
        if(_currentEnemy != null)
        {
            return;
        }
        float distanceToPlayer = Vector2.Distance(transform.position, _player.position);

        if(distanceToPlayer > _resetDistance)
        {
            _canSpawn = true;
            return;
        }
        if(!_canSpawn)
        {
            return;
        }
        if(distanceToPlayer < _spawnDistance)
        {
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        Enemy newEnemy = _enemyPool.Get(transform.position);
        if(newEnemy == null)
        {
            return;
        }
        _currentEnemy = newEnemy;
        _currentEnemy.OnDespawnRequested += HandleDespawnRequested;
        _currentEnemy.OnPetrefied += HandlePetrified;
        _canSpawn = false;
    }

    private void HandleDespawnRequested(Enemy enemy)
    {
        //消える：_currentEnemyが解除され、active(false)に。
        if(TryStopTrackingEnemy(enemy))
        {
            _enemyPool.Release(enemy);
        }
    }

    private void HandlePetrified(Enemy enemy)
    {
        //石化：管理のみ解除。石化Managerで人数を管理。
        _currentEnemy = null;
    }

    private bool TryStopTrackingEnemy(Enemy enemy)
    {
        if(_currentEnemy != enemy)
        {
            return false;
        }
        _currentEnemy.OnDespawnRequested -= HandleDespawnRequested;
        _currentEnemy.OnPetrefied -= HandlePetrified;
        _currentEnemy = null;
        return true;
    }
}
