using System.Xml.Serialization;
using UnityEngine;

public class HideChecker : MonoBehaviour
{
    [SerializeField] private LayerMask _hideAreaLayer;
    [SerializeField] private BoxCollider2D _entityCollider;

    private float _gizmoradius = 0.1f;

    private Vector2 WorldCenter => transform.TransformPoint(_entityCollider.offset);
    void Awake()
    {
        if(_hideAreaLayer.value == 0 || _entityCollider == null)
        {
            Debug.LogError($"{this}SerializeFieldが未割り当てです。");
            enabled = false;
            return;
        }
    }
    void Reset()
    {
        TryGetComponent<BoxCollider2D>(out _entityCollider);
    }

    public bool IsHidden()
    {
        //ワールド座標でのコライダー中心ポイントがhideAreaに入っているのか判定
        Collider2D hideArea = Physics2D.OverlapPoint(WorldCenter,_hideAreaLayer);
        return hideArea != null;
    }
#region Gizmos
    private void OnDrawGizmosSelected()
    {
        //ゲーム再生していなくても実行されるため早期リターン
        if(_entityCollider == null)
        {
            return;
        }
        Gizmos.color = IsHidden() ? Color.green : Color.red;

        Gizmos.DrawSphere(WorldCenter, _gizmoradius);
    }
#endregion
}
