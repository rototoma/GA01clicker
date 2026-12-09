using System.Collections.Generic;

// 여러 퀘스트의 보상을 재화 종류별로 합친다(R48). 재화 종류 순서대로 돌려준다.
public static class QuestRewardSummary
{
    public static IReadOnlyList<Currency> Sum(IEnumerable<Quest> quests)
    {
        SortedDictionary<CurrencyType, Currency> totals = new SortedDictionary<CurrencyType, Currency>();
        foreach (Quest quest in quests)
        {
            Currency reward = quest.Reward;
            totals[reward.Type] = totals.TryGetValue(reward.Type, out Currency total) ? total + reward : reward;
        }

        return new List<Currency>(totals.Values);
    }
}
