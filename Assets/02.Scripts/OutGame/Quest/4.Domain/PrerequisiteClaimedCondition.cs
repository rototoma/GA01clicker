// 해금 타입 "선행 퀘스트 수령": 지정한 퀘스트를 수령 완료했으면 해금된다.
public class PrerequisiteClaimedCondition : IQuestUnlockCondition
{
    public int PrerequisiteQuestId { get; }

    public PrerequisiteClaimedCondition(int prerequisiteQuestId)
    {
        PrerequisiteQuestId = prerequisiteQuestId;
    }

    public bool IsMet(IQuestClaimLookup lookup)
    {
        return lookup != null && lookup.IsClaimed(PrerequisiteQuestId);
    }
}
