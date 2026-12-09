using System.Collections.Generic;
using System.Threading.Tasks;

// 보상 수령을 서버에 확인받는다. 단일 수령이든 모두 받기든 요청 한 번으로 보내고, 결과는 전부 성공 또는 전부 실패이다(R20, R23).
public interface IQuestRewardService
{
    Task<QuestRewardResponse> ClaimAsync(IReadOnlyList<int> questIds, int dayKey);
}
