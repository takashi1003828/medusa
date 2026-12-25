using UnityEngine;

public class EnemyVisual : MonoBehaviour, IPoolable
{
    [SerializeField] private EntityPresenter _entityPresenter;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [SerializeField] private int _normalOrder = 20;
    [SerializeField] private int _petrifiedOrder = 5;
    void Awake()
    {
        if(_entityPresenter == null ||
        _spriteRenderer == null)
        {
            Debug.Log("SerializeFieldが未割り当て", this);
            enabled = false;
            return;
        }
    }
    void Reset()
    {
        TryGetComponent<EntityPresenter>(out _entityPresenter);
    }
    void OnEnable()
    {
        _entityPresenter.OnReactionStateChanged += HandleReactionChanged;
    }
    void OnDisable()
    {
        if(_entityPresenter != null)
        {
            _entityPresenter.OnReactionStateChanged -= HandleReactionChanged;
        }
        
    }
    private void HandleReactionChanged(ReactionState previous, ReactionState current)
    {
        if(current == ReactionState.Petrification)
        {
            //石化したら背景と同じ描画オーダー
            _spriteRenderer.sortingOrder = _petrifiedOrder;
        }
    }
    void IPoolable.OnSpawn()
    {
        _spriteRenderer.sortingOrder = _normalOrder;
    }
    void IPoolable.OnDespawn()
    {
    }
}
