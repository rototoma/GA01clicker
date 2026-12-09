// 퀘스트 상태: 진행 중 → 완료(수령 가능) → 수령 완료.
public enum QuestState
{
    InProgress,
    Claimable,
    Claimed,
}
