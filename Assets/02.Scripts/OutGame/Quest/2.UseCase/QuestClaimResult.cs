using System.Collections.Generic;

// 수령 결과. 성공하면 받은 보상을 재화 종류별로 합친 값을 담는다(R48).
public class QuestClaimResult
{
    private static readonly IReadOnlyList<Currency> NoRewards = new List<Currency>();

    public QuestClaimStatus Status { get; }
    public IReadOnlyList<Currency> Rewards { get; }

    public bool IsSuccess => Status == QuestClaimStatus.Success;

    public QuestClaimResult(QuestClaimStatus status, IReadOnlyList<Currency> rewards = null)
    {
        Status = status;
        Rewards = rewards ?? NoRewards;
    }
}
