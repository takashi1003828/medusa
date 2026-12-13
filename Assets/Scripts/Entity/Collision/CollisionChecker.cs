using UnityEngine;

public class CollisionChecker
{
    private readonly CollisionSettingSO _collisionSetting;
    private readonly Collider2D _entityCollider;
    private CastDebugData _horizontalDebug;
    private CastDebugData _verticalDebug;

    private float CastPadding => _collisionSetting.CastInset + _collisionSetting.SkinWidth;
    public CollisionChecker(CollisionSettingSO collisionSetting, Collider2D entityCollider, ref MovementResult result)
    {
        _collisionSetting = collisionSetting;
        _entityCollider = entityCollider;
        result.Collision.IsGrounded = CheckGrounded();
    }

    public void ResolveMovement(ref MovementResult result, float deltaTime)
    {
        Physics2D.SyncTransforms();
        Bounds entityBounds = _entityCollider.bounds;
        //まずは衝突判定をリセット
        result.Collision = default;
        _verticalDebug = default;
        _horizontalDebug = default;
        //希望移動距離を計算
        CalculateDisplacement(deltaTime, ref result);
        //補正する
        ResolveHorizontal(ref result, entityBounds);
        //仮想でx移動した際の判定を用意
        Bounds virtualBounds = entityBounds;
        virtualBounds.center += Vector3.right * result.Displacement.x;

        ResolveVertical(ref result, virtualBounds);
    }
    
    private void ResolveHorizontal(ref MovementResult movementResult, Bounds entityBounds)
    {
        //進みたい距離と方向を取得
        float moveHorizontal = movementResult.Displacement.x;
        if (moveHorizontal == 0f)
        {
            return;
        }
        Vector2 moveDirection = (moveHorizontal < 0) ? Vector2.left : Vector2.right;
        //進む方向にBoxCastして判定を取得
        RaycastHit2D hitResult = Cast(entityBounds, moveHorizontal, moveDirection, out _horizontalDebug);
        if (hitResult.collider == null)
        {
            return;
        }
        //HitしたColliderへの距離から動ける距離を計算して補正・速度を0に。
        moveHorizontal = CalculateAllowedDistance(hitResult.distance, moveHorizontal);
        movementResult.Displacement.x = moveHorizontal * moveDirection.x;
        movementResult.Velocity.x = 0f;
        //フラグの管理
        if (hitResult.normal.x < 0)
        {
            movementResult.Collision.IsTouchingRightWall = true;
        }
        else
        {
            movementResult.Collision.IsTouchingLeftWall = true;
        }
    }
    private void ResolveVertical(ref MovementResult movementResult, Bounds entityBounds)
    {
        //進みたい距離と方向の取得
        float moveVertical = movementResult.Displacement.y;
        Vector2 moveDirection = (moveVertical > 0) ? Vector2.up : Vector2.down;
        //BoxCastを行う
        RaycastHit2D hitResult = Cast(entityBounds, moveVertical, moveDirection, out _verticalDebug);
        if (hitResult.collider == null)
        {
            return;
        }
        //あたったColliderへの距離を取得・制限して速度を0に。
        moveVertical = CalculateAllowedDistance(hitResult.distance, moveVertical);
        movementResult.Displacement.y = moveVertical * moveDirection.y;
        movementResult.Velocity.y = 0f;
        if (hitResult.normal.y < 0)
        {
            movementResult.Collision.IsTouchingCeiling = true;
        }
        else
        {
            movementResult.Collision.IsGrounded = true;
        }
    }
    private RaycastHit2D Cast(Bounds entityBounds, float move, Vector2 moveDirection, out CastDebugData debugData)
    {
        float distance = Mathf.Abs(move) + CastPadding;
        //判定サイズをentityのサイズから少し縮小して微細なめり込みを無視する。
        Vector2 castSize = CalculateCastSize(entityBounds);
        RaycastHit2D hit = Physics2D.BoxCast(entityBounds.center, castSize, 0f, moveDirection, distance, _collisionSetting.TerrainLayer);
        debugData = new CastDebugData
        {
            Origin = entityBounds.center,
            Size = castSize,
            Direction = moveDirection,
            Distance = distance,
            Hit = hit,
            IsValid = true
        };
        return hit;
    }
    private float CalculateAllowedDistance(float hitDistance, float desiredDistance)
    {
        //ヒットした距離から補正値を引く
        float allowedDistance = hitDistance - CastPadding;
        //移動距離が補正によって-になっていないか、元々の移動距離より長くなっていないかを補正
        return Mathf.Clamp(allowedDistance, 0f, Mathf.Abs(desiredDistance));

    }
    private Vector2 CalculateCastSize(Bounds entityBounds)
    {
        return (Vector2)entityBounds.size - Vector2.one * _collisionSetting.CastInset * 2f;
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
# region Gizmos
    public void DrawGizmos()
    {
        Bounds entityBounds = _entityCollider.bounds;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(entityBounds.center, entityBounds.size);
        Gizmos.color = Color.yellow;
        Vector2 castSize = CalculateCastSize(entityBounds);
        Gizmos.DrawWireCube(entityBounds.center, castSize);
        DrawCastGizmos(_horizontalDebug);
        DrawCastGizmos(_verticalDebug);
    }
    private void DrawCastGizmos(CastDebugData debugData)
    {
        if(!debugData.IsValid)
        {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(debugData.Origin, debugData.Size);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube((debugData.Origin + debugData.Direction * debugData.Distance), debugData.Size);
        if(debugData.Hit.collider == null)
        {
            return;
        }
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(debugData.Hit.point, 0.05f);
        Gizmos.color = Color.green;
        Gizmos.DrawRay(debugData.Hit.point, debugData.Hit.normal);
    }
# endregion

}
