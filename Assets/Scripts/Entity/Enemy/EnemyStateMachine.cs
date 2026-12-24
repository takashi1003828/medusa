using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Mathematics;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
public class EnemyStateMachine
{
    public EnemyState CurrentEnemyState { get; private set; } = EnemyState.Patrol;
    private EnemyRule _enemyRule;
    private EnemyAISettingSO _enemyAIState;

    private float _stateTimer;
    public EnemyStateMachine(EnemyAISettingSO enemyAISetting, Collider2D collider)
    {
        _enemyRule = new EnemyRule(enemyAISetting, collider);
        _enemyAIState = enemyAISetting;
    }

    public float Tick(in float facingDirection, in float patrolDirection, in CollisionData collisionData, float deltaTime)
    {
        //今回の敵AIの判定材料を取得
        EnemySensingData enemySensingData = _enemyRule.Tick(patrolDirection, collisionData, CurrentEnemyState);
        CheckChangeState(enemySensingData, deltaTime, patrolDirection, facingDirection);
        return enemySensingData.DirectionToPlayer;
    }

    public void CheckChangeState(EnemySensingData enemySensingData, float deltaTime, in float patrolDirecition, in float facingDirection)
    {
        bool isTurn = enemySensingData.HascliffAhead || enemySensingData.HasWallAhead;
        bool isDetect = !enemySensingData.HascliffAhead && !enemySensingData.HasWallAhead && enemySensingData.IsPlayerDetected && enemySensingData.DirectionToPlayer == patrolDirecition;

        //敵AIの状態変化
        switch (CurrentEnemyState)
        {
            case EnemyState.Patrol:
                if (isTurn)
                {
                    ChangeState(EnemyState.TurnWait);
                }
                if (isDetect)
                {
                    ChangeState(EnemyState.Chase);
                }
                break;

            case EnemyState.TurnWait:
                _stateTimer -= deltaTime;
                if (_stateTimer < 0f)
                {
                    ChangeState(EnemyState.Patrol);
                }
                break;

            case EnemyState.Chase:
                if (!enemySensingData.IsPlayerDetected)
                {
                    ChangeState(EnemyState.Patrol);
                }
                else if (CheckPlayerBehind(facingDirection, enemySensingData.DirectionToPlayer))
                {
                    ChangeState(EnemyState.ChaseTurnWait);
                }
                else if (enemySensingData.IsPlayerTouching)
                {
                    ChangeState(EnemyState.Grab);
                }
                else if (isTurn)
                {
                    ChangeState(EnemyState.TurnWait);
                }
                break;

            case EnemyState.ChaseTurnWait:
                _stateTimer -= deltaTime;
                if(!enemySensingData.IsPlayerDetected)
                {
                    ChangeState(EnemyState.Patrol);
                }
                else if (_stateTimer < 0f)
                {
                    ChangeState(EnemyState.Chase);
                }
                break;

            case EnemyState.Grab:
                _stateTimer -= deltaTime;
                
                if (_stateTimer < 0f)
                {
                    ChangeState(EnemyState.Recovery);
                }
                break;

            case EnemyState.Recovery:
                _stateTimer -= deltaTime;
                if (_stateTimer < 0f)
                {
                    ChangeState(EnemyState.Patrol);
                }
                break;
        }
    }
    public void ResetStateMachine()
    {
        ChangeState(EnemyState.Patrol);
        _stateTimer = default;
    }
    private void ChangeState(EnemyState nextState)
    {
        if (CurrentEnemyState == nextState)
        {
            return;
        }
        OnExitState(CurrentEnemyState);
        CurrentEnemyState = nextState;
        OnEnterState(CurrentEnemyState);
    }
    private void OnEnterState(EnemyState state)
    {
        ResetTimer(state);
    }
    private void OnExitState(EnemyState state)
    {
        //ステート解除時の処理
    }

    private void ResetTimer(EnemyState state)
    {
        //新しいステートに入った瞬間の処理
        if (state == EnemyState.TurnWait)
        {
            _stateTimer = _enemyAIState.TurnWaitTime;
        }
        if (state == EnemyState.Grab)
        {
            _stateTimer = _enemyAIState.GrabTime;
        }
        if (state == EnemyState.Recovery)
        {
            _stateTimer = _enemyAIState.RecoveryTime;
        }
        if (state == EnemyState.ChaseTurnWait)
        {
            _stateTimer = _enemyAIState.ChaseTurnTime;
        }
    }
    private bool CheckPlayerBehind(in float facingDirection, in float directionToPlayer)
    {
        return facingDirection != directionToPlayer;
    }

}
