using UnityEngine;
using System;

public class EntityPresenter : MonoBehaviour
{
    [field: SerializeField]
    public LocomotionState CurrentLocomotionState {get; private set; }
    [Header("入力")]
    [SerializeField] private InputReaderBase _inputReader;
    [Header("ステータス/設定")]
    [SerializeField] private MoveStateSO _moveState;
    [SerializeField] private CollisionSettingSO _collisionSetting;

    private EntityMovement _entityMovement;
    private CollisionChecker _collisionChecker;
    private ActionController _actionController;
    private MovementResult _movementResult = default;

    public event Action<LocomotionState, LocomotionState> OnLocomotionStateChanged;
    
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
        _collisionChecker = new CollisionChecker(_collisionSetting, entityCollider,ref _movementResult);
        //特殊アクションがあれば取得
        TryGetComponent<ActionController>(out _actionController);
    }
    void Update()
    {
        Tick(Time.deltaTime);
    }

    private void Tick(float deltaTime)
    {
        //入力取得
        InputData entityInputData = _inputReader.GetInputData();

        //独自アクションによる動作リクエストの作成
        MovementRequest movementRequest = default;
        UpdateActionController(deltaTime, entityInputData, _movementResult, ref movementRequest);

        //速度の計算
        _entityMovement.Tick(deltaTime, entityInputData, _movementResult.Collision,  ref _movementResult.Velocity, in movementRequest);

        //当たり判定
        _collisionChecker.ResolveMovement( ref _movementResult,deltaTime);

        //実際の移動処理
        transform.position += (Vector3)_movementResult.Displacement;
        //ステート移行
        UpdateLocomotionState();
    }

    private void UpdateLocomotionState()
    {
        LocomotionState nextState= LocomotionStateResolver.Resolve(in _movementResult, _moveState.MaxWalkSpeed);
        //ステートが変動しなければリターン
        if(CurrentLocomotionState == nextState)
        {
            return;
        }
        LocomotionState previousState = CurrentLocomotionState;
        CurrentLocomotionState = nextState;
        OnLocomotionStateChanged?.Invoke(previousState, nextState);
    }

    private void UpdateActionController(float deltaTime, InputData inputData, MovementResult movementResult,ref MovementRequest movementRequest)
    {
        if(_actionController == null)
        {
            return;
        }
        if(!_actionController.isActiveAndEnabled)
        {
            return;
        }
        _actionController.Tick(deltaTime, inputData, movementResult, ref movementRequest);
    }

    void OnDrawGizmosSelected()
    {
        _collisionChecker?.DrawGizmos();
    }
}
