using UnityEngine;
[CreateAssetMenu (fileName = "CollisionSetting", menuName = "Collision/CollisionSetting")]
public class CollisionSettingSO : ScriptableObject
{
    [SerializeField] LayerMask _terrainLayer;
    [SerializeField] private float _groundCheckThickness = 0.05f;
    [SerializeField] private float _groundCheckWidthRatio = 0.9f;
    [SerializeField] private float _wallCheckThickness = 0.05f;
    [SerializeField] private float _wallCheckHeightRatio = 0.9f;
    [SerializeField] private float _ceilingCheckThickness = 0.05f;
    [SerializeField] private float _ceilingCheckWidthRatio = 0.9f;

    public LayerMask TerrainLayer => _terrainLayer;
    public float GroundCheckThickness => _groundCheckThickness;
    public float GroundCheckWidthRatio => _groundCheckWidthRatio;
    public float WallCheckThickness => _wallCheckThickness;
    public float WallCheckHeightRatio => _wallCheckHeightRatio;
    public float CeilingCheckThickness => _ceilingCheckThickness;
    public float CeilingCheckWidthRatio => _ceilingCheckWidthRatio;
}
