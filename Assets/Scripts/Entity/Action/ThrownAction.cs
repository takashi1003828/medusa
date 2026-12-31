using System;
using UnityEngine;

public class ThrownAction : ActionBase
{
    [SerializeField] EnemyInput _enemyInput;
    [SerializeField] MoveStateSO _moveState;
    //投げ判定を受けているかのbool
    private bool _isStartThrown;
    private float _throwDirection;

    private float InitialThrowVelocityY => Mathf.Sqrt(-2 * _moveState.Gravity * _moveState.ThrowDistance.y);
    private float ThrowVelocityX => _moveState.ThrowDistance.x / (2 * InitialThrowVelocityY / -_moveState.Gravity);
    void Awake()
    {
        if (_enemyInput == null ||
        _moveState == null)
        {
            Debug.Log("SerializeFieldが未割り当てです。", this);
            enabled = false;
            return;
        }
    }
    void Reset()
    {
        TryGetComponent<EnemyInput>(out _enemyInput);
    }
    public override bool CanEnter(in InputData inputData, in MovementResult movementResult)
    {
        //投げられたことを通知
        return _isStartThrown;
    }
    public override void Enter(in InputData inputData, in MovementResult movementResult, ref MovementRequest movementRequest, out ActionState actionState)
    {
        actionState = ActionState.Thrown;
        //ここで初速を与える。
        _isStartThrown = false;
        ApplyThrowState(ref movementRequest);
        movementRequest.RequestVelocity = new Vector2(ThrowVelocityX * _throwDirection, InitialThrowVelocityY);
    }
    public override void Exit()
    {
    }
    public override bool Tick(float deltaTime, in InputData inputData, in MovementResult movementResult, ref MovementRequest movementRequest)
    {
        CollisionData collisionData = movementResult.Collision;
        //終わり条件（壁に触れる）
        bool isEndThrown = collisionData.IsGrounded || collisionData.IsTouchingCeiling || collisionData.IsTouchingLeftWall || collisionData.IsTouchingRightWall;

        if (isEndThrown)
        {
            //投げ処理終わり
            return false;
        }
        ApplyThrowState(ref movementRequest);
        //重力を反映された速度を再代入
        movementRequest.RequestVelocity = movementResult.Velocity;
        return true;

    }

    public bool TryThrownAction(float direction)
    {
        if (!_enemyInput.CanBeGrabbed)
        {
            return false;
        }
        _isStartThrown = true;
        _throwDirection = direction;
        return true;
    }
    private void ApplyThrowState(ref MovementRequest movementRequest)
    {
        movementRequest.HasActionVelocity = true;
        movementRequest.IgnoreJumpCut = true;
    }
}
