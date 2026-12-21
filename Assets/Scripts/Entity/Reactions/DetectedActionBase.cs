using UnityEngine;
public abstract class DetectedActionBase : MonoBehaviour
{
    [SerializeField] private EntityPresenter _entityPresenter;
    [SerializeField] private MedusaDetectionTarget _medusaDitectionTarget;
    protected void Reset()
    {
        TryGetComponent<EntityPresenter>(out _entityPresenter);
        TryGetComponent<MedusaDetectionTarget>(out _medusaDitectionTarget);
    }
    protected void Awake()
    {
        if (_entityPresenter == null ||
        _medusaDitectionTarget == null)
        {
            Debug.Log($"{this}SerializeFieldが未割り当てです。");
            enabled = false;
            return;
        }
    }
    protected void OnEnable()
    {
        _medusaDitectionTarget.OnDetected += HandleDetected;
    }
    protected void OnDisable()
    {
        _medusaDitectionTarget.OnDetected -= HandleDetected;
    }
    protected void HandleDetected()
    {
        if (!CanPetrify())
        {
            return;
        }
        if (!_entityPresenter.TryStartReaction(ReactionState.Petrification))
        {
            return;
        }
        //石化成功した時の処理
        OnPetrified();
    }

    //ボスは石化までに条件あり
    protected virtual bool CanPetrify()
    {
        return true;
    }
    protected virtual void OnPetrified()
    {

    }
}
