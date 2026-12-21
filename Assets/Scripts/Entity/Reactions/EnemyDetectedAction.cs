using UnityEngine;
public class EnemyDetectedAction : DetectedActionBase
{
    [SerializeField] private Enemy _enemy;

    private PetrifiedEnemyManager _petrifiedEnemyManager;

    public void Initialize(PetrifiedEnemyManager manager)
    {
        if(_enemy == null ||
        manager == null)
        {
            Debug.LogError("SerializeFIeldが未登録です。",this);
            enabled = false;
            return;
        }
        _petrifiedEnemyManager = manager;
        return;
    }
    protected override void OnPetrified()
    {
        _enemy.NotifyPetrified();
        _petrifiedEnemyManager.Register(_enemy);
    }
}
