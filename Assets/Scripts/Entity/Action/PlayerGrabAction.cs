
using System;
using UnityEngine;

public class PlayerGrabAction : GrabActionBase
{
    private float _throwWaitTimer;
    public override bool CanEnter(in InputData inputData, in MovementResult movementResult)
    {
        bool canEnter = movementResult.Collision.IsGrounded && inputData.GrabPressed;
        return canEnter;
    }
    public override void Enter(in InputData inputData, in MovementResult movementResult, ref MovementRequest movementRequest, out ActionState actionState)
    {
        actionState = ActionState.Grab;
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
