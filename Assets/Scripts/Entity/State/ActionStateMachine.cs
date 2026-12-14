public class ActionStateMachine
{
    public ActionState CurrentState { get; private set;} = ActionState.Normal;
    private readonly MoveStateSO _moveState;
    private float _slideTimer;

    public ActionStateMachine(MoveStateSO moveState)
    {
        _moveState = moveState;
    }
    
    public void Tick(float deltaTime, InputData inputData, CollisionData collisionData)
    {
        switch(CurrentState)
        {
            case ActionState.Normal:
                TickNormal(inputData, collisionData);
                break;
            case ActionState.Sliding:
                TickSliding(deltaTime);
                break;
            default:
                break;
        }
    }

    private void TickNormal(InputData inputData, CollisionData collisionData)
    {
        bool requestSlideChange = collisionData.IsGrounded && inputData.MoveAxis != 0 && inputData.SlidePressed;
        //スライドステートに移行
        if(requestSlideChange)
        {
            ChangeState(ActionState.Sliding);
        }
    }

    private void TickSliding(float deltaTime)
    {
        _slideTimer -= deltaTime;
        if(_slideTimer <= 0f)
        {
            ChangeState(ActionState.Normal);
        }
    }
    private void ChangeState(ActionState nextState)
    {
        if(CurrentState == nextState)
        {
            return;
        }

        ExitState(CurrentState);
        CurrentState = nextState;
        EnterState(CurrentState);
    }
    private void EnterState(ActionState state)
    {
        switch(state)
        {
            case ActionState.Sliding:
                //タイマーの初期化
                _slideTimer = _moveState.SlideDuration;
                break;
        }
    }
    private void ExitState(ActionState state)
    {
        
    }
}
