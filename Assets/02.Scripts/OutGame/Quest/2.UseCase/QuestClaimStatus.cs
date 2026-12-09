// 수령 결과의 종류. 안내 문구와 연출은 Presentation이 이 값을 보고 고른다.
public enum QuestClaimStatus
{
    Success,
    // 받을 퀘스트가 없거나 수령 가능 상태가 아니다. 서버에 요청하지 않았다.
    NotClaimable,
    // 다른 수령 응답을 기다리는 중이라 거부했다(R21). 서버에 요청하지 않았다.
    Busy,
    // 서버 오류·네트워크 문제로 실패했다(R24).
    Failed,
    // 요청한 날짜가 지나 퀘스트가 초기화되었다(R30).
    DayExpired,
}
