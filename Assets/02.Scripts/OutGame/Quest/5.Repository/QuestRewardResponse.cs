// 보상 수령 서비스의 응답.
public enum QuestRewardResponse
{
    Success,
    // 서버 오류·네트워크 문제 등으로 실패했다(R24).
    Failed,
    // 요청의 날짜가 이미 지났다(R30).
    DayExpired,
}
