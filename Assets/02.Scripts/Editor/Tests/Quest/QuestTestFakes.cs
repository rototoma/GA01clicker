using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// 퀘스트 테스트에서 쓰는 가짜 객체와 기본 테이블.
public static class QuestTestData
{
    // 스펙의 초기 퀘스트 목록 5개.
    public static List<QuestSpec> CreateInitialSpecs()
    {
        return new List<QuestSpec>
        {
            new QuestSpec(1, QuestGoalType.BackgroundTap, 10, CurrencyType.Gem, 10),
            new QuestSpec(2, QuestGoalType.CapybaraTap, 10, CurrencyType.SunflowerSeed, 200),
            new QuestSpec(3, QuestGoalType.HamsterTap, 5, CurrencyType.SunflowerSeed, 200),
            new QuestSpec(4, QuestGoalType.BackgroundTap, 100, CurrencyType.Gem, 20, QuestUnlockType.PrerequisiteClaimed, 1),
            new QuestSpec(5, QuestGoalType.CapybaraTap, 100, CurrencyType.Gem, 20, QuestUnlockType.PrerequisiteClaimed, 2),
        };
    }

    // 현지 시간대 +9에서 2026-12-09 12:00:00.
    public static readonly DateTime NoonUtc = new DateTime(2026, 12, 9, 3, 0, 0, DateTimeKind.Utc);
    public static readonly TimeSpan Offset = TimeSpan.FromHours(9);

    public static QuestBoard CreateBoard(FakeTimeProvider time = null, FakeQuestRepository repository = null,
        List<QuestSpec> specs = null)
    {
        QuestBoard board = new QuestBoard(specs ?? CreateInitialSpecs(), repository ?? new FakeQuestRepository(),
            time ?? new FakeTimeProvider(NoonUtc), _ => Offset);
        board.Load();
        return board;
    }

    public static Quest Get(this QuestBoard board, int id)
    {
        board.TryGet(id, out Quest quest);
        return quest;
    }
}

public class FakeTimeProvider : IServerTimeProvider
{
    public DateTime UtcNow { get; set; }

    public FakeTimeProvider(DateTime utcNow)
    {
        UtcNow = utcNow;
    }
}

public class FakeQuestRepository : IQuestRepository
{
    public QuestSaveData Data;
    public int SaveCount;

    public QuestSaveData Load()
    {
        return Data;
    }

    public void Save(QuestSaveData data)
    {
        Data = data;
        SaveCount++;
    }
}

public class FakeRewardService : IQuestRewardService
{
    public QuestRewardResponse Response = QuestRewardResponse.Success;
    // 켜 두면 응답을 바로 주지 않고 Respond()를 부를 때까지 기다린다.
    public bool HoldResponse;
    public int CallCount;
    public int LastDayKey;
    public List<int> LastQuestIds;

    private TaskCompletionSource<QuestRewardResponse> _pending;

    public Task<QuestRewardResponse> ClaimAsync(IReadOnlyList<int> questIds, int dayKey)
    {
        CallCount++;
        LastDayKey = dayKey;
        LastQuestIds = new List<int>(questIds);
        if (!HoldResponse) return Task.FromResult(Response);

        _pending = new TaskCompletionSource<QuestRewardResponse>();
        return _pending.Task;
    }

    public void Respond()
    {
        _pending.SetResult(Response);
    }
}

public class FakeWallet : IRewardWallet
{
    private readonly Dictionary<CurrencyType, double> _balances = new Dictionary<CurrencyType, double>();

    public double Get(CurrencyType type)
    {
        return _balances.TryGetValue(type, out double amount) ? amount : 0;
    }

    public void Add(Currency currency)
    {
        _balances[currency.Type] = Get(currency.Type) + currency.Amount;
    }
}
