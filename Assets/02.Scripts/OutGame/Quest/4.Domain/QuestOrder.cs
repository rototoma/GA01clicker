using System.Collections.Generic;

// 팝업 목록 정렬 규칙(R39): 수령 가능 → 진행 중 → 수령 완료, 같은 상태는 테이블 순서.
public static class QuestOrder
{
    public static List<Quest> Sort(IEnumerable<Quest> quests)
    {
        List<Quest> sorted = new List<Quest>(quests);
        sorted.Sort(Compare);
        return sorted;
    }

    public static int Compare(Quest a, Quest b)
    {
        int byState = GetRank(a.State).CompareTo(GetRank(b.State));
        return byState != 0 ? byState : a.TableIndex.CompareTo(b.TableIndex);
    }

    private static int GetRank(QuestState state)
    {
        switch (state)
        {
            case QuestState.Claimable:
                return 0;
            case QuestState.InProgress:
                return 1;
            default:
                return 2;
        }
    }
}
