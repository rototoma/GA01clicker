using System.Collections.Generic;
using System.Threading.Tasks;

// 수령 가능한 퀘스트 전부를 요청 한 번으로 받는다. 전부 성공하거나 전부 실패한다(R22, R23).
public class ClaimAllQuestRewardsUseCase
{
    private readonly QuestBoard _board;
    private readonly QuestClaimProcess _process;

    public ClaimAllQuestRewardsUseCase()
        : this(QuestManager.Instance != null ? QuestManager.Instance.Board : null,
            QuestManager.Instance != null ? QuestManager.Instance.RewardService : null,
            new CurrencyManagerWallet())
    {
    }

    public ClaimAllQuestRewardsUseCase(QuestBoard board, IQuestRewardService service, IRewardWallet wallet)
    {
        _board = board;
        _process = new QuestClaimProcess(board, service, wallet);
    }

    public Task<QuestClaimResult> ExecuteAsync()
    {
        if (_board == null) return Task.FromResult(new QuestClaimResult(QuestClaimStatus.Failed));
        if (_board.IsClaimPending) return Task.FromResult(new QuestClaimResult(QuestClaimStatus.Busy));

        List<int> ids = _board.GetClaimableIds();
        if (ids.Count == 0) return Task.FromResult(new QuestClaimResult(QuestClaimStatus.NotClaimable));

        return _process.RunAsync(ids);
    }
}
