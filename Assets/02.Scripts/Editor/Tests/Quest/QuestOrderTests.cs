using System.Collections.Generic;
using NUnit.Framework;

// 7번 태스크: 목록 정렬.
public class QuestOrderTests
{
    private static Quest CreateQuest(int id, int tableIndex, QuestState state)
    {
        Quest quest = new Quest(new QuestSpec(id, QuestGoalType.BackgroundTap, 10, CurrencyType.Gem, 10), tableIndex);
        quest.Restore(state == QuestState.InProgress ? 0 : 10, state, true);
        return quest;
    }

    private static List<int> Ids(List<Quest> quests)
    {
        return quests.ConvertAll(quest => quest.Id);
    }

    [Test]
    public void 수령_가능_진행_중_수령_완료_순으로_정렬한다()
    {
        List<Quest> quests = new List<Quest>
        {
            CreateQuest(1, 0, QuestState.InProgress),
            CreateQuest(2, 1, QuestState.Claimed),
            CreateQuest(3, 2, QuestState.Claimable),
        };

        Assert.That(Ids(QuestOrder.Sort(quests)), Is.EqualTo(new[] { 3, 1, 2 }));
    }

    [Test]
    public void 같은_상태는_테이블_순서대로_정렬한다()
    {
        List<Quest> quests = new List<Quest>
        {
            CreateQuest(3, 2, QuestState.InProgress),
            CreateQuest(1, 0, QuestState.InProgress),
        };

        Assert.That(Ids(QuestOrder.Sort(quests)), Is.EqualTo(new[] { 1, 3 }));
    }
}
