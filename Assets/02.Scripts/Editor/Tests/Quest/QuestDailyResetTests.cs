using System;
using System.Collections.Generic;
using NUnit.Framework;

// 11·13번 태스크: 날짜 계산, 일일 초기화, 강조 연출 판단.
public class QuestDailyResetTests
{
    [Test]
    public void 현지_23시_59분_59초에는_다음_자정까지_1초다()
    {
        DateTime utc = new DateTime(2026, 12, 9, 14, 59, 59, DateTimeKind.Utc);

        TimeSpan remaining = QuestDay.GetTimeUntilNextMidnight(utc, TimeSpan.FromHours(9));

        Assert.That(remaining, Is.EqualTo(TimeSpan.FromSeconds(1)));
    }

    [Test]
    public void 같은_UTC_시각도_시간대가_다르면_날짜_키가_다르다()
    {
        // UTC 2026-12-09 20:00 → +9는 12월 10일, -5는 12월 9일.
        DateTime utc = new DateTime(2026, 12, 9, 20, 0, 0, DateTimeKind.Utc);

        int seoul = QuestDay.GetDayKey(utc, TimeSpan.FromHours(9));
        int newYork = QuestDay.GetDayKey(utc, TimeSpan.FromHours(-5));

        Assert.That(seoul, Is.EqualTo(20261210));
        Assert.That(newYork, Is.EqualTo(20261209));
    }

    [Test]
    public void 연말_23시_59분_59초에서_1초가_지나면_다음_해_1월_1일이다()
    {
        DateTime utc = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc);

        Assert.That(QuestDay.GetDayKey(utc, TimeSpan.Zero), Is.EqualTo(20261231));
        Assert.That(QuestDay.GetDayKey(utc.AddSeconds(1), TimeSpan.Zero), Is.EqualTo(20270101));
    }

    [Test]
    public void 마지막_초기화가_어제면_시작할_때_진행도가_0이고_해금은_유지된다()
    {
        int yesterday = QuestDay.GetDayKey(QuestTestData.NoonUtc.AddDays(-1), QuestTestData.Offset);
        FakeQuestRepository repository = new FakeQuestRepository
        {
            Data = new QuestSaveData
            {
                LastResetDayKey = yesterday,
                Quests = new List<QuestSaveEntry>
                {
                    new QuestSaveEntry { Id = 1, Progress = 10, State = (int)QuestState.Claimed, IsUnlocked = true },
                    new QuestSaveEntry { Id = 2, Progress = 4, State = (int)QuestState.InProgress, IsUnlocked = true },
                    new QuestSaveEntry { Id = 4, Progress = 50, State = (int)QuestState.InProgress, IsUnlocked = true },
                },
            },
        };

        QuestBoard board = QuestTestData.CreateBoard(repository: repository);

        foreach (Quest quest in board.GetUnlockedQuests())
        {
            Assert.That(quest.Progress, Is.EqualTo(0), $"퀘스트 {quest.Id}");
            Assert.That(quest.State, Is.EqualTo(QuestState.InProgress), $"퀘스트 {quest.Id}");
        }

        Assert.That(board.Get(4).IsUnlocked, Is.True);
        Assert.That(board.CurrentDayKey, Is.Not.EqualTo(yesterday));
    }

    [Test]
    public void 받지_않은_완료_퀘스트는_초기화되면_보상_없이_진행_중으로_돌아간다()
    {
        FakeTimeProvider time = new FakeTimeProvider(QuestTestData.NoonUtc);
        QuestBoard board = QuestTestData.CreateBoard(time);
        board.Report(QuestGoalType.BackgroundTap, 10);

        time.UtcNow = time.UtcNow.AddDays(1);
        board.CheckDailyReset();

        Assert.That(board.Get(1).State, Is.EqualTo(QuestState.InProgress));
        Assert.That(board.Get(1).Progress, Is.EqualTo(0));
        Assert.That(board.ClaimableCount, Is.EqualTo(0));
    }

    [Test]
    public void 가짜_시계가_자정을_지나면_초기화_이벤트가_한_번_발생한다()
    {
        // 현지 23:59:58에서 시작한다.
        FakeTimeProvider time = new FakeTimeProvider(new DateTime(2026, 12, 9, 14, 59, 58, DateTimeKind.Utc));
        QuestBoard board = QuestTestData.CreateBoard(time);
        int resetCount = 0;
        board.OnDailyReset += () => resetCount++;

        for (int i = 0; i < 5; i++)
        {
            time.UtcNow = time.UtcNow.AddSeconds(1);
            board.CheckDailyReset();
        }

        Assert.That(resetCount, Is.EqualTo(1));
    }

    [Test]
    public void 짧은_시간_안의_완료_두_번은_강조_연출을_한_번만_재생한다()
    {
        QuestHighlightGate gate = new QuestHighlightGate(0.5f);

        bool first = gate.TryPlay(10f);
        bool second = gate.TryPlay(10.1f);
        bool later = gate.TryPlay(11f);

        Assert.That(first, Is.True);
        Assert.That(second, Is.False);
        Assert.That(later, Is.True);
    }
}
