
using UnityEngine;

public static class LocomotionStateResolver
{
    public static LocomotionState Resolve(in MovementResult movementResult, float maxWalkSpeed)
    {
        //まずは接地判定
        if(!movementResult.Collision.IsGrounded)
        {
            return movementResult.Velocity.y > 0f ?
            LocomotionState.Rising : LocomotionState.Falling;
        }
        float speed = Mathf.Abs(movementResult.Velocity.x);
        if( speed > maxWalkSpeed )
        {
            return LocomotionState.Dash;
        }
        if( speed > 0f )
        {
            return LocomotionState.Walk;
        }
        return LocomotionState.Idle;
    }
}
