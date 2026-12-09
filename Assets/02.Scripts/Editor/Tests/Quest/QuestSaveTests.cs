using System.Collections.Generic;
using NUnit.Framework;

// 10번 태스크: 저장과 불러오기.
public class QuestSaveTests
{
    [Test]
    public void 저장_후_새로_불러오면_같은_값이다()
    {
        FakeQuestRepository repository = new FakeQuestRepository();
        FakeTimeProvider time = new FakeTimeProvider(QuestTestData.NoonUtc);
        QuestBoard board = QuestTestData.CreateBoard(time, repository);
        board.Report(QuestGoalType.CapybaraTap, 10);
        board.TryBeginClaim(new[] { 2 });
        board.CompleteClaim(new[] { 2 });
        board.Report(QuestGoalType.BackgroundTap, 3);
        board.SaveIfDirty();

        QuestBoard loaded = QuestTestData.CreateBoard(time, repository);

        Assert.That(loaded.Get(1).Progress, Is.EqualTo(3));
        Assert.That(loaded.Get(2).State, Is.EqualTo(QuestState.Claimed));
        Assert.That(loaded.Get(5).IsUnlocked, Is.True);
        Assert.That(loaded.Get(4).IsUnlocked, Is.False);
    }

    [Test]
    public void 목표보다_큰_진행도는_목표로_바로잡고_완료로_본다()
    {
        FakeQuestRepository repository = new FakeQuestRepository { Data = CreateSave(new QuestSaveEntry { Id = 1, Progress = 999, State = (int)QuestState.InProgress, IsUnlocked = true }) };

        QuestBoard board = QuestTestData.CreateBoard(repository: repository);

        Assert.That(board.Get(1).Progress, Is.EqualTo(10));
        Assert.That(board.Get(1).State, Is.EqualTo(QuestState.Claimable));
    }

    [Test]
    public void 테이블에_없는_퀘스트_ID의_저장_값은_무시한다()
    {
        FakeQuestRepository repository = new FakeQuestRepository { Data = CreateSave(new QuestSaveEntry { Id = 77, Progress = 3, IsUnlocked = true }) };

        QuestBoard board = QuestTestData.CreateBoard(repository: repository);

        Assert.That(board.Quests.Count, Is.EqualTo(5));
        Assert.That(board.TryGet(77, out _), Is.False);
    }

    [Test]
    public void 저장_값이_없으면_기본_해금_퀘스트만_진행도_0으로_시작한다()
    {
        QuestBoard board = QuestTestData.CreateBoard();

        List<int> unlocked = new List<int>();
        foreach (Quest quest in board.GetUnlockedQuests())
        {
            unlocked.Add(quest.Id);
            Assert.That(quest.Progress, Is.EqualTo(0));
        }

        Assert.That(unlocked, Is.EqualTo(new[] { 1, 2, 3 }));
    }

    private static QuestSaveData CreateSave(params QuestSaveEntry[] entries)
    {
        return new QuestSaveData
        {
            LastResetDayKey = QuestDay.GetDayKey(QuestTestData.NoonUtc, QuestTestData.Offset),
            Quests = new List<QuestSaveEntry>(entries),
        };
    }
}
