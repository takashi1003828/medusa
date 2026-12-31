using UnityEngine;
using System;
using Unity.VisualScripting;
using UnityEngine.TextCore;

public class EntityPresenter : MonoBehaviour, IPoolable
{
    [field: SerializeField]
    public LocomotionState CurrentLocomotionState { get; private set; }
    [Header("入力")]
    [SerializeField] private InputReaderBase _inputReader;
    [Header("ステータス/設定")]
    [SerializeField] private MoveStateSO _moveState;
    [SerializeField] private CollisionSettingSO _collisionSetting;

    private EntityMovement _entityMovement;
    private CollisionChecker _collisionChecker;
    private ActionController _actionController;
    private ReactionController _reactionController;
    private MovementResult _movementResult = default;

    public event Action<LocomotionState, LocomotionState> OnLocomotionStateChanged;
    public event Action<ReactionState, ReactionState> OnReactionStateChanged;
    public float FacingDirection {get; private set;} = 1f;

    void Awake()
    {
        Collider2D entityCollider = GetComponent<Collider2D>();
        if (
            _inputReader == null ||
            _moveState == null ||
            _collisionSetting == null ||
            entityCollider == null
        )
        {
            Debug.LogError($"初期化に失敗しました：{this}");
            enabled = false;
            return;
        }
        _entityMovement = new EntityMovement(_moveState);
        _collisionChecker = new CollisionChecker(_collisionSetting, entityCollider, ref _movementResult);
        _reactionController = new ReactionController();
        //特殊アクションがあれば取得
        TryGetComponent<ActionController>(out _actionController);
        //主にエネミー用の判定取得
        _inputReader.SetUpInput(entityCollider);

    }
    void Update()
    {
        if(Time.deltaTime == 0f)
        {
            return;
        }
        Tick(Time.deltaTime);
    }
    public void SetPosition(Vector2 position)
    {
        transform.position = position;
    }
    //リアクション処理
    public bool TryStartReaction(ReactionState reaction)
    {
        ReactionState previous = _reactionController.CurrentReactionState;
        if(!_reactionController.TryEnterReaction(reaction))
        {
            return false;
        }
        //リアクションイベント（スタート）
        OnReactionStateChanged?.Invoke(previous, _reactionController.CurrentReactionState);
        return true;
    }
    public void EndReaction(ReactionState reaction)
    {
        ReactionState previous = _reactionController.CurrentReactionState;
        if(!_reactionController.EndReactoin(reaction))
        {
            return;
        }
        //リアクションイベント（解除）
        OnReactionStateChanged?.Invoke(previous, _reactionController.CurrentReactionState);
        
    }

    private void Tick(float deltaTime)
    {
        if(CheckReaction())
        {
            return;
        }
        //入力取得
        InputData entityInputData = _inputReader.GetInputData(_movementResult.Collision, deltaTime);
        //向き更新
        UpdateFacingDirection(entityInputData.MoveAxis);
        //アクションによる動作リクエストの初期化
        MovementRequest movementRequest = default;
        if (_actionController != null)
        {
            UpdateActionController(deltaTime, entityInputData, _movementResult, ref movementRequest);
        }
        //速度の計算
        _entityMovement.Tick(deltaTime, entityInputData, _movementResult.Collision, ref _movementResult.Velocity, in movementRequest);

        //当たり判定
        _collisionChecker.ResolveMovement(ref _movementResult, deltaTime);

        //実際の移動処理
        transform.position += (Vector3)_movementResult.Displacement;
        //ステート移行
        UpdateLocomotionState();
    }

    private void UpdateLocomotionState()
    {
        LocomotionState nextState = LocomotionStateResolver.Resolve(in _movementResult, _moveState.MaxWalkSpeed);
        //ステートが変動しなければリターン
        if (CurrentLocomotionState == nextState)
        {
            return;
        }
        LocomotionState previousState = CurrentLocomotionState;
        CurrentLocomotionState = nextState;
        OnLocomotionStateChanged?.Invoke(previousState, nextState);
    }

    private void UpdateActionController(float deltaTime, InputData inputData, MovementResult movementResult, ref MovementRequest movementRequest)
    {
        if (_actionController == null)
        {
            return;
        }
        if (!_actionController.isActiveAndEnabled)
        {
            return;
        }
        _actionController.Tick(deltaTime, inputData, movementResult, ref movementRequest);
    }
    private bool CheckReaction()
    {
        if(!_reactionController.IsMovementLock)
        {
            return false;
        }
        _movementResult.Velocity = Vector2.zero;
        return true;
    }

    private void UpdateFacingDirection(float moveAxis)
    {
        if(moveAxis == 0)
        {
            return;
        }
        if(_actionController != null &&
        _actionController.CurrentActionState == ActionState.Sliding)
        {
            return;
        }
        FacingDirection = 1 * Mathf.Sign(moveAxis); 
    }

    void OnDrawGizmosSelected()
    {
        _collisionChecker?.DrawGizmos();
    }

    void IPoolable.OnSpawn()
    {
        FacingDirection = 1;
        _movementResult = default;
        _reactionController.ResetReaction();
        _entityMovement.ResetEntityMovement();
        CurrentLocomotionState = LocomotionState.Idle;
    }
    void IPoolable.OnDespawn()
    {
    }
}
