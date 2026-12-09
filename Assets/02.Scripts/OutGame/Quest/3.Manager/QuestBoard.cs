using System;
using System.Collections.Generic;

// 게임 중 유지되는 퀘스트 상태를 들고 이벤트를 낸다. Unity 없이 돌아가서 테스트로 확인할 수 있다.
// QuestManager가 하나를 만들어 들고, Unity 생명주기(매초 감시, 주기 저장)를 맡는다.
public class QuestBoard : IQuestClaimLookup
{
    private readonly List<Quest> _quests = new List<Quest>();
    private readonly Dictionary<int, Quest> _questsById = new Dictionary<int, Quest>();
    private readonly IQuestRepository _repository;
    private readonly IServerTimeProvider _timeProvider;
    private readonly Func<DateTime, TimeSpan> _getUtcOffset;
    private readonly Action<string> _logError;

    private int _lastResetDayKey;
    private int _claimableCount;

    // 진행도·상태가 바뀐 퀘스트.
    public event Action<Quest> OnQuestChanged;
    // 진행 중이던 퀘스트가 목표에 도달한 순간.
    public event Action<Quest> OnQuestCompleted;
    // 새로 해금된 퀘스트.
    public event Action<Quest> OnQuestUnlocked;
    public event Action OnDailyReset;
    // 바뀐 수령 가능 퀘스트 수.
    public event Action<int> OnClaimableCountChanged;
    // 수령 응답을 기다리는 중인지가 바뀌었다.
    public event Action<bool> OnClaimPendingChanged;

    // 테이블 순서의 모든 퀘스트(잠긴 퀘스트 포함).
    public IReadOnlyList<Quest> Quests => _quests;
    public int ClaimableCount => _claimableCount;
    public bool IsClaimPending { get; private set; }
    public bool IsDirty { get; private set; }

    // 지금 퀘스트 진행이 속한 날짜(마지막 초기화 날짜).
    public int CurrentDayKey => _lastResetDayKey;

    public QuestBoard(IReadOnlyList<QuestSpec> specs, IQuestRepository repository, IServerTimeProvider timeProvider,
        Func<DateTime, TimeSpan> getUtcOffset, Action<string> logError = null)
    {
        IReadOnlyList<string> errors = QuestSpecValidator.Validate(specs);
        if (errors.Count > 0)
        {
            throw new InvalidOperationException($"퀘스트 테이블이 올바르지 않습니다.\n- {string.Join("\n- ", errors)}");
        }

        _repository = repository;
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _getUtcOffset = getUtcOffset ?? (_ => TimeSpan.Zero);
        _logError = logError ?? (_ => { });

        for (int i = 0; i < specs.Count; i++)
        {
            Quest quest = new Quest(specs[i], i);
            _quests.Add(quest);
            _questsById.Add(quest.Id, quest);
        }
    }

    public bool IsClaimed(int questId)
    {
        return _questsById.TryGetValue(questId, out Quest quest) && quest.State == QuestState.Claimed;
    }

    public bool TryGet(int questId, out Quest quest)
    {
        return _questsById.TryGetValue(questId, out quest);
    }

    public IEnumerable<Quest> GetUnlockedQuests()
    {
        foreach (Quest quest in _quests)
        {
            if (quest.IsUnlocked)
            {
                yield return quest;
            }
        }
    }

    public List<int> GetClaimableIds()
    {
        List<int> ids = new List<int>();
        foreach (Quest quest in _quests)
        {
            if (quest.IsClaimable)
            {
                ids.Add(quest.Id);
            }
        }

        return ids;
    }

    public int GetTodayKey()
    {
        DateTime utcNow = _timeProvider.UtcNow;
        return QuestDay.GetDayKey(utcNow, _getUtcOffset(utcNow));
    }

    public TimeSpan GetTimeUntilReset()
    {
        DateTime utcNow = _timeProvider.UtcNow;
        return QuestDay.GetTimeUntilNextMidnight(utcNow, _getUtcOffset(utcNow));
    }

    // 저장 값을 불러온다. 저장 값이 없으면 기본 해금 퀘스트만 진행도 0으로 시작한다.
    // 날짜가 바뀌었으면 초기화한다. 이벤트는 내지 않는다(화면이 아직 없다).
    public void Load()
    {
        QuestSaveData data = _repository?.Load();
        int today = GetTodayKey();
        bool needsSave = data == null;

        if (data == null)
        {
            _lastResetDayKey = today;
        }
        else
        {
            _lastResetDayKey = data.LastResetDayKey;
            RestoreEntries(data);
        }

        // 기본 해금 퀘스트와, 저장 이후 조건을 만족하게 된 퀘스트를 해금한다.
        needsSave |= UnlockMetQuests(raiseEvents: false);

        if (_lastResetDayKey != today)
        {
            ResetQuests(today);
            needsSave = true;
        }

        _claimableCount = CountClaimable();
        IsDirty = false;
        if (needsSave)
        {
            SaveNow();
        }
    }

    private void RestoreEntries(QuestSaveData data)
    {
        HashSet<int> restored = new HashSet<int>();
        foreach (QuestSaveEntry entry in data.Quests)
        {
            if (entry == null) continue;

            if (!_questsById.TryGetValue(entry.Id, out Quest quest))
            {
                _logError($"QuestBoard: 테이블에 없는 퀘스트 ID {entry.Id}의 저장 값은 무시합니다.");
                continue;
            }

            if (!restored.Add(entry.Id))
            {
                _logError($"QuestBoard: 퀘스트 ID {entry.Id}의 저장 값이 겹쳐 처음 값만 씁니다.");
                continue;
            }

            if (quest.Restore(entry.Progress, (QuestState)entry.State, entry.IsUnlocked))
            {
                _logError($"QuestBoard: 퀘스트 {entry.Id}의 저장 값이 올바르지 않아 바로잡았습니다. (progress: {entry.Progress}, state: {entry.State})");
            }
        }
    }

    // 해금된 & 진행 중인 같은 타입 퀘스트 모두에 더한다(R9, R13).
    public void Report(QuestGoalType goalType, long amount = 1)
    {
        if (amount <= 0) return;

        foreach (Quest quest in _quests)
        {
            if (quest.GoalType != goalType) continue;

            QuestState before = quest.State;
            if (!quest.AddProgress(amount)) continue;

            IsDirty = true;
            OnQuestChanged?.Invoke(quest);
            if (before == QuestState.InProgress && quest.State == QuestState.Claimable)
            {
                OnQuestCompleted?.Invoke(quest);
            }
        }

        UpdateClaimableCount();
    }

    // 날짜가 바뀌었으면 즉시 초기화한다(R27~R29). 초기화했으면 true.
    public bool CheckDailyReset()
    {
        int today = GetTodayKey();
        if (today == _lastResetDayKey) return false;

        ResetQuests(today);
        SaveNow();
        OnDailyReset?.Invoke();
        UpdateClaimableCount();
        return true;
    }

    private void ResetQuests(int today)
    {
        // 받지 않은 보상은 그대로 사라진다(R28). 해금 상태는 유지한다(R17).
        foreach (Quest quest in _quests)
        {
            if (quest.IsUnlocked)
            {
                quest.ResetDaily();
            }
        }

        _lastResetDayKey = today;
    }

    // 수령 요청을 시작한다. 이미 응답을 기다리는 중이거나(R21) 수령 가능하지 않은 퀘스트가 있으면 false.
    public bool TryBeginClaim(IReadOnlyList<int> questIds)
    {
        if (IsClaimPending || questIds == null || questIds.Count == 0) return false;

        foreach (int id in questIds)
        {
            if (!_questsById.TryGetValue(id, out Quest quest) || !quest.IsClaimable) return false;
        }

        SetClaimPending(true);
        return true;
    }

    // 서버가 수령을 확인했다. 수령 완료로 바꾸고, 해금을 다시 검사하고, 즉시 저장한다.
    // 돌려주는 목록은 실제로 수령 완료로 바뀐 퀘스트이다.
    public List<Quest> CompleteClaim(IReadOnlyList<int> questIds)
    {
        List<Quest> claimed = new List<Quest>();
        foreach (int id in questIds)
        {
            if (_questsById.TryGetValue(id, out Quest quest) && quest.MarkClaimed())
            {
                claimed.Add(quest);
                OnQuestChanged?.Invoke(quest);
            }
        }

        UnlockMetQuests(raiseEvents: true);
        SaveNow();
        SetClaimPending(false);
        UpdateClaimableCount();
        return claimed;
    }

    // 수령이 실패했다. 상태는 수령 가능 그대로 두고 대기만 푼다(R24).
    public void CancelClaim()
    {
        SetClaimPending(false);
    }

    // 잠긴 퀘스트 중 조건을 만족한 퀘스트를 해금한다. 한 번 해금되면 다시 잠그지 않는다(R17).
    // 해금이 연쇄될 수 있어 더 바뀌지 않을 때까지 반복한다. 하나라도 해금했으면 true.
    private bool UnlockMetQuests(bool raiseEvents)
    {
        bool anyUnlocked = false;
        bool changed = true;
        while (changed)
        {
            changed = false;
            foreach (Quest quest in _quests)
            {
                if (quest.IsUnlocked || !quest.UnlockCondition.IsMet(this)) continue;

                quest.Unlock();
                changed = true;
                anyUnlocked = true;
                if (raiseEvents)
                {
                    OnQuestUnlocked?.Invoke(quest);
                }
            }
        }

        return anyUnlocked;
    }

    private void SetClaimPending(bool isPending)
    {
        if (IsClaimPending == isPending) return;

        IsClaimPending = isPending;
        OnClaimPendingChanged?.Invoke(isPending);
    }

    private void UpdateClaimableCount()
    {
        int count = CountClaimable();
        if (count == _claimableCount) return;

        _claimableCount = count;
        OnClaimableCountChanged?.Invoke(count);
    }

    private int CountClaimable()
    {
        int count = 0;
        foreach (Quest quest in _quests)
        {
            if (quest.IsClaimable)
            {
                count++;
            }
        }

        return count;
    }

    public void SaveIfDirty()
    {
        if (IsDirty)
        {
            SaveNow();
        }
    }

    public void SaveNow()
    {
        IsDirty = false;
        if (_repository == null) return;

        QuestSaveData data = new QuestSaveData { LastResetDayKey = _lastResetDayKey };
        foreach (Quest quest in _quests)
        {
            data.Quests.Add(new QuestSaveEntry
            {
                Id = quest.Id,
                Progress = quest.Progress,
                State = (int)quest.State,
                IsUnlocked = quest.IsUnlocked,
            });
        }

        _repository.Save(data);
    }
}
