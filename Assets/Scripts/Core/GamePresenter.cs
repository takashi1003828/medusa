using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;
public class GamePresenter : MonoBehaviour
{
    private GameState _currentGameState;
    private InputAction _retryAction;
    private string _retryPath = "Game/Retry";
    [SerializeField] PlayerDetectedAction _playerDetectedAction;
    void Awake()
    {
        if(_playerDetectedAction == null)
        {
            Debug.LogError($"{this}SerializeFieldが未割り当てです。");
            enabled = false;
            return;
        }
        try
        {
            _retryAction = InputSystem.actions.FindAction(_retryPath,throwIfNotFound: true);
        }
        catch(KeyNotFoundException e)
        {
            Debug.LogError($"指定されたアクションが見つかりません: {e.Message}");
            enabled = false;
            return;
        }
        catch(NullReferenceException)
        {
            Debug.LogError("InputActionAsset がアサインされていません。");
            enabled = false;
            return;
        }
        ChangeGameState(GameState.Playing);
    }
    void OnEnable()
    {
        _retryAction.performed += HandleRetry;
        _playerDetectedAction.GameOver += ChangeFailed;
        UpdateRetryAvailability();
    }
    void OnDisable()
    {
        if(_retryAction != null)
        {
            _retryAction.performed -= HandleRetry;
            _retryAction.Disable();
        }
        if(_playerDetectedAction != null)
        {
            _playerDetectedAction.GameOver -= ChangeFailed;
        }
    }

    private void HandleRetry(InputAction.CallbackContext context)
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);    
    }
    private void ChangeFailed()
    {
        ChangeGameState(GameState.Failed);
    }
    private void ChangeGameState(GameState nextState)
    {
        _currentGameState = nextState;
        UpdateRetryAvailability();
    }

    private void UpdateRetryAvailability()
    {
        if(_currentGameState == GameState.Failed)
        {
            _retryAction.Enable();
            return;
        }
        _retryAction.Disable();        
    }
}
