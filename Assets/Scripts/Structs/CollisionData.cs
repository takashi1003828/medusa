using UnityEngine;

public struct CollisionData
{
    public bool IsGrounded;
    public bool IsTouchingCeiling;
    public bool IsTouchingLeftWall;
    public bool IsTouchingRightWall;
    public Vector2 GroundNormal;
}
