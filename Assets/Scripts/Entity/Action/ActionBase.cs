using UnityEngine;

public abstract class ActionBase : MonoBehaviour
{
    public abstract bool CanEnter(in InputData inputData, in MovementResult movementResult);
    public abstract void Enter(in InputData inputData, in MovementResult movementResult,ref MovementRequest movementRequest, out ActionState startAction);
    public abstract bool Tick(float deltaTime, in InputData inputData, in MovementResult movementResult,ref MovementRequest movementRequest);
    public abstract void Exit();
}
