using UnityEngine;
public class AreaEntitySpawner : MonoBehaviour
{
    [SerializeField] private EnemyPool _enemyPool;
    [SerializeField] private Transform _player;

    [SerializeField, Min(0f)] private float _spawnDistance = 10f;

    [SerializeField, Min(0f)] private float _resetDistance = 15f;

    private Enemy _currentEnemy;
    private bool _canSpawn = true;
    private bool _canDespawn;

    void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, _player.position);

        if(_currentEnemy != null)
        {
            //エネミーがいるかつスポナーから離れるとでスポーンフラグオン
            _canDespawn =  distanceToPlayer > _resetDistance;
            return;
        }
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
            _canDespawn = false;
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
        if(!_canDespawn)
        {
            return;
        }
        //消える：_currentEnemyが解除され、active(false)に。
        if(TryStopTrackingEnemy(enemy))
        {
            _enemyPool.Release(enemy);
        }
    }

    private void HandlePetrified(Enemy enemy)
    {
        TryStopTrackingEnemy(enemy);
    }

    private bool TryStopTrackingEnemy(Enemy enemy)
    {
        if(_currentEnemy != enemy )
        {
            return false;
        }
        _currentEnemy.OnDespawnRequested -= HandleDespawnRequested;
        _currentEnemy.OnPetrefied -= HandlePetrified;
        _currentEnemy = null;
        return true;
    }
}
