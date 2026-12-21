using System;
using UnityEngine;

public class MedusaDetectionTarget : MonoBehaviour
{
    [SerializeField] private HideChecker _hideChecker;
    [SerializeField] private MedusaController _medusaController;
    private bool _isSubscribed;

    public event Action OnDetected;
    void Awake()
    {
        if (_hideChecker == null)
        {
            Debug.LogError($"{this}SerializeFieldが未割り当てです。");
            enabled = false;
            return;
        }
    }
    public void Initialize(MedusaController medusaController)
    {
        bool isError = medusaController == null && _medusaController != medusaController;
        if(isError)
        {
            Debug.LogError("不正なmedusaControllerが渡されました。");
            enabled = false;
            return;
        }
        if(medusaController == _medusaController)
        {
            return;
        }
        _medusaController = medusaController;
        TrySubscribe();
    }
    void Reset()
    {
        TryGetComponent<HideChecker>(out _hideChecker);
    }
    void OnEnable()
    {
        TrySubscribe();
    }
    void OnDisable()
    {
        if(!_isSubscribed)
        {
            return;
        }
        _medusaController.OnGaze -= RecieveGaze;
        _isSubscribed = false;
    }

    private void RecieveGaze()
    {
        if (_hideChecker.IsHidden())
        {
            Debug.Log("隠れられている");
            return;
        }
        OnDetected?.Invoke();
    }

    private void TrySubscribe()
    {
        bool canSubscribe = !_isSubscribed && _medusaController != null && isActiveAndEnabled;
        if(!canSubscribe)
        {
            return;
        }
        _medusaController.OnGaze += RecieveGaze;
        _isSubscribed = true;
    }
}
