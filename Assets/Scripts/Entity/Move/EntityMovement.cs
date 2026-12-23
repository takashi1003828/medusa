using System.Runtime.CompilerServices;
using UnityEngine;

public class EntityMovement
{
    private readonly MoveStateSO _moveState;
    private bool _isJumpCut;
    private float _coyoteTimer;
    private float _jumpBufferTimer;

    public EntityMovement(MoveStateSO moveState)
    {
        _moveState = moveState;
    }
    public void ResetEntityMovement()
    {
        _isJumpCut = default;
        _coyoteTimer = default;
        _jumpBufferTimer = default;
    }
    public void Tick(float deltaTime, InputData inputData, CollisionData collisionData, ref Vector2 velocity, in MovementRequest movementRequest)
    {
        //動作タイマーの更新
        UpdateTimer(ref _coyoteTimer, _moveState.CoyoteTime, collisionData.IsGrounded, deltaTime);
        UpdateTimer(ref _jumpBufferTimer, _moveState.JumpBufferTime, inputData.JumpPressed, deltaTime);

        //アクションによる横移動 or 通常横移動
        if(movementRequest.HasActionVelocity)
        {
            velocity = movementRequest.RequestVelocity;
        }
        else
        {
            UpdateHorizontalVelocity(inputData, collisionData, deltaTime, ref velocity);
        }

        HandleJump(inputData, collisionData, ref velocity, movementRequest);
        ApplyGravity(inputData, deltaTime, ref velocity, movementRequest);
    }
    private void UpdateTimer(ref float timer, float duration, bool reset, float deltaTime)
    {
        if(reset)
        {
            timer = duration;
            return;
        }
        //ジャンプを一回押すと入力を保存しておく
        timer -= deltaTime;
        timer = Mathf.Max(timer, 0f);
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

    private void HandleJump(InputData inputData, CollisionData collisionData, ref Vector2 velocity, in MovementRequest movementRequest)
    {
        //接地 or コヨーテタイムありでジャンプ可能
        //ジャンプ禁止のリクエストも受ける。
        bool canJump = (collisionData.IsGrounded || _coyoteTimer > 0f) && !movementRequest.DisableJump;
        //ジャンプボタン押下 or ジャンプバッファありでジャンプリクエスト
        bool hasJumpRequest = inputData.JumpPressed || _jumpBufferTimer > 0f;
        if (!canJump || !hasJumpRequest)
        {
            return;
        }
        _isJumpCut = false;
        _coyoteTimer = 0f;
        _jumpBufferTimer = 0f;
        //初速度を計算
        float jumpVelocity = Mathf.Sqrt(-2 * _moveState.Gravity * _moveState.JumpHeight);
        velocity.y = jumpVelocity;
    }

    private void ApplyGravity(InputData inputData, float deltaTime, ref Vector2 velocity, in MovementRequest movementRequest)
    {
        //アクションのリクエストによってジャンプカットを許可しない
        bool canJumpcut = !movementRequest.IgnoreJumpCut;
        float gravity = _moveState.Gravity;
        //通常重力を求めるかジャンプカットをするのか
        if (velocity.y > 0f && canJumpcut)
        {
            //一度ボタンを離すと次のジャンプまでフラグはtureに。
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
