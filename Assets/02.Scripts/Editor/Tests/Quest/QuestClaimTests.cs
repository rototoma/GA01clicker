using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

// 5·6·8·9·12번 태스크: 수령, 해금, 모두 받기, 실패, 날짜 지남.
public class QuestClaimTests
{
    private SynchronizationContext _savedContext;
    private QuestBoard _board;
    private FakeTimeProvider _time;
    private FakeRewardService _service;
    private FakeWallet _wallet;

    [SetUp]
    public void SetUp()
    {
        // 응답이 오면 이어지는 코드를 그 자리에서 바로 실행하도록 Unity 동기화 컨텍스트를 잠시 뺀다.
        _savedContext = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(null);

        _time = new FakeTimeProvider(QuestTestData.NoonUtc);
        _board = QuestTestData.CreateBoard(_time);
        _service = new FakeRewardService();
        _wallet = new FakeWallet();
    }

    [TearDown]
    public void TearDown()
    {
        SynchronizationContext.SetSynchronizationContext(_savedContext);
    }

    private ClaimQuestRewardUseCase CreateClaim()
    {
        return new ClaimQuestRewardUseCase(_board, _service, _wallet);
    }

    private ClaimAllQuestRewardsUseCase CreateClaimAll()
    {
        return new ClaimAllQuestRewardsUseCase(_board, _service, _wallet);
    }

    private static QuestClaimResult Run(Task<QuestClaimResult> task)
    {
        Assert.That(task.IsCompleted, Is.True, "가짜 서비스가 바로 응답했는데 수령이 끝나지 않았습니다.");
        return task.Result;
    }

    [Test]
    public void 완료_퀘스트를_수령하면_수령_완료이고_보상만큼_재화가_는다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);

        QuestClaimResult result = Run(CreateClaim().ExecuteAsync(1));

        Assert.That(result.Status, Is.EqualTo(QuestClaimStatus.Success));
        Assert.That(_board.Get(1).State, Is.EqualTo(QuestState.Claimed));
        Assert.That(_wallet.Get(CurrencyType.Gem), Is.EqualTo(10));
    }

    [Test]
    public void 진행_중_퀘스트를_수령하면_서비스에_요청하지_않고_실패한다()
    {
        QuestClaimResult result = Run(CreateClaim().ExecuteAsync(1));

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(_service.CallCount, Is.EqualTo(0));
    }

    [Test]
    public void 응답을_기다리는_퀘스트를_다시_수령하면_거부되고_보상은_한_번만_지급된다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);
        _service.HoldResponse = true;

        Task<QuestClaimResult> first = CreateClaim().ExecuteAsync(1);
        QuestClaimResult second = Run(CreateClaim().ExecuteAsync(1));
        _service.Respond();

        Assert.That(second.Status, Is.EqualTo(QuestClaimStatus.Busy));
        Assert.That(Run(first).Status, Is.EqualTo(QuestClaimStatus.Success));
        Assert.That(_service.CallCount, Is.EqualTo(1));
        Assert.That(_wallet.Get(CurrencyType.Gem), Is.EqualTo(10));
    }

    [Test]
    public void 다른_수령_응답을_기다리는_중이면_다른_완료_퀘스트도_거부된다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);
        _board.Report(QuestGoalType.CapybaraTap, 10);
        _service.HoldResponse = true;

        CreateClaim().ExecuteAsync(1);
        QuestClaimResult other = Run(CreateClaim().ExecuteAsync(2));

        Assert.That(other.Status, Is.EqualTo(QuestClaimStatus.Busy));
        Assert.That(_service.CallCount, Is.EqualTo(1));
    }

    [Test]
    public void 수령_완료_퀘스트는_진행도를_더해도_바뀌지_않는다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);
        Run(CreateClaim().ExecuteAsync(1));

        _board.Report(QuestGoalType.BackgroundTap);

        Assert.That(_board.Get(1).Progress, Is.EqualTo(10));
        Assert.That(_board.Get(1).State, Is.EqualTo(QuestState.Claimed));
    }

    [Test]
    public void 선행_퀘스트를_수령하면_다음_퀘스트가_진행도_0으로_해금된다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);

        Run(CreateClaim().ExecuteAsync(1));

        Quest fourth = _board.Get(4);
        Assert.That(fourth.IsUnlocked, Is.True);
        Assert.That(fourth.Progress, Is.EqualTo(0));
        Assert.That(fourth.State, Is.EqualTo(QuestState.InProgress));
    }

    [Test]
    public void 방금_해금된_퀘스트는_배경_탭으로_오르고_수령_완료_퀘스트는_그대로다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);
        Run(CreateClaim().ExecuteAsync(1));

        _board.Report(QuestGoalType.BackgroundTap);

        Assert.That(_board.Get(1).Progress, Is.EqualTo(10));
        Assert.That(_board.Get(4).Progress, Is.EqualTo(1));
    }

    [Test]
    public void 이미_해금된_퀘스트는_다시_검사해도_해금_이벤트가_없다()
    {
        List<int> unlocked = new List<int>();
        _board.OnQuestUnlocked += quest => unlocked.Add(quest.Id);
        _board.Report(QuestGoalType.BackgroundTap, 10);
        _board.Report(QuestGoalType.CapybaraTap, 10);

        Run(CreateClaim().ExecuteAsync(1));
        Run(CreateClaim().ExecuteAsync(2));

        Assert.That(unlocked, Is.EqualTo(new[] { 4, 5 }));
    }

    [Test]
    public void 수령_가능_퀘스트가_없으면_모두_받기는_요청하지_않는다()
    {
        QuestClaimResult result = Run(CreateClaimAll().ExecuteAsync());

        Assert.That(result.Status, Is.EqualTo(QuestClaimStatus.NotClaimable));
        Assert.That(_service.CallCount, Is.EqualTo(0));
    }

    [Test]
    public void 모두_받기가_성공하면_셋_다_수령_완료이고_재화별로_합친다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);
        _board.Report(QuestGoalType.CapybaraTap, 10);
        _board.Report(QuestGoalType.HamsterTap, 5);

        QuestClaimResult result = Run(CreateClaimAll().ExecuteAsync());

        Assert.That(_service.CallCount, Is.EqualTo(1));
        Assert.That(_board.Get(1).State, Is.EqualTo(QuestState.Claimed));
        Assert.That(_board.Get(2).State, Is.EqualTo(QuestState.Claimed));
        Assert.That(_board.Get(3).State, Is.EqualTo(QuestState.Claimed));
        Assert.That(result.Rewards, Is.EquivalentTo(new[]
        {
            new Currency(CurrencyType.Gem, 10),
            new Currency(CurrencyType.SunflowerSeed, 400),
        }));
        Assert.That(_wallet.Get(CurrencyType.SunflowerSeed), Is.EqualTo(400));
    }

    [Test]
    public void 모두_받기가_실패하면_전부_수령_가능_그대로이고_재화는_그대로다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);
        _board.Report(QuestGoalType.CapybaraTap, 10);
        _service.Response = QuestRewardResponse.Failed;

        QuestClaimResult result = Run(CreateClaimAll().ExecuteAsync());

        Assert.That(result.Status, Is.EqualTo(QuestClaimStatus.Failed));
        Assert.That(_board.Get(1).State, Is.EqualTo(QuestState.Claimable));
        Assert.That(_board.Get(2).State, Is.EqualTo(QuestState.Claimable));
        Assert.That(_wallet.Get(CurrencyType.Gem), Is.EqualTo(0));
        Assert.That(_wallet.Get(CurrencyType.SunflowerSeed), Is.EqualTo(0));
    }

    [Test]
    public void 수령이_실패하면_수령_가능으로_돌아오고_재화는_그대로다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);
        _service.Response = QuestRewardResponse.Failed;

        QuestClaimResult result = Run(CreateClaim().ExecuteAsync(1));

        Assert.That(result.Status, Is.EqualTo(QuestClaimStatus.Failed));
        Assert.That(_board.Get(1).State, Is.EqualTo(QuestState.Claimable));
        Assert.That(_board.IsClaimPending, Is.False);
        Assert.That(_wallet.Get(CurrencyType.Gem), Is.EqualTo(0));
    }

    [Test]
    public void 한_번_실패한_퀘스트도_다시_수령하면_수령_완료가_된다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);
        _service.Response = QuestRewardResponse.Failed;
        Run(CreateClaim().ExecuteAsync(1));

        _service.Response = QuestRewardResponse.Success;
        QuestClaimResult result = Run(CreateClaim().ExecuteAsync(1));

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(_board.Get(1).State, Is.EqualTo(QuestState.Claimed));
    }

    [Test]
    public void 어제_날짜_키로_보낸_요청이_오늘_판정되면_날짜_지남이고_재화는_그대로다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);
        LocalQuestRewardService service = new LocalQuestRewardService(() => 0f, () => false, _board.GetTodayKey);
        ClaimQuestRewardUseCase claim = new ClaimQuestRewardUseCase(_board, new DelayedService(service, () => _time.UtcNow = _time.UtcNow.AddDays(1)), _wallet);

        QuestClaimResult result = Run(claim.ExecuteAsync(1));

        Assert.That(result.Status, Is.EqualTo(QuestClaimStatus.DayExpired));
        Assert.That(_wallet.Get(CurrencyType.Gem), Is.EqualTo(0));
        Assert.That(_board.Get(1).State, Is.EqualTo(QuestState.InProgress), "날짜가 지났으면 퀘스트가 초기화되어 있어야 합니다.");
    }

    [Test]
    public void 자정_전_날짜_키로_보낸_요청이_자정_전에_응답되면_성공한다()
    {
        _board.Report(QuestGoalType.BackgroundTap, 10);
        LocalQuestRewardService service = new LocalQuestRewardService(() => 0f, () => false, _board.GetTodayKey);
        ClaimQuestRewardUseCase claim = new ClaimQuestRewardUseCase(_board, service, _wallet);

        QuestClaimResult result = Run(claim.ExecuteAsync(1));

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(_wallet.Get(CurrencyType.Gem), Is.EqualTo(10));
    }

    // 서버 판정 전에 시간이 흐르는 상황(요청 → 자정 → 판정)을 재현한다.
    private class DelayedService : IQuestRewardService
    {
        private readonly IQuestRewardService _inner;
        private readonly System.Action _beforeJudge;

        public DelayedService(IQuestRewardService inner, System.Action beforeJudge)
        {
            _inner = inner;
            _beforeJudge = beforeJudge;
        }

        public Task<QuestRewardResponse> ClaimAsync(IReadOnlyList<int> questIds, int dayKey)
        {
            _beforeJudge();
            return _inner.ClaimAsync(questIds, dayKey);
        }
    }
}
