using UnityEngine;
using UnityEngine.Rendering;

public class CameraController : MonoBehaviour
{
    [SerializeField] private EntityPresenter _targetEntity;
    [SerializeField] private CameraStateSO _cameraState;
    private Vector2 _smoothVelocity;
    private float _previousTargetX;
    private float _lookAheadOffset;
    private float _lookAheadVelocity;
    private float _minMoveDistance = 0.001f;
    private Vector3 TargetPosition => _targetEntity.transform.position;

    void Awake()
    {
        if(_targetEntity == null ||
            _cameraState == null
            )
        {
            Debug.LogError($"{this}SerializeFieldが参照されていません");
            enabled = false;
            return;
        }
    }
    void Start()
    {
        transform.position = CalculateCameraPosition();
        _previousTargetX = TargetPosition.x;
    }

    void LateUpdate()
    {
        Vector3 cameraPosition =  CalculateCameraPosition();
        //快適に遊ぶための処理
        //進行方向に余白を与える
        ApplyLookAhead(ref cameraPosition);
        //カメラ移動する最低距離を計算
        ApplyDeadZone(ref cameraPosition);
        //滑らかにカメラが追従する
        SmoothPosition(ref cameraPosition);

        transform.position = cameraPosition;
    }

    private Vector3 CalculateCameraPosition()
    {
        Vector3 resultPosition = TargetPosition;
        resultPosition += (Vector3)_cameraState.Offset;
        resultPosition.z = _cameraState.CameraZPosition;
        return resultPosition;
    }
    private void ApplyDeadZone(ref Vector3 cameraPosition)
    {
        //プレイヤーのいるカメラ座標から現在の座標を引くことで移動する差分を取得
        Vector3 difference = cameraPosition - transform.position;
        Vector2 halfSize = _cameraState.DeadZoneSize * 0.5f;
        //差分をdeadzone/2でClampしてカメラを動かすべきかを計算する
        cameraPosition.x -= ClampToDeadZone(difference.x, halfSize.x);
        cameraPosition.y -= ClampToDeadZone(difference.y, halfSize.y);
 
    }
    private void ApplyLookAhead(ref Vector3 cameraPosition)
    {
        //+なら右,-なら左に余白,0近くは余白無し
        float movementX = TargetPosition.x - _previousTargetX;
        float direction = Mathf.Abs(movementX) > _minMoveDistance ? Mathf.Sign(TargetPosition.x - _previousTargetX) : 0f;
        //先読み量を計算する（固定値）
        float targetOffset = _cameraState.LookAheadDistance * direction;
        //カメラ目標座標に加算（今どこまで加算できているかを保存しておく）
        _lookAheadOffset = Mathf.SmoothDamp(_lookAheadOffset,targetOffset,ref _lookAheadVelocity, _cameraState.LookAheadSmoothTime);

        cameraPosition.x += _lookAheadOffset;
        _previousTargetX = TargetPosition.x;
    }

    private float ClampToDeadZone(float difference, float halfDeadZone)
    {
        return  Mathf.Clamp(difference, -halfDeadZone, halfDeadZone);
    }
    private void SmoothPosition(ref Vector3 cameraPosition)
    {
        //目標の座標からカメラ速度と現在座標を更新する
        cameraPosition.x = Mathf.SmoothDamp(transform.position.x,cameraPosition.x,ref _smoothVelocity.x, _cameraState.SmoothTime.x);
        cameraPosition.y = Mathf.SmoothDamp(transform.position.y,cameraPosition.y,ref _smoothVelocity.y, _cameraState.SmoothTime.y);
    }
}
