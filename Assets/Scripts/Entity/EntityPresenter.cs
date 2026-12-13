using UnityEngine;

public class EntityPresenter : MonoBehaviour
{
    [Header("入力")]
    [SerializeField] private InputReaderBase _inputReader;
    [Header("ステータス/設定")]
    [SerializeField] private MoveStateSO _moveState;
    [SerializeField] private CollisionSettingSO _collisionSetting;

    private EntityMovement _entityMovement;
    private CollisionChecker _collisionChecker;
    void Awake()
    {
        Collider2D entityCollider = GetComponent<Collider2D>();
        if(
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
        _entityMovement = new EntityMovement(_moveState, transform);    
        _collisionChecker = new CollisionChecker(_collisionSetting, entityCollider);
        
    }
    void Update()
    {
        Tick(Time.deltaTime);
    }

    private void Tick(float deltaTime)
    {

        //入力取得
        InputData entityInputData = _inputReader.GetInputData();
        //当たり判定
        CollisionData collisionData = _collisionChecker.Tick();
        //動く処理
        _entityMovement.Tick(deltaTime, entityInputData, collisionData);

    }
}
