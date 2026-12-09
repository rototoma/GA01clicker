using System.Collections.Generic;
using NUnit.Framework;

// 1번 태스크: 테이블 검증, 해금 조건, 새 퀘스트.
public class QuestSpecTests
{
    [Test]
    public void ID가_겹치는_테이블은_겹친_ID를_적은_오류가_난다()
    {
        List<QuestSpec> specs = new List<QuestSpec>
        {
            new QuestSpec(7, QuestGoalType.BackgroundTap, 10, CurrencyType.Gem, 10),
            new QuestSpec(7, QuestGoalType.CapybaraTap, 10, CurrencyType.Gem, 10),
        };

        IReadOnlyList<string> errors = QuestSpecValidator.Validate(specs);

        Assert.That(errors, Has.Some.Matches<string>(error => error.Contains("7") && error.Contains("겹칩니다")));
    }

    [Test]
    public void 목표_수량이_0이면_오류가_난다()
    {
        List<QuestSpec> specs = new List<QuestSpec> { new QuestSpec(1, QuestGoalType.BackgroundTap, 0, CurrencyType.Gem, 10) };

        Assert.That(QuestSpecValidator.Validate(specs), Is.Not.Empty);
    }

    [Test]
    public void 없는_선행_ID를_가리키면_오류가_난다()
    {
        List<QuestSpec> specs = new List<QuestSpec>
        {
            new QuestSpec(1, QuestGoalType.BackgroundTap, 10, CurrencyType.Gem, 10, QuestUnlockType.PrerequisiteClaimed, 99),
        };

        Assert.That(QuestSpecValidator.Validate(specs), Has.Some.Matches<string>(error => error.Contains("99")));
    }

    [Test]
    public void 선행_관계가_순환하면_순환_오류가_난다()
    {
        List<QuestSpec> specs = new List<QuestSpec>
        {
            new QuestSpec(1, QuestGoalType.BackgroundTap, 10, CurrencyType.Gem, 10, QuestUnlockType.PrerequisiteClaimed, 2),
            new QuestSpec(2, QuestGoalType.BackgroundTap, 10, CurrencyType.Gem, 10, QuestUnlockType.PrerequisiteClaimed, 1),
        };

        Assert.That(QuestSpecValidator.Validate(specs), Has.Some.Matches<string>(error => error.Contains("순환")));
    }

    [Test]
    public void 스펙_초기_목록_5개는_통과한다()
    {
        Assert.That(QuestSpecValidator.Validate(QuestTestData.CreateInitialSpecs()), Is.Empty);
    }

    [Test]
    public void 해금_타입이_없음이면_해금이다()
    {
        QuestSpec spec = new QuestSpec(1, QuestGoalType.BackgroundTap, 10, CurrencyType.Gem, 10);

        Assert.That(QuestUnlockConditionFactory.Create(spec).IsMet(new ClaimLookup()), Is.True);
    }

    [Test]
    public void 선행_퀘스트를_수령하지_않았으면_잠김이다()
    {
        PrerequisiteClaimedCondition condition = new PrerequisiteClaimedCondition(1);

        Assert.That(condition.IsMet(new ClaimLookup()), Is.False);
    }

    [Test]
    public void 새_퀘스트는_진행도_0_진행_중이다()
    {
        Quest quest = new Quest(new QuestSpec(1, QuestGoalType.BackgroundTap, 10, CurrencyType.Gem, 10));

        Assert.That(quest.Progress, Is.EqualTo(0));
        Assert.That(quest.State, Is.EqualTo(QuestState.InProgress));
    }

    private class ClaimLookup : IQuestClaimLookup
    {
        public readonly HashSet<int> Claimed = new HashSet<int>();

        public bool IsClaimed(int questId)
        {
            return Claimed.Contains(questId);
        }
    }
}
