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
    void OnEnable()
    {
        _enemyPresenter.OnReactionStateChanged += ReleaseGrabOnPetrification;
    }
    void OnDisable()
    {
        _enemyPresenter.OnReactionStateChanged -= ReleaseGrabOnPetrification;
        _stateMachine.InterruptGrab();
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
        float directionToPlayer = _stateMachine.Tick(_patrolDirection, collisionData, deltaTime);

        //反転処理
        bool isTurn = previousState != EnemyState.TurnWait && _stateMachine.CurrentEnemyState == EnemyState.TurnWait;
        if (isTurn)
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
            case EnemyState.TurnWait:

            case EnemyState.Grab:
            case EnemyState.Recovery:
                inputData.MoveAxis = 0f;
                break;
        }

        return inputData;
    }

    private void ReleaseGrabOnPetrification(ReactionState previous, ReactionState current)
    {
        if (current == ReactionState.Petrification)
        {
            _stateMachine.InterruptGrab();
        }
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
