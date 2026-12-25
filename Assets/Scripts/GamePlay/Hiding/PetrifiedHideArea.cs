using UnityEngine;

public class PetrifiedHideArea : MonoBehaviour, IPoolable
{
    [SerializeField] private BoxCollider2D _petrifiedHideArea; 
    [SerializeField] private EntityPresenter _entityPresenter;
    private MedusaController _medusaController;
    private bool _pendingActivation;
    private bool _isSubscribed;
    void Awake()
    {
        if(_petrifiedHideArea == null ||
        _entityPresenter == null)
        {
            Debug.LogError("SerializeFieldが未割り当てです。");
            enabled = false;
            return;
        }
    }
    void OnEnable()
    {
        _entityPresenter.OnReactionStateChanged += HandlePetrifiedState;
        TrySubscribe();
    }
    void OnDisable()
    {
        if(_entityPresenter != null)
        {
            _entityPresenter.OnReactionStateChanged -= HandlePetrifiedState;
        }
        if(_medusaController != null)
        {
            _medusaController.OnGazeCompleted -= HandleGazeCompleted;
            _isSubscribed = false;
        }
    }
    public void Initialize(MedusaController medusaController)
    {
        if(TrySetMedusaController(medusaController))
        {
            TrySubscribe();
        }
    }
    void IPoolable.OnSpawn()
    {
        _pendingActivation = false;
        _petrifiedHideArea.enabled = false;
    }
    void IPoolable.OnDespawn()
    {
        _pendingActivation = false;
        _petrifiedHideArea.enabled = false;
    }
    private void HandlePetrifiedState(ReactionState previous, ReactionState current)
    {
        if(current == ReactionState.Petrification)
        {
            _pendingActivation = true;
        }
    }

    private void HandleGazeCompleted()
    {
        if(!_pendingActivation)
        {
            return;
        }
        _petrifiedHideArea.enabled = true;
        _pendingActivation = false;
    }

    private bool TrySetMedusaController(MedusaController medusaController)
    {
        bool canSet = _medusaController == null && medusaController != null;
        if(!canSet)
        {
            return false;
        }
        _medusaController = medusaController;
        return true;
    }
    private void TrySubscribe()
    {
        bool canSubscribe = !_isSubscribed && _medusaController != null && isActiveAndEnabled;
        if(!canSubscribe)
        {
            return;
        }
        _medusaController.OnGazeCompleted += HandleGazeCompleted;
        _isSubscribed = true;
    }
    
}
