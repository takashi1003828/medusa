using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameStateUI : MonoBehaviour
{
    [SerializeField] TMP_Text _gameStateText;
    [SerializeField] GamePresenter _gamePresenter;
    [SerializeField, TextArea(3, 5)] private string _gameClearText = "GameClear";
    [SerializeField, TextArea(3, 5)] private string _gameOverText = "GameOver";
    void Awake()
    {
        if (_gamePresenter == null ||
        _gameStateText == null)
        {
            Debug.LogError("SerializeFieldが未割り当てです。", this);
            enabled = false;
            return;
        }
    }
    void OnEnable()
    {
        _gamePresenter.OnGameStateChanged += HandleGameStateChange;
        UpdateDisplay(_gamePresenter.CurrentGameState);
    }
    void OnDisable()
    {
        if (_gamePresenter != null)
        {
            _gamePresenter.OnGameStateChanged -= HandleGameStateChange;
        }

    }
    private void HandleGameStateChange(GameState previous, GameState current)
    {
        UpdateDisplay(current);
    }
    private void UpdateDisplay(GameState current)
    {
        switch(current)
        {
            case GameState.Playing:
                _gameStateText.text = string.Empty;
                break;

            case GameState.Cleared:
                _gameStateText.text = _gameClearText;
                break;
            case GameState.Failed:
                _gameStateText.text = _gameOverText;
                break;
        }
    }
}
