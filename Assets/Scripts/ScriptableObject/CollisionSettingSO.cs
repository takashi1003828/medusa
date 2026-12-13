using System;
using UnityEngine;
[CreateAssetMenu (fileName = "CollisionSetting", menuName = "Collision/CollisionSetting")]
public class CollisionSettingSO : ScriptableObject
{
    [Header("レイヤー")]
    [SerializeField] LayerMask _terrainLayer;
    
    [Header("床判定")]
    [SerializeField] private float _groundCheckThickness = 0.05f;
    [SerializeField] private float _groundCheckWidthRatio = 0.9f;
   
    
    [Header("壁判定")]
    [SerializeField] private float _wallCheckThickness = 0.05f;
    [SerializeField] private float _wallCheckHeightRatio = 0.9f;
    
    [Header("天井判定")]
    [SerializeField] private float _ceilingCheckThickness = 0.05f;
    [SerializeField] private float _ceilingCheckWidthRatio = 0.9f;

    [Header("調整値")]
    [SerializeField] private float _castInset = 0.02f;
    [SerializeField] private float _skinWidth = 0.01f;
    public LayerMask TerrainLayer => _terrainLayer;
    public float GroundCheckThickness => _groundCheckThickness;
    public float GroundCheckWidthRatio => _groundCheckWidthRatio;
    public float WallCheckThickness => _wallCheckThickness;
    public float WallCheckHeightRatio => _wallCheckHeightRatio;
    public float CeilingCheckThickness => _ceilingCheckThickness;
    public float CeilingCheckWidthRatio => _ceilingCheckWidthRatio;
    public float SkinWidth => _skinWidth;
    public float CastInset => _castInset;
}
