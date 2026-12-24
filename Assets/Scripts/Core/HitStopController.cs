using System.Collections;
using UnityEngine;

public class HitStopController : MonoBehaviour
{
    [SerializeField] private MedusaController _medusaController;
    [SerializeField] private float _hitStopDuration = 0.15f;
    private Coroutine _hitStopCoroutine;
    private float _previousTimeScale;

    void Awake()
    {
        if(_medusaController == null)
        {
            Debug.LogError("SerializeFieldが未割り当てです。",this);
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
        if(_hitStopCoroutine != null)
        {
            StopCoroutine(_hitStopCoroutine);
            Time.timeScale = _previousTimeScale;
            _hitStopCoroutine = null;   
      }
    }

    private void HandleGaze()
    {
        if(_hitStopCoroutine != null)
        {
            return;
        }
         _hitStopCoroutine = StartCoroutine(HitStopRoutine());
    }

    private IEnumerator HitStopRoutine()
    {
        _previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(_hitStopDuration);
        Time.timeScale = _previousTimeScale;
        _hitStopCoroutine = null;
    }
}
