
using UnityEngine;

public class CollisionChecker
{
    private readonly CollisionSettingSO _collisionSetting;
    private readonly Collider2D _entityCollider;

    public CollisionChecker(CollisionSettingSO collisionSetting, Collider2D entitycollider, ref MovementResult result)
    {
        _collisionSetting = collisionSetting;
        _entityCollider = entitycollider;
        result.Collision.IsGrounded = CheckGrounded();
    }

    public void ResolveMovement(ref MovementResult result, float deltaTime)
    {
        Bounds entityBounds = _entityCollider.bounds;
        //まずは衝突判定をリセット
        result.Collision = default;

        ResolveVertical(ref result, deltaTime);

        CalculateDisplacement(deltaTime, ref result);

    }
    private void ResolveVertical(ref MovementResult movementResult, float deltaTime)
    {
        if(CheckGrounded() && movementResult.Velocity.y <= 0f)
        {
            movementResult.Collision.IsGrounded = true;
            movementResult.Velocity.y = 0f;
        }
    }
    private void CalculateDisplacement(float deltaTime, ref MovementResult result)
    {
        result.Displacement = result.Velocity * deltaTime;
    }
    private bool CheckGrounded()
    {
        Bounds entityBounds = _entityCollider.bounds;
        //エンティティの大きさに対する幅をwidthとする。
        //判定の中心座標の計算
        //yは判定の厚さ/2をすることで中心座標を計算
        float collisionPointX = entityBounds.center.x;
        float collisionPointY = entityBounds.min.y - (_collisionSetting.GroundCheckThickness / 2);
        Vector2 collisionPoint = new Vector2(collisionPointX, collisionPointY);

        //判定のサイズを計算
        //幅はエンティティ*割合で計算
        float collisionSizeX = entityBounds.size.x * _collisionSetting.GroundCheckWidthRatio;
        float collisionSizeY = _collisionSetting.GroundCheckThickness;
        Vector2 collisionSize = new Vector2(collisionSizeX, collisionSizeY);
        return Physics2D.OverlapBox(collisionPoint, collisionSize, 0f, _collisionSetting.TerrainLayer) != null;
    }

    
}
