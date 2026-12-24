using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private MedusaDetectionTarget _medusaDetectiontarget;
    [SerializeField] private EnemyDetectedAction _enemyDetectedAction;
    [SerializeField] private ScreenExitDetector _screenExitDetector;
    [SerializeField] private PetrifiedHideArea _petrifiedHideArea;

    public event Action<Enemy> OnDespawnRequested;
    public event Action<Enemy> OnPetrefied;

    private IPoolable[] _poolables;

    void Awake()
    {
        if(!ValidateReferences())
        {
            enabled = false;
            return;
        }
        //インターフェースを持つクラスをキャッシュ
        _poolables = GetComponents<IPoolable>();
    }
    void Reset()
    {
        TryGetComponent<MedusaDetectionTarget>(out _medusaDetectiontarget);
    }

    void OnEnable()
    {
        _screenExitDetector.OnScreenExited += HandleScreenExited;
    }
    void OnDisable()
    {
        _screenExitDetector.OnScreenExited -= HandleScreenExited;
    }
    public void Initialize(MedusaController medusaController, PetrifiedEnemyManager petrifiedEnemyManager, Camera camera)
    {
        _medusaDetectiontarget.Initialize(medusaController);
        _enemyDetectedAction.Initialize(petrifiedEnemyManager);
        _screenExitDetector.Initialize(camera);
        _petrifiedHideArea.Initialize(medusaController);
    }

    public void Spawn(Vector3 position)
    {
        transform.position = position;
        _screenExitDetector.enabled = true;
        gameObject.SetActive(true);
        foreach(IPoolable poolable in _poolables)
        {
            poolable.OnSpawn();
        }
    }
    public void Despawn()
    {
        foreach(IPoolable poolable in _poolables)
        {
            poolable.OnDespawn();
        }
        gameObject.SetActive(false);
    }

    public bool ValidateReferences()
    {
        if(_medusaDetectiontarget == null ||
        _enemyDetectedAction == null ||
        _screenExitDetector == null ||
        _petrifiedHideArea == null)
        {
            Debug.LogError("EnemyにSerializeFieldが割り当てられていません");
            return false;
        }
        return true;
    }

    public void NotifyPetrified()
    {
        _screenExitDetector.enabled = false;
        OnPetrefied?.Invoke(this);
    }
    private void HandleScreenExited()
    {
        OnDespawnRequested?.Invoke(this);
    }
}
