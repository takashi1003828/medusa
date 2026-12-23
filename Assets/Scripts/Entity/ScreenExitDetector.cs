using System;
using UnityEngine;

public class ScreenExitDetector : MonoBehaviour
{
    private Camera _camera;
    [SerializeField, Min(0f)] private float _screenMargin = 0.2f;
    private float ScreenExitMaxPoint => 1 + _screenMargin;
    private float ScreenExitMinPoint => 0 - _screenMargin;

    public event Action OnScreenExited;

    public void Initialize(Camera camera)
    {
        if(camera == null)
        {
            Debug.LogError("cameraがnullで渡されました",this);
            enabled = false;
            return;
        }
        _camera = camera;

    }
    public bool IsOutsideScreen(Vector3 viewportPosition)
    {
        bool isOutsideExit = viewportPosition.x > ScreenExitMaxPoint ||
        viewportPosition.x < ScreenExitMinPoint ||
        viewportPosition.y > ScreenExitMaxPoint ||
        viewportPosition.y < ScreenExitMinPoint ||
        viewportPosition.z < 0f;
        return isOutsideExit;
    }

    void LateUpdate()
    {
        if(_camera == null)
        {
            return;
        }
        Vector3 viewportPosition = _camera.WorldToViewportPoint(transform.position);

        if(IsOutsideScreen(viewportPosition))
        {
            OnScreenExited?.Invoke();
        }
    }

}
