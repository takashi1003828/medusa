using UnityEngine;

[CreateAssetMenu(fileName = "EnemyAISetting", menuName = "Enemy/AI")]
public class EnemyAISettingSO : ScriptableObject
{
    [Header("タイマー")]
    [SerializeField] private float _turnWaitTime = 0.5f;
    [SerializeField] private float _grabTime = 2f;
    [SerializeField] private float _recoveryTime = 2f;
    [SerializeField] private float _chaseTurnTime = 0.5f;
    [Header("探索設定")]
    [SerializeField] private float _searchRadius = 5f;
    [Header("レイヤー")]
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private LayerMask _terrainLayer;

    public float TurnWaitTime => _turnWaitTime;
    public float SearchRadius => _searchRadius;
    public float GrabTime => _grabTime;
    public float RecoveryTime => _recoveryTime;
    public float ChaseTurnTime => _chaseTurnTime;
    public LayerMask TargetLayer => _targetLayer;
    public LayerMask TerrainLayer => _terrainLayer;
}
