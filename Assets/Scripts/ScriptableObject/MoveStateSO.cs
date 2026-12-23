using Unity.Burst.Intrinsics;
using UnityEngine;
[CreateAssetMenu(fileName = "NewMoveState", menuName = "Status/MoveState")]
public class MoveStateSO : ScriptableObject
{
    [Header("加速度")]
    [SerializeField] private float _groundAcceleration = 30f;
    [SerializeField] private float _airAcceleration = 10f;
    [SerializeField] private float _deceleration = 40f;
    [SerializeField] private float _gravity = -9.81f;

    [Header("最大速度")]
    [SerializeField] private float _maxWalkSpeed = 5f;
    [SerializeField] private float _maxDashSpeed = 10f;
    [SerializeField] private float _maxFallSpeed = 5f;

    [Header("ジャンプステータス")]
    [SerializeField] private float _jumpHeight = 1f;
    [SerializeField] private float _jumpCutMultiplier = 3f;
    [SerializeField] private float _gravityMultiplier = 2f;
    [SerializeField] private float _coyoteTime = 0.1f;
    [SerializeField] private float _jumpBufferTime = 0.1f;

    [Header("アクションステータス")]
    [SerializeField] private float _slideInitialSpeed = 12f;
    [SerializeField] private float _slideDeceleration = 20f;
    [SerializeField] private float _slideDuration = 0.5f;
    [SerializeField] private Vector2 _slideCollider = new Vector2(1.7f, 0.8f);
    [SerializeField] private Vector2 _slideOffset = new Vector2(0f, -0.45f);

    [SerializeField] private Vector2 _throwDistance = new Vector2(4f, 3f);

    [SerializeField] private Vector2 _grabSize = new Vector2(1f, 2f);
    [SerializeField] private Vector2 _grabOffset = new Vector2(1f, 0f);
    [SerializeField] private float _throwWaitTime = 0.15f;

    public float GroundAcceleration => _groundAcceleration;
    public float AirAcceleration => _airAcceleration;
    public float Deceleration => _deceleration;
    public float MaxWalkSpeed => _maxWalkSpeed;
    public float MaxDashSpeed => _maxDashSpeed;
    public float MaxFallSpeed => _maxFallSpeed;
    public float JumpHeight => _jumpHeight;
    public float JumpCutMultiplier => _jumpCutMultiplier;
    public float Gravity => _gravity * _gravityMultiplier;
    public float CoyoteTime => _coyoteTime;
    public float JumpBufferTime => _jumpBufferTime;
    public float SlideInitialSpeed => _slideInitialSpeed;
    public float SlideDeceleration => _slideDeceleration;
    public float SlideDuration => _slideDuration;
    public Vector2 SlideCollider => _slideCollider;
    public Vector2 SlideOffset => _slideOffset;
    public Vector2 ThrowDistance => _throwDistance;
    public Vector2 GrabSize => _grabSize;
    public Vector2 GrabOffset => _grabOffset;
    public float ThrowWaitTime => _throwWaitTime;
}
