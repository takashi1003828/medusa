using System;
using UnityEngine;

public class MedusaDitectionTarget : MonoBehaviour
{
    [SerializeField] private HideChecker _hideChecker;
    [SerializeField] private MedusaController _medusaController;

    public event Action OnDetected;
    void Awake()
    {
        if (_hideChecker == null ||
        _medusaController == null)
        {
            Debug.LogError($"{this}SerializeFieldが未割り当てです。");
            enabled = false;
            return;
        }
    }
    void Reset()
    {
        TryGetComponent<HideChecker>(out _hideChecker);
    }
    void OnEnable()
    {
        _medusaController.OnGaze += RecieveGaze;
    }
    void OnDisable()
    {
        _medusaController.OnGaze -= RecieveGaze;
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
}
