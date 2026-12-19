using System;
using UnityEngine;

public class PlayerClearChecker : MonoBehaviour
{
    [SerializeField] private LayerMask _goalLayer;
    [SerializeField] private BoxCollider2D _entityCollider;
    [SerializeField] private EntityPresenter _entityPresenter;
    private bool _isCleared;
    private Bounds EntityBounds => _entityCollider.bounds;
    public event Action GameClear;
    void Awake()
    {
        if(_entityCollider == null ||
        _entityPresenter == null)
        {
            Debug.LogError($"{this}SerializeFieldが未割り当てです。");
            enabled = false;
            return;
        }
    }
    void Reset()
    {
        TryGetComponent<BoxCollider2D>(out _entityCollider);
        TryGetComponent<EntityPresenter>(out _entityPresenter);
    }
    void LateUpdate()
    {
        if(_isCleared)
        {
           return; 
        }
        if(CheckGoal())
        {
            //クリアイベント発火
            _isCleared = true;
            _entityPresenter.enabled = false;
            GameClear?.Invoke();
        }
    }
    private bool CheckGoal()
    {
        Collider2D hit = Physics2D.OverlapBox(EntityBounds.center, EntityBounds.size, 0f,_goalLayer);

        return hit != null;
    }
}
