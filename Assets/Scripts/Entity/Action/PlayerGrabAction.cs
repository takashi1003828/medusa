
using UnityEngine;

public class PlayerGrabAction : GrabActionBase
{
    private float _throwWaitTimer;
    public override bool CanEnter(in InputData inputData, in MovementResult movementResult)
    {
        bool canEnter = movementResult.Collision.IsGrounded && inputData.GrabPressed;
        return canEnter;
    }
    public override void Enter(in InputData inputData, in MovementResult movementResult, ref MovementRequest movementRequest)
    {
        SetMovementRequest(ref movementRequest, in movementResult);
        TryGrab();
        _throwWaitTimer = _moveState.ThrowWaitTime;
    }
    public override bool Tick(float deltaTime, in InputData inputData, in MovementResult movementResult, ref MovementRequest movementRequest)
    {
        _throwWaitTimer -= deltaTime;
        if (!inputData.GrabHeld || !IsGrabbing)
        {
            return false;
        }
        SetMovementRequest(ref movementRequest, in movementResult);
        //横入力で投げ(入力の猶予を用意)
        if(inputData.MoveAxis != 0 && _throwWaitTimer < 0f)
        {
            if(!TryThrowGrabbedTarget(inputData.MoveAxis))
            {
                //投げ失敗処理
            }
            return false;
        }
        return true;
    }
    public override void Exit()
    {
        ReleaseGrab();
    }
    protected override bool CanGrabTarget(EntityPresenter target)
    {
        //プレイヤーのみの判定。見つかっていると捕まえられない
        if (!target.TryGetComponent<EnemyInput>(out var enemyInput))
        {
            return false;
        }
        return enemyInput.CanBeGrabbed;
    }
    private void SetMovementRequest(ref MovementRequest movementRequest ,in MovementResult movementResult)
    {
        //動けないかつ重力は通常
        movementRequest.HasActionVelocity = true;
        movementRequest.IgnoreJumpCut = true;
        movementRequest.DisableJump = true;
        movementRequest.RequestVelocity = new Vector2(0f, movementResult.Velocity.y);
    }
    private bool TryThrowGrabbedTarget(float direction)
    {
        if(direction == 0)
        {
            return false;
        }
        ThrownAction thrownAction;
        if(!GrabbedTarget.TryGetComponent<ThrownAction>(out thrownAction))
        {
            return false;
        }
        return thrownAction.TryThrownAction(direction);
    }
}
