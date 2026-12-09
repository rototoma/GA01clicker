using System.Threading.Tasks;

// 퀘스트 하나의 보상을 받는다.
public class ClaimQuestRewardUseCase
{
    private readonly QuestClaimProcess _process;

    public ClaimQuestRewardUseCase()
        : this(QuestManager.Instance != null ? QuestManager.Instance.Board : null,
            QuestManager.Instance != null ? QuestManager.Instance.RewardService : null,
            new CurrencyManagerWallet())
    {
    }

    public ClaimQuestRewardUseCase(QuestBoard board, IQuestRewardService service, IRewardWallet wallet)
    {
        _process = new QuestClaimProcess(board, service, wallet);
    }

    public Task<QuestClaimResult> ExecuteAsync(int questId)
    {
        return _process.RunAsync(new[] { questId });
    }
}
