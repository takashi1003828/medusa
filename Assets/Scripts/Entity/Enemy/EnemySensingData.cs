using UnityEngine;

public struct EnemySensingData
{
    public bool HasWallAhead;
    public bool HascliffAhead;
    public bool IsPlayerDetected;
    public bool IsPlayerTouching;
    public float DirectionToPlayer;
    public EntityPresenter PlayerPresenter;
}
