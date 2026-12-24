using UnityEngine;

public class EnemyInput : InputReaderBase, IPoolable
{
    [SerializeField] private float _initialpatrolDirection = -1f;
    [SerializeField] private EnemyAISettingSO _enemyAISetting;
    [SerializeField] private EntityPresenter _enemyPresenter;
    private EnemyStateMachine _stateMachine;
    private float _patrolDirection;
    public bool CanBeGrabbed => _stateMachine.CurrentEnemyState != EnemyState.Chase && _stateMachine.CurrentEnemyState != EnemyState.Grab;
    void Awake()
    {
        if (_enemyPresenter == null ||
        _enemyAISetting == null)
        {
            Debug.Log($"{this}SerializeFieldが参照されていません");
            enabled = false;
            return;
        }
        _patrolDirection = _initialpatrolDirection;
    }
    void Reset()
    {
        TryGetComponent<EntityPresenter>(out _enemyPresenter);
    }
    public override void SetUpInput(Collider2D collider)
    {

        _stateMachine = new EnemyStateMachine(_enemyAISetting, collider);
    }
    public override InputData GetInputData(in CollisionData collisionData, in float deltaTime)
    {
        InputData inputData = default;
        EnemyState previousState = _stateMachine.CurrentEnemyState;

        //ステートとプレイヤーへの方向を取得
        float directionToPlayer = _stateMachine.Tick(_enemyPresenter.FacingDirection, _patrolDirection, collisionData, deltaTime);
        //反転処理
        if (CheckStateChangeThisFrameTarget(previousState, EnemyState.TurnWait))
        {
            _patrolDirection *= -1f;
        }

        switch (_stateMachine.CurrentEnemyState)
        {
            case EnemyState.Patrol:
                inputData.MoveAxis = _patrolDirection;
                break;
            case EnemyState.Chase:
                inputData.MoveAxis = directionToPlayer;
                inputData.DashHeld = true;
                break;
            case EnemyState.ChaseTurnWait:
                inputData.MoveAxis = 0f;
                break;
            case EnemyState.TurnWait:
                break;
            case EnemyState.Grab:
                inputData.GrabHeld = true;
                break;
            case EnemyState.Recovery:
                inputData.MoveAxis = 0f;
                break;
        }
        if (CheckStateChangeThisFrameTarget(previousState, EnemyState.Grab))
        {
            inputData.GrabPressed = true;
        }
        return inputData;
    }

    private bool CheckStateChangeThisFrameTarget(EnemyState previous, EnemyState targetState)
    {
        //変化した瞬間を検知
        return previous != targetState && _stateMachine.CurrentEnemyState == targetState;
    }

    void IPoolable.OnSpawn()
    {
        //プール初期化処理
        _stateMachine.ResetStateMachine();
        _patrolDirection = _initialpatrolDirection;
    }
    void IPoolable.OnDespawn()
    {

    }
}
