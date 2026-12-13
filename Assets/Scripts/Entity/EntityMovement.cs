using UnityEngine;

public class EntityMovement
{
    private readonly MoveStateSO _moveState;
    private readonly Transform _entityTransform;

    private Vector2 _moveVelocity;
    private bool _isJumpCut;

    public EntityMovement(MoveStateSO moveState, Transform entityTransform)
    {
        _moveState = moveState;
        _entityTransform = entityTransform;
    }
    public void Tick(float deltaTime, InputData inputData, CollisionData collisionData)
    {
        UpdateHorizontalVelocity(inputData, collisionData, deltaTime);
        HandleJump(inputData, collisionData);
        ApplyGravity(inputData, collisionData, deltaTime);
        Move(CalculateMovement(deltaTime));
    }

    private void UpdateHorizontalVelocity(InputData inputData, CollisionData collisionData, float deltaTime)
    {
        if (inputData.MoveAxis == 0f)
        {
            float deceleration = collisionData.IsGrounded ? _moveState.Deceleration : 0f;
            //減速処理
            _moveVelocity.x = Mathf.MoveTowards(_moveVelocity.x, 0f, deceleration * deltaTime);
            return;
        }
        //加速度を状況に応じて設定
        float acceleration = collisionData.IsGrounded ? _moveState.GroundAcceleration : _moveState.AirAcceleration;
        //目標スピードを決定
        float maxSpeed = inputData.DashHeld ? _moveState.MaxDashSpeed : _moveState.MaxWalkSpeed;
        float targetSpeed = inputData.MoveAxis * maxSpeed;

        _moveVelocity.x = Mathf.MoveTowards(_moveVelocity.x, targetSpeed, acceleration * deltaTime);
    }

    private void HandleJump(InputData inputData, CollisionData collisionData)
    {
        if (!inputData.JumpPressed || !collisionData.IsGrounded)
        {
            return;
        }
        _isJumpCut = false;
        //初速度を計算
        float jumpVelocity = Mathf.Sqrt(-2 * _moveState.Gravity * _moveState.JumpHeight);
        _moveVelocity.y = jumpVelocity;
    }

    private void ApplyGravity(InputData inputData, CollisionData collisionData, float deltaTime)
    {
        if (collisionData.IsGrounded && _moveVelocity.y <= 0f)
        {
            _moveVelocity.y = 0f;
            return;
        }
        float gravity = _moveState.Gravity;
        if (_moveVelocity.y > 0f)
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
        _moveVelocity.y += gravity * deltaTime;
        _moveVelocity.y = Mathf.Max(_moveVelocity.y, -_moveState.MaxFallSpeed);
    }

    private Vector2 CalculateMovement(float deltaTime)
    {
        return _moveVelocity * deltaTime;
    }

    private void Move(Vector2 movement)
    {
        _entityTransform.position += (Vector3)movement;
    }




}
