public class ReactionController
{
    public ReactionState CurrentReactionState { get; private set; }
    public bool IsMovementLock => CurrentReactionState != ReactionState.Normal;
    public void ResetReaction()
    {
        //強制的にリセットする。
        CurrentReactionState = ReactionState.Normal;
    }
    public bool TryEnterReaction(ReactionState nextReaction)
    {
        if(!CheckCanEnterReaction(nextReaction))
        {
            return false;
        }
        CurrentReactionState = nextReaction;
        return true;    
    }

    public bool EndReactoin(ReactionState reactionState)
    {
        bool canEnd = CurrentReactionState == reactionState && reactionState != ReactionState.Normal;
        if (!canEnd)
        {
            return false;
        }
        CurrentReactionState = ReactionState.Normal;
        return true;
    }

    private bool CheckCanEnterReaction(ReactionState nextReaction)
    {
        //遷移可能条件
        bool canReaction = CurrentReactionState != nextReaction && CurrentReactionState != ReactionState.Petrification;
        return canReaction;
    }
}
