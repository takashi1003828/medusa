using System.Runtime.CompilerServices;
using UnityEngine;
public class EnemyStateMachine
{
    public EnemyState CurrentEnemyState { get; private set; } = EnemyState.Patrol;
    private EnemyRule _enemyRule;
    private EnemyAISettingSO _enemyAIState;

    private float _stateTimer;
    private EntityPresenter _grabbedTarget;
    public EnemyStateMachine(EnemyAISettingSO enemyAISetting, Collider2D collider)
    {
        _enemyRule = new EnemyRule(enemyAISetting, collider);
        _enemyAIState = enemyAISetting;
    }

    public float Tick(in float direction, in CollisionData collisionData, float deltaTime)
    {
        //今回の敵AIの判定材料を取得
        EnemySensingData enemySensingData = _enemyRule.Tick(direction, collisionData, CurrentEnemyState);
        CheckChangeState(enemySensingData, deltaTime, direction);
        return enemySensingData.DirectionToPlayer;
    }

    public void CheckChangeState(EnemySensingData enemySensingData, float deltaTime, in float currentDirecition)
    {
        bool isTurn = enemySensingData.HascliffAhead || enemySensingData.HasWallAhead;
        bool isDetect = !enemySensingData.HascliffAhead && !enemySensingData.HasWallAhead && enemySensingData.IsPlayerDetected && enemySensingData.DirectionToPlayer == currentDirecition;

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
                if (enemySensingData.IsPlayerTouching && TryGrab(enemySensingData.PlayerPresenter))
                {
                    ChangeState(EnemyState.Grab);
                }
                else if (isTurn)
                {
                    ChangeState(EnemyState.TurnWait);
                }
                else if (!enemySensingData.IsPlayerDetected)
                {
                    ChangeState(EnemyState.Patrol);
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
        _grabbedTarget = null;
    }
    public void InterruptGrab()
    {
        if (CurrentEnemyState != EnemyState.Grab)
        {
            return;
        }
        ChangeState(EnemyState.Recovery);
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
        //ステート解除時に解放
        if (state == EnemyState.Grab)
        {
            ReleaseGrab();
        }
    }

    private bool TryGrab(EntityPresenter target)
    {
        if (target == null)
        {
            return false;
        }
        if (!target.TryStartReaction(ReactionState.Reatraint))
        {
            return false;
        }
        _grabbedTarget = target;
        return true;
    }

    private void ReleaseGrab()
    {
        if (_grabbedTarget == null)
        {
            return;
        }
        //解放処理
        _grabbedTarget.EndReaction(ReactionState.Reatraint);
        _grabbedTarget = null;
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
    }

}
