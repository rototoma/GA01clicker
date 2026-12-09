// 인게임 이벤트를 퀘스트 목표 타입으로 바꾸는 규칙.
public static class QuestGoalMapper
{
    // 플레이어가 직접 탭한 카피바라만 카피바라 탭으로 센다. 자동 클릭은 세지 않는다(R5).
    public static bool TryFromCapybaraHit(ClickInfo clickInfo, out QuestGoalType goalType)
    {
        goalType = QuestGoalType.CapybaraTap;
        return clickInfo.ClickType == ClickType.Manual;
    }
}
