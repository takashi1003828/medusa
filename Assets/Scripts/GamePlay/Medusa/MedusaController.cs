using System;
using UnityEngine;

public class MedusaController : MonoBehaviour
{
    [SerializeField] MedusaTimer _medusaTimer;
    private const int _maxTimer = 11;
    private const int _minTimer = 7;

    //メデューサが瞳を向けたというアクション
    public event Action OnGaze;
    public event Action OnGazeCompleted;

    void Awake()
    {
        if(_medusaTimer == null)
        {
            Debug.LogError($"{this}SerializeFieldが未割り当て");
            enabled = false;
            return;
        }
    }
    void Start()
    {
        TimerStart();
    }
    void Reset()
    {
        TryGetComponent<MedusaTimer>(out _medusaTimer);
    }
    void OnEnable()
    {
        _medusaTimer.OnTimeExpired += HandleTimeExpired;
    }
    void OnDisable()
    {
        _medusaTimer.OnTimeExpired -= HandleTimeExpired;
    }

    private void HandleTimeExpired()
    {
        //全Entityに瞳を向ける
        try
        {
        OnGaze?.Invoke();
        OnGazeCompleted?.Invoke();
        }
        finally
        {
            TimerStart();
        }
    }

    private void TimerStart()
    {
        int durationSeconds = UnityEngine.Random.Range(_minTimer, _maxTimer);
        _medusaTimer.StartTimer(durationSeconds);
    }
}
