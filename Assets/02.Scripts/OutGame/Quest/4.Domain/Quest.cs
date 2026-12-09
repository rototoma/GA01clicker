using System;

// 퀘스트 엔티티. 기획 값(QuestSpec)과 오늘의 진행도·상태·해금 여부를 들고 있고, ID로 서로를 구별한다.
public class Quest : IEquatable<Quest>
{
    private readonly QuestSpec _spec;

    public QuestSpec Spec => _spec;
    public int Id => _spec.Id;
    public QuestGoalType GoalType => _spec.GoalType;
    public long GoalAmount => _spec.GoalAmount;
    public Currency Reward => _spec.Reward;

    // 테이블에서의 순서. 같은 상태끼리 정렬할 때 쓴다.
    public int TableIndex { get; }
    public IQuestUnlockCondition UnlockCondition { get; }

    public long Progress { get; private set; }
    public QuestState State { get; private set; }
    public bool IsUnlocked { get; private set; }

    public bool IsClaimable => IsUnlocked && State == QuestState.Claimable;

    // 진행도 0, 진행 중, 잠김 상태로 만든다. 해금은 Unlock()으로 한다.
    public Quest(QuestSpec spec, int tableIndex = 0)
    {
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "퀘스트 기획 값이 없습니다.");
        }

        if (spec.GoalAmount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.GoalAmount, $"퀘스트 {spec.Id}: 목표 수량은 0보다 커야 합니다.");
        }

        _spec = spec;
        TableIndex = tableIndex;
        UnlockCondition = QuestUnlockConditionFactory.Create(spec);
        Progress = 0;
        State = QuestState.InProgress;
    }

    // 해금하고 진행도 0부터 센다(R16). 이미 해금되어 있으면 false.
    public bool Unlock()
    {
        if (IsUnlocked) return false;

        IsUnlocked = true;
        Progress = 0;
        State = QuestState.InProgress;
        return true;
    }

    // 진행도를 더한다. 잠김·완료·수령 완료면 바꾸지 않는다(R12, R13).
    // 목표에서 멈추고(R10) 도달하면 완료가 된다(R11). 진행도가 바뀌었으면 true.
    public bool AddProgress(long amount)
    {
        if (amount <= 0) return false;
        if (!IsUnlocked || State != QuestState.InProgress) return false;

        long remaining = GoalAmount - Progress;
        Progress += Math.Min(amount, remaining);
        if (Progress >= GoalAmount)
        {
            State = QuestState.Claimable;
        }

        return true;
    }

    // 수령 완료로 바꾼다. 수령 가능 상태가 아니면 false.
    public bool MarkClaimed()
    {
        if (!IsClaimable) return false;

        State = QuestState.Claimed;
        Progress = GoalAmount;
        return true;
    }

    // 일일 초기화: 진행도 0, 진행 중. 해금 여부는 그대로 둔다(R17, R27).
    public void ResetDaily()
    {
        Progress = 0;
        State = QuestState.InProgress;
    }

    // 저장된 값으로 되돌린다. 값이 어긋나 있으면 바로잡고, 바로잡았으면 true를 돌려준다.
    public bool Restore(long progress, QuestState state, bool isUnlocked)
    {
        bool corrected = false;
        IsUnlocked = isUnlocked;

        if (!Enum.IsDefined(typeof(QuestState), state))
        {
            state = QuestState.InProgress;
            corrected = true;
        }

        if (progress < 0 || progress > GoalAmount)
        {
            progress = Math.Clamp(progress, 0, GoalAmount);
            corrected = true;
        }

        if (state == QuestState.Claimed)
        {
            corrected |= progress != GoalAmount;
            progress = GoalAmount;
        }
        else
        {
            QuestState expected = progress >= GoalAmount ? QuestState.Claimable : QuestState.InProgress;
            corrected |= expected != state;
            state = expected;
        }

        Progress = progress;
        State = state;
        return corrected;
    }

    public bool Equals(Quest other)
    {
        return other != null && Id == other.Id;
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as Quest);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
