// 해금 조건이 다른 퀘스트의 수령 여부를 물을 때 쓰는 창구.
public interface IQuestClaimLookup
{
    bool IsClaimed(int questId);
}
