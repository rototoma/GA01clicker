using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 퀘스트 한 줄의 UI(R42~R46). 받기 버튼을 누르면 팝업에 알리고, 수령 흐름은 팝업이 진행한다.
public class UI_QuestItem : MonoBehaviour
{
    private const string InProgressLabel = "진행 중";
    private const string ClaimLabel = "받기";
    private const string ClaimedLabel = "완료";

    // 상태별 스프라이트. 비워 둔 칸은 프리팹의 스프라이트를 그대로 쓴다.
    [Serializable]
    private struct StateStyle
    {
        [SerializeField] private Sprite _rowBackground;
        [SerializeField] private Sprite _iconFrame;
        [SerializeField] private Sprite _progressBackground;
        [SerializeField] private Sprite _progressFill;
        [SerializeField] private Sprite _button;

        public Sprite RowBackground => _rowBackground;
        public Sprite IconFrame => _iconFrame;
        public Sprite ProgressBackground => _progressBackground;
        public Sprite ProgressFill => _progressFill;
        public Sprite Button => _button;
    }

    [Header("참조")]
    [SerializeField] private Image _rowBackground;
    [SerializeField] private Image _iconFrame;
    [SerializeField] private Image _goalIcon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Slider _progressBar;
    [SerializeField] private Image _progressBackground;
    [SerializeField] private Image _progressFill;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private Image _rewardIcon;
    [SerializeField] private TextMeshProUGUI _rewardText;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _claimLabel;

    [Header("상태별 모양")]
    [SerializeField] private StateStyle _inProgressStyle = new StateStyle();
    [SerializeField] private StateStyle _claimableStyle = new StateStyle();
    [SerializeField] private StateStyle _claimedStyle = new StateStyle();

    [Header("수령 완료 시 아이템 전체 투명도")]
    [SerializeField, Range(0f, 1f)] private float _claimedAlpha = 0.55f;

    private CanvasGroup _canvasGroup;
    private QuestUIConfigSO _config;
    private bool _isClaimLocked;

    public Quest Quest { get; private set; }

    // 보상 연출이 시작할 위치.
    public Transform RewardIconTransform => _rewardIcon != null ? _rewardIcon.transform : transform;

    public event Action<UI_QuestItem> OnClaimClicked;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
        {
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        if (_claimButton == null || _nameText == null || _progressText == null)
        {
            Debug.LogError($"{nameof(UI_QuestItem)}: 필수 참조(받기 버튼, 이름, 진행도 텍스트)가 비어 있습니다.", this);
            return;
        }

        _claimButton.onClick.AddListener(HandleClaimClicked);
    }

    public void Bind(Quest quest, QuestUIConfigSO config)
    {
        Quest = quest;
        _config = config;

        if (_config != null)
        {
            SetSprite(_goalIcon, _config.GetGoalIcon(quest.GoalType));
            SetSprite(_rewardIcon, _config.GetCurrencyIcon(quest.Reward.Type));
            SetText(_nameText, _config.GetQuestName(quest.GoalType, quest.GoalAmount));
        }

        SetText(_rewardText, $"+{quest.Reward.ToFormattedString()}");
        Refresh();
    }

    // 응답을 기다리는 동안 받기 버튼을 잠근다(R21).
    public void SetClaimLocked(bool isLocked)
    {
        _isClaimLocked = isLocked;
        RefreshButton();
    }

    public void Refresh()
    {
        if (Quest == null) return;

        SetText(_progressText, $"{((double)Quest.Progress).ToFormattedString()} / {((double)Quest.GoalAmount).ToFormattedString()}");
        if (_progressBar != null)
        {
            _progressBar.interactable = false;
            _progressBar.minValue = 0f;
            _progressBar.maxValue = 1f;
            _progressBar.value = (float)((double)Quest.Progress / Quest.GoalAmount);
        }

        StateStyle style = GetStyle(Quest.State);
        SetSprite(_rowBackground, style.RowBackground);
        SetSprite(_iconFrame, style.IconFrame);
        SetSprite(_progressBackground, style.ProgressBackground);
        SetSprite(_progressFill, style.ProgressFill);
        SetSprite(_claimButton != null ? _claimButton.image : null, style.Button);

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = Quest.State == QuestState.Claimed ? _claimedAlpha : 1f;
        }

        RefreshButton();
    }

    private void RefreshButton()
    {
        if (Quest == null || _claimButton == null) return;

        _claimButton.interactable = Quest.State == QuestState.Claimable && !_isClaimLocked;
        SetText(_claimLabel, GetLabel(Quest.State));
    }

    private StateStyle GetStyle(QuestState state)
    {
        switch (state)
        {
            case QuestState.Claimable:
                return _claimableStyle;
            case QuestState.Claimed:
                return _claimedStyle;
            default:
                return _inProgressStyle;
        }
    }

    private static string GetLabel(QuestState state)
    {
        switch (state)
        {
            case QuestState.Claimable:
                return ClaimLabel;
            case QuestState.Claimed:
                return ClaimedLabel;
            default:
                return InProgressLabel;
        }
    }

    private void HandleClaimClicked()
    {
        if (Quest == null || Quest.State != QuestState.Claimable || _isClaimLocked) return;

        OnClaimClicked?.Invoke(this);
    }

    private static void SetSprite(Image image, Sprite sprite)
    {
        if (image != null && sprite != null)
        {
            image.sprite = sprite;
        }
    }

    private static void SetText(TextMeshProUGUI text, string value)
    {
        if (text != null)
        {
            text.SetText(value);
        }
    }
}
