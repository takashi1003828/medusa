
using UnityEngine;

public class CollisionChecker
{
    private readonly CollisionSettingSO _collisionSetting;
    private readonly Collider2D _entityCollider;
    public CollisionChecker(CollisionSettingSO collisionSetting, Collider2D entitycollider)
    {
        _collisionSetting = collisionSetting;
        _entityCollider = entitycollider;
    }
    public CollisionData Tick()
    {
        CollisionData collisionData = default;
        Bounds entityBounds = _entityCollider.bounds;
        //接地判定
        collisionData.IsGrounded = CheckGrounded(entityBounds);

        return collisionData;
    }

    private bool CheckGrounded(Bounds entityBounds)
    {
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
