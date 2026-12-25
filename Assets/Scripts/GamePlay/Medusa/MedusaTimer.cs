using System;
using UnityEngine;

public class MedusaTimer : MonoBehaviour
{

    private float _remainingTime;
    private int _previousRemainingTime;
    private bool _isRunning;

    public int RemainingTime => Mathf.CeilToInt(Mathf.Max(0f, _remainingTime));
    public event Action OnTimeExpired;
    public event Action<int> OnRemainingTimeChanged;

    public void StartTimer(int durationSeconds)
    {
        Debug.Log($"タイマー開始：{durationSeconds}秒");
        _remainingTime = durationSeconds;
        TryUpdateIntTimer();
        _isRunning = true;
    }
    void LateUpdate()
    {
        if(!_isRunning)
        {
            return;
        }
        _remainingTime -= Time.deltaTime;
        TryUpdateIntTimer();
        if(_remainingTime <= 0f)
        {
            Debug.Log("タイマー終了");  
            StopTimer();
            OnTimeExpired?.Invoke();
        }
    }
    public void StopTimer()
    {
        _isRunning = false;
    }
    private void TryUpdateIntTimer()
    {
        if(_previousRemainingTime == RemainingTime)
        {
            return;
        }
        //intタイマー更新
        _previousRemainingTime = RemainingTime;
        OnRemainingTimeChanged?.Invoke(RemainingTime);
    }
}
