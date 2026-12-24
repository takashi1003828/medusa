using System.Collections.Generic;
using UnityEngine;

public class PetrifiedEnemyManager : MonoBehaviour
{
    [SerializeField] private EnemyPool _enemyPool;
    [SerializeField] private MedusaController _medusaController;
    [SerializeField, Min(1)] private int _maxPetrifiedEnemies = 3;

    private Queue<Enemy> _petrifiedEnemies = new();
    void Awake()
    {
        if(_enemyPool == null ||
        _medusaController == null)
        {
            Debug.LogError("SerializeFieldが未割り当てです。",this);
        }
    }
    void OnEnable()
    {
        _medusaController.OnGazeCompleted += HandleGazeCompleted;
    }
    void OnDisable()
    {
        _medusaController.OnGazeCompleted -= HandleGazeCompleted;
    }
    public void Register(Enemy enemy)
    {
        if(enemy == null || _petrifiedEnemies.Contains(enemy))
        {
            return;
        }
        _petrifiedEnemies.Enqueue(enemy);
    }
    private void HandleGazeCompleted()
    {
        //上限が大幅に超えている時を想定してwhileを採用
        while (_petrifiedEnemies.Count > _maxPetrifiedEnemies)
        {
            Enemy oldestEnemy = _petrifiedEnemies.Dequeue();
            _enemyPool.Release(oldestEnemy);
        }
    }
}
