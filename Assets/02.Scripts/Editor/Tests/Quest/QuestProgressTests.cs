using NUnit.Framework;

// 2~4번 태스크: 진행도 규칙, 보고, 수령 가능 수, 카피바라 탭.
public class QuestProgressTests
{
    private static Quest CreateUnlockedQuest(long progress)
    {
        Quest quest = new Quest(new QuestSpec(1, QuestGoalType.BackgroundTap, 10, CurrencyType.Gem, 10));
        quest.Unlock();
        quest.AddProgress(progress);
        return quest;
    }

    [Test]
    public void 진행도_9에_1을_더하면_10이고_완료다()
    {
        Quest quest = CreateUnlockedQuest(9);

        quest.AddProgress(1);

        Assert.That(quest.Progress, Is.EqualTo(10));
        Assert.That(quest.State, Is.EqualTo(QuestState.Claimable));
    }

    [Test]
    public void 진행도_9에_5를_더하면_10에서_멈춘다()
    {
        Quest quest = CreateUnlockedQuest(9);

        quest.AddProgress(5);

        Assert.That(quest.Progress, Is.EqualTo(10));
    }

    [Test]
    public void 완료된_퀘스트는_더해도_바뀌지_않는다()
    {
        Quest quest = CreateUnlockedQuest(10);

        bool changed = quest.AddProgress(1);

        Assert.That(changed, Is.False);
        Assert.That(quest.Progress, Is.EqualTo(10));
    }

    [Test]
    public void 배경_탭_퀘스트_두_개가_해금되어_있으면_둘_다_오른다()
    {
        QuestBoard board = QuestTestData.CreateBoard();
        board.Get(4).Unlock();

        board.Report(QuestGoalType.BackgroundTap);

        Assert.That(board.Get(1).Progress, Is.EqualTo(1));
        Assert.That(board.Get(4).Progress, Is.EqualTo(1));
    }

    [Test]
    public void 잠긴_배경_탭_퀘스트는_오르지_않는다()
    {
        QuestBoard board = QuestTestData.CreateBoard();

        board.Report(QuestGoalType.BackgroundTap);

        Assert.That(board.Get(4).IsUnlocked, Is.False);
        Assert.That(board.Get(4).Progress, Is.EqualTo(0));
    }

    [Test]
    public void 카피바라_탭_퀘스트는_배경_탭으로_오르지_않는다()
    {
        QuestBoard board = QuestTestData.CreateBoard();

        board.Report(QuestGoalType.BackgroundTap);

        Assert.That(board.Get(2).Progress, Is.EqualTo(0));
    }

    [Test]
    public void 목표에_도달하면_완료_이벤트가_한_번_발생한다()
    {
        QuestBoard board = QuestTestData.CreateBoard();
        int completedCount = 0;
        board.OnQuestCompleted += _ => completedCount++;

        board.Report(QuestGoalType.BackgroundTap, 9);
        board.Report(QuestGoalType.BackgroundTap);
        board.Report(QuestGoalType.BackgroundTap);

        Assert.That(completedCount, Is.EqualTo(1));
    }

    [Test]
    public void 퀘스트가_완료되면_수령_가능_수가_1이_되고_변경_이벤트가_발생한다()
    {
        QuestBoard board = QuestTestData.CreateBoard();
        int? changedTo = null;
        board.OnClaimableCountChanged += count => changedTo = count;

        board.Report(QuestGoalType.BackgroundTap, 10);

        Assert.That(board.ClaimableCount, Is.EqualTo(1));
        Assert.That(changedTo, Is.EqualTo(1));
    }

    [Test]
    public void 완료가_아닌_진행도만_더하면_수령_가능_수_이벤트가_없다()
    {
        QuestBoard board = QuestTestData.CreateBoard();
        board.Report(QuestGoalType.BackgroundTap, 10);
        int eventCount = 0;
        board.OnClaimableCountChanged += _ => eventCount++;

        board.Report(QuestGoalType.CapybaraTap);

        Assert.That(eventCount, Is.EqualTo(0));
    }

    [Test]
    public void 카피바라_탭을_보고하면_1_오른다()
    {
        QuestBoard board = QuestTestData.CreateBoard();

        board.Report(QuestGoalType.CapybaraTap);

        Assert.That(board.Get(2).Progress, Is.EqualTo(1));
    }

    [Test]
    public void 직접_탭은_카피바라_탭이다()
    {
        ClickInfo click = new ClickInfo { Damage = 1, ClickType = ClickType.Manual };

        bool hasGoal = QuestGoalMapper.TryFromCapybaraHit(click, out QuestGoalType goalType);

        Assert.That(hasGoal, Is.True);
        Assert.That(goalType, Is.EqualTo(QuestGoalType.CapybaraTap));
    }

    [Test]
    public void 자동_클릭은_보고할_목표_타입이_없다()
    {
        ClickInfo click = new ClickInfo { Damage = 1, ClickType = ClickType.Auto };

        Assert.That(QuestGoalMapper.TryFromCapybaraHit(click, out _), Is.False);
    }

    [Test]
    public void 햄스터_탭을_보고하면_1_오른다()
    {
        QuestBoard board = QuestTestData.CreateBoard();

        board.Report(QuestGoalType.HamsterTap);

        Assert.That(board.Get(3).Progress, Is.EqualTo(1));
    }
}
