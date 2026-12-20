using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class EnemyRule
{
    private Collider2D _enemyCollider;
    private EnemyAISettingSO _enemyAIState;
    private Bounds EnemyBounds => _enemyCollider.bounds;
    private Vector2 EnemyStepPoint => new Vector2(EnemyBounds.center.x, EnemyBounds.min.y);
    private Vector2 EnemyHalfX => new Vector2(EnemyBounds.size.x / 2f, 0f);
    private float EnemyHalfY => EnemyBounds.size.y / 2f;
    private LayerMask TerrainLayer => _enemyAIState.TerrainLayer;
    private LayerMask PlayerLayer => _enemyAIState.TargetLayer;
    public EnemyRule(EnemyAISettingSO enemyAIState, Collider2D collider)
    {
        _enemyAIState = enemyAIState;
        _enemyCollider = collider;
    }
    public EnemySensingData Tick(in float direction, in CollisionData collisionData, in EnemyState currentEnemyState)
    {
        EnemySensingData enemySensingData = default;
        enemySensingData.IsPlayerDetected = TryFindPlayer(direction,out enemySensingData.DirectionToPlayer);
        //プレイヤーを発見した場合プレイヤーの方向の崖、壁を検査
        float nextDirection = DecideCheckDirection(currentEnemyState,direction,enemySensingData.DirectionToPlayer);
        enemySensingData.HascliffAhead = CheckEdgeCliff(nextDirection);
        enemySensingData.HasWallAhead = CheckTouchWall(nextDirection, collisionData);
        enemySensingData.IsPlayerTouching = CheckPlayerTouch(out enemySensingData.PlayerPresenter);
        return enemySensingData;
    }
    private bool CheckEdgeCliff(in float direction)
    {
        //足元より少し先の座標を取得
        Vector2 frontStepPoint = EnemyStepPoint + EnemyHalfX * direction;
        RaycastHit2D hit = Physics2D.Raycast(frontStepPoint, Vector2.down, EnemyHalfY, TerrainLayer);
        return hit.collider == null;
    }

    private bool CheckTouchWall(in float direction, in CollisionData collisionData)
    {
        bool isturn = (direction > 0 && collisionData.IsTouchingRightWall) || (direction < 0 && collisionData.IsTouchingLeftWall);
        return isturn;
    }
    private bool TryFindPlayer(float Currentdirection,out float playerDirection)
    {
        playerDirection = 0f;
        Collider2D hit = Physics2D.OverlapCircle(EnemyBounds.center, _enemyAIState.SearchRadius, PlayerLayer);
        if (hit == null)
        {
            return false;
        }
        float distance = Vector2.Distance(EnemyBounds.center, hit.bounds.center);
        Vector2 direction = hit.bounds.center - EnemyBounds.center;
        direction = direction.normalized;
        RaycastHit2D wall = Physics2D.Raycast(EnemyBounds.center, direction, distance, TerrainLayer);
        if(wall.collider != null)
        {
            return false;
        }
        //検知距離かつ壁がない時
        playerDirection = 1f * Mathf.Sign(direction.x);
        return true;
    }
    private bool CheckPlayerTouch(out EntityPresenter playerPersenter)
    {
        playerPersenter = null;
        Collider2D hit = Physics2D.OverlapBox(EnemyBounds.center, EnemyBounds.size,0f, PlayerLayer);
        if(hit == null)
        {
            return false;
        }
        return hit.TryGetComponent<EntityPresenter>(out playerPersenter);
    }

    private float DecideCheckDirection(in EnemyState enemyState,in float currentDirection,in float playerDirection)
    {
        if(enemyState == EnemyState.Chase)
        {
            return playerDirection;
        }
        if(enemyState == EnemyState.TurnWait)
        {
            return -currentDirection;
        }
        return currentDirection;
    }
}
