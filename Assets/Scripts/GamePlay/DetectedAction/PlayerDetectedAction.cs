using System;
using UnityEngine;
using UnityEngine.AdaptivePerformance;

public class PlayerDetectedAction : MonoBehaviour
{
    [SerializeField] MedusaDitectionTarget _medusaDetectionTarget;
    [SerializeField] EntityPresenter _entityPresenter;
    public event Action GameOver;
    private bool _isPetrified;
    void Awake()
    {
        if(_medusaDetectionTarget == null ||
        _entityPresenter == null)
        {
            Debug.LogError($"{this}SerializeFieldが未割り当てです。");
            enabled = false;
            return;
        }
    }

    void Reset()
    {
        TryGetComponent<MedusaDitectionTarget>(out _medusaDetectionTarget);
        TryGetComponent<EntityPresenter>(out _entityPresenter);
    }

    void OnEnable()
    {
        _medusaDetectionTarget.OnDetected += DetectAction;
    }

    void OnDisable()
    {
        _medusaDetectionTarget.OnDetected -= DetectAction;
    }

    private void DetectAction()
    {
        if(_isPetrified)
        {
            return;
        }
        Debug.Log("見つかった。ゲームオーバー");
        _entityPresenter.enabled = false;
        _isPetrified = true;
        GameOver?.Invoke();

    }
}
