using UnityEngine;

public abstract class GrabActionBase : ActionBase
{
    [SerializeField] protected MoveStateSO _moveState;
    [SerializeField] protected EntityPresenter _entityPresenter;
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private float _holdOffset = 0.5f;
    protected EntityPresenter GrabbedTarget { get; private set; }
    protected bool IsGrabbing => GrabbedTarget != null;
    private Vector2 GrabSize => _moveState.GrabSize;
    private Vector2 GrabOffset => _moveState.GrabOffset;
    protected void Awake()
    {
        if (_entityPresenter == null ||
        _moveState == null ||
        _targetLayer.value == 0)
        {
            Debug.LogError("SerializeFieldが未割り当てです。", this);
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
        _entityPresenter.OnReactionStateChanged += ReleaseGrabOnPetrification;
    }
    void OnDisable()
    {
        _entityPresenter.OnReactionStateChanged -= ReleaseGrabOnPetrification;
        ReleaseGrab();
    }

    protected bool TryGrab()
    {
        if (IsGrabbing)
        {
            return false;
        }
        //以下補足対象をtargetとして扱う
        EntityPresenter target;
        if (!TryGetGrabTarget(out target))
        {
            return false;
        }
        if (target == _entityPresenter)
        {
            return false;
        }
        if (!target.TryStartReaction(ReactionState.Reatraint))
        {
            return false;
        }
        GrabbedTarget = target;
        SnapGrabbedTarget();
        return true;
    }
    protected void ReleaseGrab()
    {
        if (!IsGrabbing)
        {
            return;
        }
        GrabbedTarget.EndReaction(ReactionState.Reatraint);
        GrabbedTarget = null;
    }
    protected bool TryGetGrabTarget(out EntityPresenter target)
    {
        //敵を取得、敵からプレゼンターを取得
        Collider2D hit = Physics2D.OverlapBox(GrabCenter, GrabSize, 0f, _targetLayer);
        if (hit == null)
        {
            target = null;
            return false;
        }
        return hit.TryGetComponent<EntityPresenter>(out target);
    }
    private void ReleaseGrabOnPetrification(ReactionState previous, ReactionState current)
    {
        if (current == ReactionState.Petrification || current == ReactionState.Reatraint)
        {
            ReleaseGrab();
        }
    }

    void OnDrawGizmosSelected()
    {
        if (_moveState == null ||
        _entityPresenter == null)
        {
            return;
        }
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(GrabCenter, GrabSize);
    }
    

    private void SnapGrabbedTarget()
    {
        if (!IsGrabbing)
        {
            return;
        }
        float holdX = transform.position.x + _holdOffset * _entityPresenter.FacingDirection;
        float holdY = GrabbedTarget.transform.position.y;
        GrabbedTarget.SetPosition(new Vector2(holdX, holdY));
    }
    private Vector2 GrabCenter
    {
        get
        {
            Vector2 facingOffset = GrabOffset;
            facingOffset.x *= _entityPresenter.FacingDirection;
            return (Vector2)transform.position + facingOffset;
        }
    }
    protected void SetMovementRequest(ref MovementRequest movementRequest ,in MovementResult movementResult)
    {
        //動けないかつ重力は通常
        movementRequest.HasActionVelocity = true;
        movementRequest.IgnoreJumpCut = true;
        movementRequest.DisableJump = true;
        movementRequest.RequestVelocity = new Vector2(0f, movementResult.Velocity.y);
    }

}
