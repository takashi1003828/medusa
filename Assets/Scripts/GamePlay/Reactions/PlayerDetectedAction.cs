using System;
public class PlayerDetectedAction : DetectedActionBase
{
    public event Action PlayerPetrified;
    protected override void OnPetrified()
    {
        //プレイヤーが石化→ゲームオーバ-イベント発火
        PlayerPetrified?.Invoke();
    }
}
