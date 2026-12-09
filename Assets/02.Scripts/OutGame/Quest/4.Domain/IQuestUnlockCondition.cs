// 퀘스트 해금 조건. 해금 타입마다 구현을 하나씩 둔다.
public interface IQuestUnlockCondition
{
    bool IsMet(IQuestClaimLookup lookup);
}
