using System.Runtime.InteropServices;
using UnityEngine;

public class SlideAction : ActionBase
{
    [SerializeField] private MoveStateSO _moveStateSO;
    [SerializeField] private BoxCollider2D _entityCollider;
    private float _slideTimer;
    private float _slideDirection;
    private float _slideSpeed;
    private Vector2 _normalColliderSize;
    private Vector2 _normalColliderOffset;
    void Awake()
    {
        if(_moveStateSO == null)
        {
            enabled = false;
            return;
        }
        _normalColliderSize = _entityCollider.size;
        _normalColliderOffset = _entityCollider.offset;
    }
    void Reset()
    {
        TryGetComponent<BoxCollider2D>(out _entityCollider);
    }
    public override bool CanEnter(in InputData inputData, in MovementResult movementResult)
    {
        //開始可能条件：接地・移動中・ボタン入力
        bool canStart = movementResult.Collision.IsGrounded && inputData.SlidePressed && inputData.MoveAxis != 0;
        return canStart;
    }

    public override void Enter(in InputData inputData, in MovementResult movementResult, ref MovementRequest movementRequest, out ActionState actionState)
    {
        actionState = ActionState.Sliding;
        _slideTimer = _moveStateSO.SlideDuration;
        _slideDirection = Mathf.Sign(inputData.MoveAxis);
        _slideSpeed = _moveStateSO.SlideInitialSpeed * _slideDirection;
        ApplyMovementRequest(ref movementRequest);
        ApplySlideCollider();
    }

    public override bool Tick(float deltaTime, in InputData inputData, in MovementResult movementResult, ref MovementRequest movementRequest)
    {
        _slideTimer -= deltaTime;
        bool exitCondition = _slideTimer <= 0 || !movementResult.Collision.IsGrounded;
        if(exitCondition)
        {
            return false;
        }
        //減速処理
        _slideSpeed = Mathf.MoveTowards(_slideSpeed, 0f, _moveStateSO.SlideDeceleration * deltaTime);
        ApplyMovementRequest(ref movementRequest);
        return true;
    }
    public override void Exit()
    {
        RestoreCollider();
    }

    private void ApplyMovementRequest(ref MovementRequest movementRequest)
    {
        movementRequest.RequestVelocity.x = _slideSpeed;
        movementRequest.HasActionVelocity = true;
    }

    private void ApplySlideCollider()
    {
        _entityCollider.size = _moveStateSO.SlideCollider;
        _entityCollider.offset = _moveStateSO.SlideOffset;
    }

    private void RestoreCollider()
    {
        _entityCollider.size = _normalColliderSize;
        _entityCollider.offset = _normalColliderOffset; 
    }
}
