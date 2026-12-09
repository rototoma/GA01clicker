using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// 서버가 붙기 전까지 쓰는 로컬 구현. 지연 시간과 실패 모드는 확인용으로 바깥에서 정한다.
// 응답 시점의 현지 날짜가 요청의 날짜와 다르면 날짜 지남으로 거부한다(R30).
public class LocalQuestRewardService : IQuestRewardService
{
    private readonly Func<float> _getDelaySeconds;
    private readonly Func<bool> _getFailMode;
    private readonly Func<int> _getCurrentDayKey;

    public LocalQuestRewardService(Func<float> getDelaySeconds, Func<bool> getFailMode, Func<int> getCurrentDayKey)
    {
        _getDelaySeconds = getDelaySeconds;
        _getFailMode = getFailMode;
        _getCurrentDayKey = getCurrentDayKey;
    }

    public async Task<QuestRewardResponse> ClaimAsync(IReadOnlyList<int> questIds, int dayKey)
    {
        float delay = _getDelaySeconds?.Invoke() ?? 0f;
        if (delay > 0f)
        {
            await Task.Delay(TimeSpan.FromSeconds(delay));
        }

        if (_getCurrentDayKey != null && _getCurrentDayKey() != dayKey) return QuestRewardResponse.DayExpired;
        if (_getFailMode != null && _getFailMode()) return QuestRewardResponse.Failed;

        return QuestRewardResponse.Success;
    }
}
