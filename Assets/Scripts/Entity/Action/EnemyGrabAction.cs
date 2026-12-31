using System;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class EnemyGrabAction : GrabActionBase
{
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
    }
    public override bool Tick(float deltaTime, in InputData inputData, in MovementResult movementResult, ref MovementRequest movementRequest)
    {
        if (!inputData.GrabHeld || !IsGrabbing)
        {
            return false;
        }
        SetMovementRequest(ref movementRequest, in movementResult);
        return true;
    }
    public override void Exit()
    {
        ReleaseGrab();
    }
}
