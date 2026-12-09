using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// HUD 퀘스트 버튼. 누르면 팝업을 열고(R32), 받을 퀘스트가 있으면 RedDot을 켠다(R33, R34).
// 퀘스트가 완료되는 순간 버튼이 통통 커졌다 돌아오는 연출을 한 번 재생한다(R35, R36).
public class UI_QuestButton : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _redDot;
    [SerializeField] private UI_QuestPopup _popup;

    [Header("완료 강조 연출 (DOPunchScale)")]
    [SerializeField] private float _punchScale = 0.25f;
    [SerializeField] private float _punchDuration = 0.45f;
    [SerializeField] private int _punchVibrato = 6;

    private QuestHighlightGate _highlightGate;
    private Vector3 _baseScale;

    private void Awake()
    {
        _baseScale = transform.localScale;
        _highlightGate = new QuestHighlightGate(_punchDuration);

        if (_button == null || _popup == null)
        {
            Debug.LogError($"{nameof(UI_QuestButton)}: 버튼이나 팝업 참조가 비어 있습니다.", this);
            return;
        }

        _button.onClick.AddListener(_popup.Open);
    }

    private void OnEnable()
    {
        QuestManager manager = QuestManager.Instance;
        if (manager == null || manager.Board == null) return;

        manager.OnClaimableCountChanged += RefreshRedDot;
        manager.OnQuestCompleted += HandleQuestCompleted;
        RefreshRedDot(manager.Board.ClaimableCount);
    }

    private void OnDisable()
    {
        QuestManager manager = QuestManager.Instance;
        if (manager != null && manager.Board != null)
        {
            manager.OnClaimableCountChanged -= RefreshRedDot;
            manager.OnQuestCompleted -= HandleQuestCompleted;
        }

        transform.DOKill();
        transform.localScale = _baseScale;
    }

    private void RefreshRedDot(int claimableCount)
    {
        if (_redDot != null)
        {
            _redDot.SetActive(claimableCount > 0);
        }
    }

    private void HandleQuestCompleted(Quest quest)
    {
        if (!_highlightGate.TryPlay(Time.unscaledTime)) return;

        // 이전 연출을 끊고 기준 크기로 되돌린 뒤 시작한다. 크기만 바꾸므로 터치를 막지 않는다.
        transform.DOKill();
        transform.localScale = _baseScale;
        transform.DOPunchScale(_baseScale * _punchScale, _punchDuration, _punchVibrato)
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}
