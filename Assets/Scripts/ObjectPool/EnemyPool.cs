using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    [SerializeField] private EntityPresenter _enemyPrefab;
    [SerializeField] private int _initialPoolSize;

    private Stack<EntityPresenter> _pool = new();
    void Awake()
    {
        //initialPoolSize分のオブジェクトを作成しておく。
        for(int i = 0; i < _initialPoolSize; i++)
        {
            EntityPresenter newEnemy = CreateEnemy();
            newEnemy.gameObject.SetActive(false);
            _pool.Push(newEnemy);
        }
    }
    public EntityPresenter Get(Vector3 position)
    {
        EntityPresenter newEnemy;
        if(_pool.Count > 0)
        {
            newEnemy = _pool.Pop();
        }
        else
        {
            newEnemy = CreateEnemy();
        }
        newEnemy.transform.position = position;
        newEnemy.gameObject.SetActive(true);
        IPoolable[] poolables = newEnemy.GetComponents<IPoolable>();
        foreach(IPoolable poolable in poolables)
        {
            poolable.OnSpawn();
        }
        return newEnemy;
    }

    public void Release(EntityPresenter enemy)
    {
        if(enemy == null || _pool.Contains(enemy))
        {
            return;
        }
        IPoolable[] poolables = enemy.GetComponents<IPoolable>();
        foreach(IPoolable poolable in poolables)
        {
            poolable.OnDespawn();
        }
        enemy.gameObject.SetActive(false);
        _pool.Push(enemy);
    }
    private EntityPresenter CreateEnemy()
    {
        return Instantiate(_enemyPrefab, transform);
    }

}
