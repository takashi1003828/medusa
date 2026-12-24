using System.Collections;
using UnityEngine;
public class CameraShake : MonoBehaviour
{
    [SerializeField] private MedusaController _medusaController;
    [SerializeField] private float _shakeDuration = 0.2f;
    [SerializeField] private float _shakeStrength = 0.1f;
    private Coroutine _shakeCoroutine;
    void Awake()
    {
        if(_medusaController == null)
        {
            Debug.LogError("SerializeFieldが未割り当て",this);
            enabled = false;
            return;
        }
    }
    void OnEnable()
    {
        _medusaController.OnGaze += HandleGaze;
    }
    void OnDisable()
    {
        if(_medusaController != null)
        {
            _medusaController.OnGaze -= HandleGaze;
        }
        if(_shakeCoroutine != null)
        {
            StopCoroutine(_shakeCoroutine);
            transform.localPosition = Vector3.zero;
            _shakeCoroutine = null;
        }
    }
    private void HandleGaze()
    {
        if(_shakeCoroutine != null)
        {
            return;
        }
        _shakeCoroutine = StartCoroutine(ShakeCoroutine());
    }

    private IEnumerator ShakeCoroutine()
    {
        float elapsedTime = 0f;

        while(elapsedTime < _shakeDuration)
        {
            float progress = elapsedTime / _shakeDuration;
            Vector2 shakeOffset = Random.insideUnitCircle * _shakeStrength * (1f - progress);  
            transform.localPosition = shakeOffset;
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }
        transform.localPosition = Vector3.zero;
        _shakeCoroutine = null;
    }
}
