using UnityEngine;
[CreateAssetMenu(fileName = "CameraState", menuName = "camera/cameraState")]
public class CameraStateSO : ScriptableObject
{
    [Header("基本追従設定")]
    [SerializeField] private Vector2 _offset = new Vector2(0, 1);
    [SerializeField] private Vector2 _smoothTime = new Vector2(0.15f, 0.25f);
    [SerializeField] private float _cameraZPosition = -10;

    [Header("DeadZone設定")]
    [SerializeField] private Vector2 _deadZoneSize = new Vector2(2f, 3f);

    [Header("LookAhead設定")]
    [SerializeField] private float _lookAheadDistance = 2.5f;
    [SerializeField] private float _lookAheadSmoothTime = 0.3f;

    public Vector2 Offset => _offset;
    public Vector2 SmoothTime => _smoothTime;
    public Vector2 DeadZoneSize => _deadZoneSize;
    public float LookAheadDistance => _lookAheadDistance;
    public float LookAheadSmoothTime => _lookAheadSmoothTime;
    public float CameraZPosition => _cameraZPosition;

}
