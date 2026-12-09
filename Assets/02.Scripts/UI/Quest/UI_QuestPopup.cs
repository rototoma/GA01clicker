using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 퀘스트 팝업(R37~R41). 열 때만 정렬하고, 열려 있는 동안은 자리를 유지한 채 표시만 갱신한다.
// 일일 초기화 때는 목록을 새로 그리고, 새로 해금된 퀘스트는 맨 위에 추가한다.
public class UI_QuestPopup : MonoBehaviour
{
    private const string FailMessage = "보상을 받지 못했습니다. 다시 시도해 주세요.";
    private const string DayExpiredMessage = "퀘스트가 초기화되었습니다";

    [Header("참조")]
    [SerializeField] private QuestUIConfigSO _config;
    [SerializeField] private UI_QuestItem _itemPrefab;
    [SerializeField] private RectTransform _content;
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private TextMeshProUGUI _resetText;
    [SerializeField] private Button _claimAllButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private UI_QuestRewardFly _rewardFly;

    [Header("모두 받기 비활성 색")]
    [SerializeField] private Color _claimAllDisabledColor = new Color(0.55f, 0.55f, 0.55f, 1f);

    [Header("안내 문구 표시 시간(초)")]
    [SerializeField] private float _messageDuration = 2f;

    private readonly List<UI_QuestItem> _items = new List<UI_QuestItem>();
    private Image _claimAllImage;
    private Color _claimAllEnabledColor = Color.white;
    private Coroutine _messageRoutine;
    private long _shownSeconds = -1;

    private QuestManager Manager => QuestManager.Instance;

    private void Awake()
    {
        if (_itemPrefab == null || _content == null)
        {
            Debug.LogError($"{nameof(UI_QuestPopup)}: 아이템 프리팹이나 Content가 비어 있습니다.", this);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.AddListener(Close);
        }

        if (_claimAllButton != null)
        {
            _claimAllButton.onClick.AddListener(HandleClaimAllClicked);
            _claimAllImage = _claimAllButton.image;
            if (_claimAllImage != null)
            {
                _claimAllEnabledColor = _claimAllImage.color;
            }
        }
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        HideMessage();
        if (Manager == null || Manager.Board == null) return;

        Manager.OnQuestChanged += HandleQuestChanged;
        Manager.OnQuestUnlocked += HandleQuestUnlocked;
        Manager.OnDailyReset += Rebuild;
        Manager.OnClaimableCountChanged += HandleClaimableCountChanged;
        Manager.OnClaimPendingChanged += HandleClaimPendingChanged;

        Rebuild();
        RefreshTimer(force: true);
    }

    private void OnDisable()
    {
        if (Manager != null && Manager.Board != null)
        {
            Manager.OnQuestChanged -= HandleQuestChanged;
            Manager.OnQuestUnlocked -= HandleQuestUnlocked;
            Manager.OnDailyReset -= Rebuild;
            Manager.OnClaimableCountChanged -= HandleClaimableCountChanged;
            Manager.OnClaimPendingChanged -= HandleClaimPendingChanged;
        }

        StopMessage();
    }

    private void Update()
    {
        RefreshTimer(force: false);
    }

    // 정렬해서 목록을 처음부터 다시 그린다(R39).
    private void Rebuild()
    {
        ClearItems();
        if (_itemPrefab == null || _content == null) return;

        foreach (Quest quest in QuestOrder.Sort(Manager.Board.GetUnlockedQuests()))
        {
            CreateItem(quest);
        }

        if (_scrollRect != null)
        {
            _scrollRect.verticalNormalizedPosition = 1f;
        }

        RefreshButtons();
    }

    private UI_QuestItem CreateItem(Quest quest)
    {
        UI_QuestItem item = Instantiate(_itemPrefab, _content);
        item.Bind(quest, _config);
        item.SetClaimLocked(Manager.Board.IsClaimPending);
        item.OnClaimClicked += HandleItemClaimClicked;
        _items.Add(item);
        return item;
    }

    private void ClearItems()
    {
        foreach (UI_QuestItem item in _items)
        {
            if (item != null)
            {
                item.OnClaimClicked -= HandleItemClaimClicked;
                Destroy(item.gameObject);
            }
        }

        _items.Clear();
    }

    private void HandleQuestChanged(Quest quest)
    {
        UI_QuestItem item = FindItem(quest.Id);
        if (item != null)
        {
            item.Refresh();
        }
    }

    // 열려 있는 동안 해금된 퀘스트는 목록 가장 위에 추가한다(R40).
    private void HandleQuestUnlocked(Quest quest)
    {
        if (_itemPrefab == null || _content == null || FindItem(quest.Id) != null) return;

        UI_QuestItem item = CreateItem(quest);
        item.transform.SetAsFirstSibling();
    }

    private void HandleClaimableCountChanged(int count)
    {
        RefreshButtons();
    }

    private void HandleClaimPendingChanged(bool isPending)
    {
        foreach (UI_QuestItem item in _items)
        {
            item.SetClaimLocked(isPending);
        }

        RefreshButtons();
    }

    // 받을 퀘스트가 없거나 응답을 기다리는 중이면 모두 받기를 회색으로 잠근다(R21, R41).
    private void RefreshButtons()
    {
        if (_claimAllButton == null || Manager == null || Manager.Board == null) return;

        bool canClaimAll = Manager.Board.ClaimableCount > 0 && !Manager.Board.IsClaimPending;
        _claimAllButton.interactable = canClaimAll;
        if (_claimAllImage != null)
        {
            _claimAllImage.color = canClaimAll ? _claimAllEnabledColor : _claimAllDisabledColor;
        }
    }

    // 다음 자정까지 남은 시간을 초가 바뀔 때만 다시 쓴다(R38).
    private void RefreshTimer(bool force)
    {
        if (_resetText == null || Manager == null || Manager.Board == null) return;

        TimeSpan remaining = Manager.Board.GetTimeUntilReset();
        long seconds = (long)Math.Ceiling(remaining.TotalSeconds);
        if (!force && seconds == _shownSeconds) return;

        _shownSeconds = seconds;
        long hours = seconds / 3600;
        long minutes = seconds / 60 % 60;
        long secs = seconds % 60;
        _resetText.SetText($"초기화까지 {hours:00}:{minutes:00}:{secs:00}");
    }

    private async void HandleItemClaimClicked(UI_QuestItem item)
    {
        Vector3 from = item.RewardIconTransform.position;
        try
        {
            QuestClaimResult result = await new ClaimQuestRewardUseCase().ExecuteAsync(item.Quest.Id);
            ShowResult(result, from);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, this);
            ShowResult(new QuestClaimResult(QuestClaimStatus.Failed), from);
        }
    }

    private async void HandleClaimAllClicked()
    {
        Vector3 from = _claimAllButton.transform.position;
        try
        {
            QuestClaimResult result = await new ClaimAllQuestRewardsUseCase().ExecuteAsync();
            ShowResult(result, from);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, this);
            ShowResult(new QuestClaimResult(QuestClaimStatus.Failed), from);
        }
    }

    private void ShowResult(QuestClaimResult result, Vector3 from)
    {
        // 응답을 기다리는 동안 팝업이 닫혔으면 화면에 보여 줄 것이 없다. 보상 지급은 이미 끝났다.
        if (this == null || !isActiveAndEnabled) return;

        switch (result.Status)
        {
            case QuestClaimStatus.Success:
                // 이전 실패 안내가 남아 있으면 지운다.
                StopMessage();
                if (_rewardFly != null)
                {
                    _rewardFly.Play(result.Rewards, from);
                }

                break;
            case QuestClaimStatus.Failed:
                ShowMessage(FailMessage);
                break;
            case QuestClaimStatus.DayExpired:
                ShowMessage(DayExpiredMessage);
                break;
        }
    }

    private UI_QuestItem FindItem(int questId)
    {
        foreach (UI_QuestItem item in _items)
        {
            if (item != null && item.Quest != null && item.Quest.Id == questId) return item;
        }

        return null;
    }

    private void ShowMessage(string message)
    {
        if (_messageText == null)
        {
            Debug.LogWarning($"{nameof(UI_QuestPopup)}: {message}", this);
            return;
        }

        if (_messageRoutine != null)
        {
            StopCoroutine(_messageRoutine);
        }

        _messageRoutine = StartCoroutine(MessageRoutine(message));
    }

    private IEnumerator MessageRoutine(string message)
    {
        _messageText.SetText(message);
        _messageText.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(_messageDuration);
        HideMessage();
        _messageRoutine = null;
    }

    private void StopMessage()
    {
        if (_messageRoutine != null)
        {
            StopCoroutine(_messageRoutine);
            _messageRoutine = null;
        }

        HideMessage();
    }

    private void HideMessage()
    {
        if (_messageText != null)
        {
            _messageText.gameObject.SetActive(false);
        }
    }
}
