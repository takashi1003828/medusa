using System.Collections.Generic;
using UnityEngine;

public class EnemyPoolTester : MonoBehaviour
{
    [SerializeField] private EnemyPool _enemyPool;
    [SerializeField] private Transform _spawnPoint;

    private Stack<Enemy> _activeEnemies = new();

    [ContextMenu("Spawn Enemy")]
    private void SpawnEnemy()
    {
        if(Application.isPlaying == false)
        {
            return;
        }
        Enemy newEnemy = _enemyPool.Get(_spawnPoint.position);
        if(newEnemy == null)
        {
            return;
        }
        _activeEnemies.Push(newEnemy);
        Debug.Log($"Get:ID{newEnemy.GetInstanceID()}");
        //インスタンスIDとは？
    }

    [ContextMenu("Release Enemy")]
    private void ReleaseEnemy()
    {
        if(Application.isPlaying == false)
        {
            return;
        }
        if(_activeEnemies.Count <= 0)
        {
            return;
        }   
        Enemy releacedEnemy = _activeEnemies.Pop();
        _enemyPool.Release(releacedEnemy);
        Debug.Log($"Releaced:ID{releacedEnemy.GetInstanceID()}");
    }

    [ContextMenu("Release All Enemy")]
    private void ReleaseAllEnemy()
    {
        if(Application.isPlaying == false)
        {
            return;
        }
        if(_activeEnemies.Count <= 0)
        {
            return;
        } 
        int currentEnemyCount = _activeEnemies.Count;
        for(int i = 0; currentEnemyCount > i; i++)
        {  
            Enemy releacedEnemy = _activeEnemies.Pop();
            _enemyPool.Release(releacedEnemy);
            Debug.Log($"Releaced:ID{releacedEnemy.GetInstanceID()}");
        }
    }
}
