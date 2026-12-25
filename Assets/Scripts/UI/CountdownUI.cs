using TMPro;
using UnityEngine;

public class CountdownUI : MonoBehaviour
{
    [SerializeField] MedusaTimer _medusaTimer;
    [SerializeField] private TMP_Text _countdownText;
    [SerializeField] private int _hiddenThreshold = 3;

    void Awake()
    {
        if (_medusaTimer == null ||
        _countdownText == null)
        {
            Debug.LogError("SerializeFieldが未割り当て",this);
            enabled = false;
            return;
        }
    }
    void OnEnable()
    {
        _medusaTimer.OnRemainingTimeChanged += HandleRemainingTimeChanged;
        HandleRemainingTimeChanged(_medusaTimer.RemainingTime);
    }
    void OnDisable()
    {
        if(_medusaTimer != null)
        {
            _medusaTimer.OnRemainingTimeChanged -= HandleRemainingTimeChanged;
        }
        
    }
    private void HandleRemainingTimeChanged(int remainingTime)
    {
        if(remainingTime <= _hiddenThreshold)
        {
            _countdownText.text = string.Empty;
            return;
        }
        _countdownText.text = remainingTime.ToString();
    }
}
