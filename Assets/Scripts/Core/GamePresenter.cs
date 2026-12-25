using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
public class GamePresenter : MonoBehaviour
{
    private GameState _currentGameState;
    private InputAction _retryAction;
    private string _retryPath = "Game/Retry";
    public event Action<GameState, GameState> OnGameStateChanged;
    public GameState CurrentGameState => _currentGameState;
    [SerializeField] private PlayerDetectedAction _playerDetectedAction;
    [SerializeField] private PlayerClearChecker _playerClearChecker;
    void Awake()
    {
        if (_playerDetectedAction == null ||
        _playerClearChecker == null)
        {
            Debug.LogError($"{this}SerializeFieldが未割り当てです。");
            enabled = false;
            return;
        }
        try
        {
            _retryAction = InputSystem.actions.FindAction(_retryPath, throwIfNotFound: true);
        }
        catch (KeyNotFoundException e)
        {
            Debug.LogError($"指定されたアクションが見つかりません: {e.Message}");
            enabled = false;
            return;
        }
        catch (NullReferenceException)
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
        _playerDetectedAction.PlayerPetrified += ChangeFailed;
        _playerClearChecker.GameClear += ChangeClear;
        UpdateRetryAvailability();
    }
    void OnDisable()
    {
        if (_retryAction != null)
        {
            _retryAction.performed -= HandleRetry;
            _retryAction.Disable();
        }
        if (_playerDetectedAction != null)
        {
            _playerDetectedAction.PlayerPetrified -= ChangeFailed;
        }
        if (_playerClearChecker != null)
        {
            _playerClearChecker.GameClear -= ChangeClear;
        }
    }

    private void HandleRetry(InputAction.CallbackContext context)
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
    private void ChangeClear()
    {
        ChangeGameState(GameState.Cleared);
    }
    private void ChangeFailed()
    {
        ChangeGameState(GameState.Failed);
    }
    private void ChangeGameState(GameState nextState)
    {
        if (LimitStateChange(nextState))
        {
            return;
        }
        GameState previousGameState = _currentGameState;
        _currentGameState = nextState;
        OnGameStateChanged?.Invoke(previousGameState, _currentGameState);
        UpdateRetryAvailability();
    }
    private bool LimitStateChange(GameState nextState)
    {
        //クリア→失敗または失敗→クリアは制限する。
        bool Limit = (_currentGameState == GameState.Cleared && nextState == GameState.Failed) || (_currentGameState == GameState.Failed && nextState == GameState.Cleared);
        return Limit;
    }

    private void UpdateRetryAvailability()
    {
        if (_currentGameState == GameState.Failed ||
        _currentGameState == GameState.Cleared)
        {
            Debug.Log("rキーでリトライ");
            _retryAction.Enable();
            return;
        }
        _retryAction.Disable();
    }
}
