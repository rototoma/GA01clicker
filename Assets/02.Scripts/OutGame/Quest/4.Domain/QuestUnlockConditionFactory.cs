using System;

// QuestSpec의 해금 타입·인자로 해금 조건 객체를 만든다. 해금 타입을 추가하면 여기에 한 줄 더한다.
public static class QuestUnlockConditionFactory
{
    public static IQuestUnlockCondition Create(QuestSpec spec)
    {
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        switch (spec.UnlockType)
        {
            case QuestUnlockType.None:
                return new AlwaysUnlockedCondition();
            case QuestUnlockType.PrerequisiteClaimed:
                return new PrerequisiteClaimedCondition(spec.PrerequisiteQuestId);
            default:
                throw new ArgumentOutOfRangeException(nameof(spec), spec.UnlockType, $"퀘스트 {spec.Id}: 사용할 수 없는 해금 타입입니다.");
        }
    }
}
