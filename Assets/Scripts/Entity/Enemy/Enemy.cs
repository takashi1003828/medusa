using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private MedusaDetectionTarget _medusaDetectiontarget;

    private IPoolable[] _poolables;

    void Awake()
    {
        if(!ValidateReferences())
        {
            Debug.LogError($"{this}SerializeFieldが未参照です。");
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
    public void Initialize(MedusaController medusaController)
    {
        _medusaDetectiontarget.Initialize(medusaController);
    }

    public void Spawn(Vector3 position)
    {
        transform.position = position;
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
        if(_medusaDetectiontarget == null)
        {
            Debug.LogError("EnemyにDetectionTargetが設定されていません");
            return false;
        }
        return true;
    }
}
