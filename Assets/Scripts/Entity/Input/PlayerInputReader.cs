using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : InputReaderBase
{
    private InputAction _jump;
    private InputAction _move;
    private InputAction _sprint;
    private InputAction _crouch;
    private InputAction _grab;

    private const string _jumpActionPath = "Player/Jump";
    private const string _moveActionPath = "Player/Move";
    private const string _sprintActionPath = "Player/Sprint";
    private const string _crouchActionPath = "Player/Crouch";
    private const string _grabActionPath = "Player/Grab";

    private void Awake()
    {
        try
        {
            //アクションの初期化処理
            _jump = InputSystem.actions.FindAction(_jumpActionPath, throwIfNotFound: true);
            _move = InputSystem.actions.FindAction(_moveActionPath, throwIfNotFound: true);
            _sprint = InputSystem.actions.FindAction(_sprintActionPath, throwIfNotFound: true);
            _crouch = InputSystem.actions.FindAction(_crouchActionPath, throwIfNotFound: true);
            _grab = InputSystem.actions.FindAction(_grabActionPath, throwIfNotFound: true);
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
    }
    public override void SetUpInput(Collider2D collider)
    {
        //Enemyのみ
    }
    override public InputData GetInputData(in CollisionData collisionData, in float deltaTime)
    {
        InputData inputData = default;
        //左右移動
        inputData.MoveAxis = _move.ReadValue<Vector2>().x;
        //ダッシュ
        inputData.DashHeld = _sprint.IsPressed();
        //ジャンプ
        inputData.JumpPressed = _jump.WasPressedThisFrame();
        inputData.JumpHeld = _jump.IsPressed();
        //スライディング
        inputData.SlidePressed = _crouch.WasPressedThisFrame();
        inputData.SlideHeld = _crouch.IsPressed();
        //掴み
        inputData.GrabPressed = _grab.WasPressedThisFrame();
        inputData.GrabHeld = _grab.IsPressed();

        return inputData;

    }

}
