using UnityEngine;

public class ActionController : MonoBehaviour
{
    private ActionBase[] _actions;
    private ActionBase _currentAction;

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
            _currentAction = action;
            _currentAction.Enter(inputData, movementResult, ref movementRequest);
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
    }
}
