using System.Collections.Generic;
using System.Threading.Tasks;

// 단일 수령과 모두 받기가 함께 쓰는 수령 흐름(ADR-5).
// 대기 표시 → 서버 확인 → 성공이면 수령 완료·보상 지급·해금 재검사·저장, 실패면 되돌림.
public class QuestClaimProcess
{
    private readonly QuestBoard _board;
    private readonly IQuestRewardService _service;
    private readonly IRewardWallet _wallet;

    public QuestClaimProcess(QuestBoard board, IQuestRewardService service, IRewardWallet wallet)
    {
        _board = board;
        _service = service;
        _wallet = wallet;
    }

    public async Task<QuestClaimResult> RunAsync(IReadOnlyList<int> questIds)
    {
        if (_board == null || _service == null) return new QuestClaimResult(QuestClaimStatus.Failed);
        if (_board.IsClaimPending) return new QuestClaimResult(QuestClaimStatus.Busy);
        if (!_board.TryBeginClaim(questIds)) return new QuestClaimResult(QuestClaimStatus.NotClaimable);

        int dayKey = _board.CurrentDayKey;
        QuestRewardResponse response;
        try
        {
            response = await _service.ClaimAsync(questIds, dayKey);
        }
        catch (System.Exception)
        {
            _board.CancelClaim();
            throw;
        }

        switch (response)
        {
            case QuestRewardResponse.Success:
                return Complete(questIds);
            case QuestRewardResponse.DayExpired:
                _board.CancelClaim();
                _board.CheckDailyReset();
                return new QuestClaimResult(QuestClaimStatus.DayExpired);
            default:
                _board.CancelClaim();
                return new QuestClaimResult(QuestClaimStatus.Failed);
        }
    }

    private QuestClaimResult Complete(IReadOnlyList<int> questIds)
    {
        // 서버가 확인한 보상은 지급한다. 대기 중에 초기화된 퀘스트가 있어도 서버 판정을 따른다.
        List<Quest> quests = new List<Quest>();
        foreach (int id in questIds)
        {
            if (_board.TryGet(id, out Quest quest))
            {
                quests.Add(quest);
            }
        }

        IReadOnlyList<Currency> rewards = QuestRewardSummary.Sum(quests);
        _board.CompleteClaim(questIds);
        foreach (Currency reward in rewards)
        {
            _wallet?.Add(reward);
        }

        return new QuestClaimResult(QuestClaimStatus.Success, rewards);
    }
}
