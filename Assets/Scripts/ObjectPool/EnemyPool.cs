using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private MedusaController _medusaController;
    [SerializeField] private PetrifiedEnemyManager _petrifiedEnemyManager;
    [SerializeField] private Camera _camera;
    [SerializeField, Min(0)] private int _initialPoolSize;
    private bool _isInitialized;

    private Stack<Enemy> _pool = new();
    void Awake()
    {
        if(_enemyPrefab == null ||
        _medusaController == null ||
        _petrifiedEnemyManager == null ||
        _camera == null)
        {
            Debug.LogError($"{this}SerializeFieldが未割り当てです。");
            enabled = false;
            return;
        }
        //プレハブの成功判断
        if(!_enemyPrefab.ValidateReferences())
        {
            enabled = false;
            return;
        }
        //initialPoolSize分のオブジェクトを作成しておく。
        for(int i = 0; i < _initialPoolSize; i++)
        {
            Enemy newEnemy = CreateEnemy();
            newEnemy.gameObject.SetActive(false);
            _pool.Push(newEnemy);
        }
        _isInitialized = true;
    }
    public Enemy Get(Vector3 position)
    {
        if(!_isInitialized)
        {
            Debug.LogError("Poolの初期化が失敗しています。",this);
            return null;
        }
        Enemy newEnemy;
        if(_pool.Count > 0)
        {
            newEnemy = _pool.Pop();
        }
        else
        {
            newEnemy = CreateEnemy();
        }
        newEnemy.Spawn(position);
        return newEnemy;
    }

    public void Release(Enemy enemy)
    {
        if(enemy == null || _pool.Contains(enemy))
        {
            return;
        }
        enemy.Despawn();
        _pool.Push(enemy);
    }
    private Enemy CreateEnemy()
    {
        //エネミーを初期化して作成。
        Enemy enemy = Instantiate(_enemyPrefab, transform);
        enemy.Initialize(_medusaController,_petrifiedEnemyManager, _camera);
        return enemy;

    }

}
