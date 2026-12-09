// 해금 타입 "없음": 처음부터 해금되어 있다.
public class AlwaysUnlockedCondition : IQuestUnlockCondition
{
    public bool IsMet(IQuestClaimLookup lookup)
    {
        return true;
    }
}
