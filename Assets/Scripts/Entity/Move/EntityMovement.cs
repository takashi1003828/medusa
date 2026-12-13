using UnityEngine;

public class EntityMovement
{
    private readonly MoveStateSO _moveState;
    private bool _isJumpCut;

    public EntityMovement(MoveStateSO moveState)
    {
        _moveState = moveState;
    }
    public void Tick(float deltaTime, InputData inputData, CollisionData collisionData, ref Vector2 velocity)
    {
        UpdateHorizontalVelocity(inputData, collisionData, deltaTime, ref velocity);
        HandleJump(inputData, collisionData, ref velocity);
        ApplyGravity(inputData, deltaTime, ref velocity);
    }

    private void UpdateHorizontalVelocity(InputData inputData, CollisionData collisionData, float deltaTime, ref Vector2 velocity)
    {
        if (inputData.MoveAxis == 0f)
        {
            //空中では摩擦による減速は考えない
            float deceleration = collisionData.IsGrounded ? _moveState.Deceleration : 0f;
            //減速処理
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, deceleration * deltaTime);
            return;
        }
        //加速度を状況に応じて設定
        float acceleration = collisionData.IsGrounded ? _moveState.GroundAcceleration : _moveState.AirAcceleration;
        //目標スピードを決定
        float maxSpeed = inputData.DashHeld ? _moveState.MaxDashSpeed : _moveState.MaxWalkSpeed;
        float targetSpeed = inputData.MoveAxis * maxSpeed;
        velocity.x = Mathf.MoveTowards(velocity.x, targetSpeed, acceleration * deltaTime);
    }

    private void HandleJump(InputData inputData, CollisionData collisionData, ref Vector2 velocity)
    {
        if (!inputData.JumpPressed || !collisionData.IsGrounded)
        {
            return;
        }
        _isJumpCut = false;
        //初速度を計算
        float jumpVelocity = Mathf.Sqrt(-2 * _moveState.Gravity * _moveState.JumpHeight);
        velocity.y = jumpVelocity;
    }

    private void ApplyGravity(InputData inputData, float deltaTime, ref Vector2 velocity)
    {
        float gravity = _moveState.Gravity;
        if (velocity.y > 0f)
        {
            if (!inputData.JumpHeld)
            {
                _isJumpCut = true;
            }
            if (_isJumpCut)
            {
                gravity *= _moveState.JumpCutMultiplier;
            }
        }
        velocity.y += gravity * deltaTime;
        velocity.y = Mathf.Max(velocity.y, -_moveState.MaxFallSpeed);
    }
}
