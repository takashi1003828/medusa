using System;
using UnityEngine;

public class ActionController : MonoBehaviour
{
    private ActionBase[] _actions;
    private ActionBase _currentAction;
    private ActionState _currentActionState;
    public ActionState CurrentActionState => _currentActionState;
    public event Action<ActionState,ActionState> OnChangeActionState;

    void Awake()
    {
        _actions = GetComponents<ActionBase>();
    }
    public void Tick(float deltaTime, in InputData inputData, in MovementResult movementResult, ref MovementRequest movementRequest)
    {
        if(_currentAction == null)
        {
            TryStartAction(inputData, movementResult,ref movementRequest);
            return;
        }
        if(!_currentAction.isActiveAndEnabled)
        {
            EndAction();
            return;
        }
        if(!_currentAction.Tick(deltaTime, inputData, movementResult, ref movementRequest))
        {
            EndAction();
        }
    }

    private void TryStartAction(in InputData inputData, in MovementResult movementResult, ref MovementRequest movementRequest)
    {
        foreach(ActionBase action in _actions)
        {
            if(!action.isActiveAndEnabled)
            {
                continue;
            }
            if(!action.CanEnter(inputData, movementResult))
            {
                continue;
            }
            ActionState nextActionState;
            _currentAction = action;
            _currentAction.Enter(inputData, movementResult, ref movementRequest, out nextActionState);
            ChangeActionState(nextActionState);
            return;
        }
    }
    private void EndAction()
    {
        if(_currentAction == null)
        {
            return;
        }
        _currentAction.Exit();
        _currentAction = null;
        ChangeActionState(ActionState.Normal);
    }
    private void ChangeActionState(ActionState nextAction)
    {
        if(_currentActionState == nextAction)
        {
            return;
        }
        ActionState previousAction = _currentActionState;
        _currentActionState = nextAction;
        OnChangeActionState?.Invoke(previousAction, _currentActionState);
    }
}
