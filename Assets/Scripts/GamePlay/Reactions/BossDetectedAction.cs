using UnityEngine;
public class BossDetectedAction : DetectedActionBase
{
    [SerializeField] private int _maxDetectCount = 3; 
    private int _detectCount;

    protected override bool CanPetrify()
    {
        _detectCount++;
        //ボスは3回見つかると石化
        return _detectCount >= _maxDetectCount;
    }
}
