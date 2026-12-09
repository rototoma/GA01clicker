using System;
using UnityEngine;

// 퀘스트 상태(QuestBoard)를 들고, 매초 날짜를 감시하고, 진행도를 주기적으로 저장한다.
// 다른 UI의 OnEnable보다 먼저 준비되도록 실행 순서를 앞당긴다.
[DefaultExecutionOrder(-100)]
public class QuestManager : SingletonBehaviour<QuestManager>
{
    private const float ResetCheckInterval = 1f;

    [SerializeField] private QuestSpecTableSO _specTable;

    [Header("진행도 저장 주기(초)")]
    [SerializeField] private float _saveInterval = 60f;

    [Header("로컬 보상 수령 서비스 (Play 확인용)")]
    [Tooltip("응답까지 걸리는 시간(초)")]
    [SerializeField, Min(0f)] private float _rewardDelaySeconds;
    [Tooltip("켜면 수령이 항상 실패한다")]
    [SerializeField] private bool _rewardFailMode;

    [Header("로컬 서버 시각 (Play 확인용)")]
    [Tooltip("시작할 때 서버 시각을 이만큼 옮긴다(시간). 앱이 꺼져 있는 동안 날짜가 바뀐 경우를 확인할 때 쓴다.")]
    [SerializeField] private double _startTimeOffsetHours;
    [Tooltip("다음 자정 몇 초 전으로 옮길지")]
    [SerializeField, Min(1)] private int _jumpSecondsBeforeMidnight = 10;
    [Tooltip("체크하면 서버 시각을 다음 자정 N초 전으로 옮기고 다시 꺼진다")]
    [SerializeField] private bool _jumpToBeforeMidnight;

    private QuestBoard _board;
    private LocalServerTimeProvider _timeProvider;
    private IQuestRewardService _rewardService;
    private float _resetCheckTimer;
    private float _saveTimer;

    public QuestBoard Board => _board;
    public IQuestRewardService RewardService => _rewardService;

    public event Action<Quest> OnQuestChanged
    {
        add => _board.OnQuestChanged += value;
        remove => _board.OnQuestChanged -= value;
    }

    public event Action<Quest> OnQuestCompleted
    {
        add => _board.OnQuestCompleted += value;
        remove => _board.OnQuestCompleted -= value;
    }

    public event Action<Quest> OnQuestUnlocked
    {
        add => _board.OnQuestUnlocked += value;
        remove => _board.OnQuestUnlocked -= value;
    }

    public event Action OnDailyReset
    {
        add => _board.OnDailyReset += value;
        remove => _board.OnDailyReset -= value;
    }

    public event Action<int> OnClaimableCountChanged
    {
        add => _board.OnClaimableCountChanged += value;
        remove => _board.OnClaimableCountChanged -= value;
    }

    public event Action<bool> OnClaimPendingChanged
    {
        add => _board.OnClaimPendingChanged += value;
        remove => _board.OnClaimPendingChanged -= value;
    }

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;

        if (_specTable == null)
        {
            throw new InvalidOperationException("QuestManager: QuestSpecTableSO가 연결되어 있지 않습니다.");
        }

        _timeProvider = new LocalServerTimeProvider
        {
            DebugOffset = TimeSpan.FromHours(_startTimeOffsetHours),
        };

        _board = new QuestBoard(_specTable.Specs, new LocalQuestRepository(), _timeProvider, GetUtcOffset, Debug.LogError);
        _rewardService = new LocalQuestRewardService(() => _rewardDelaySeconds, () => _rewardFailMode, _board.GetTodayKey);
        _board.Load();
    }

    // 현지 날짜는 기기의 시간대 설정을 따른다(R25).
    private static TimeSpan GetUtcOffset(DateTime utcNow)
    {
        return TimeZoneInfo.Local.GetUtcOffset(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc));
    }

    private void Update()
    {
        if (_board == null) return;

        if (_jumpToBeforeMidnight)
        {
            _jumpToBeforeMidnight = false;
            JumpToBeforeMidnight();
        }

        _resetCheckTimer += Time.unscaledDeltaTime;
        if (_resetCheckTimer >= ResetCheckInterval)
        {
            _resetCheckTimer = 0f;
            _board.CheckDailyReset();
        }

        _saveTimer += Time.unscaledDeltaTime;
        if (_saveTimer >= _saveInterval)
        {
            _saveTimer = 0f;
            _board.SaveIfDirty();
        }
    }

    private void JumpToBeforeMidnight()
    {
        TimeSpan remaining = _board.GetTimeUntilReset();
        _timeProvider.DebugOffset += remaining - TimeSpan.FromSeconds(_jumpSecondsBeforeMidnight);
        Debug.Log($"QuestManager: 서버 시각을 다음 자정 {_jumpSecondsBeforeMidnight}초 전으로 옮겼습니다. (UTC {_timeProvider.UtcNow:O})");
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            _board?.SaveIfDirty();
        }
    }

    private void OnApplicationQuit()
    {
        _board?.SaveIfDirty();
    }
}
