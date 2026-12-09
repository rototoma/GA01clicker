using UnityEngine;

// 인게임 이벤트를 구독해서 퀘스트 목표 타입으로 보고한다. 인게임 코드는 퀘스트를 모른다(ADR-2).
// 햄스터 탭은 햄스터 탭 기능이 생기면 여기에 구독을 더한다.
public class QuestProgressReporter : MonoBehaviour
{
    [Header("참조 (비워 두면 씬에서 찾는다)")]
    [SerializeField] private BackgroundTouch _backgroundTouch;
    [SerializeField] private Capybara[] _capybaras;

    private ReportQuestProgressUseCase _reportUseCase;

    private void Awake()
    {
        if (_backgroundTouch == null)
        {
            _backgroundTouch = FindAnyObjectByType<BackgroundTouch>();
        }

        if (_capybaras == null || _capybaras.Length == 0)
        {
            _capybaras = FindObjectsByType<Capybara>(FindObjectsSortMode.None);
        }
    }

    private void OnEnable()
    {
        if (_backgroundTouch != null)
        {
            _backgroundTouch.OnTouched += HandleBackgroundTouched;
        }

        foreach (Capybara capybara in _capybaras)
        {
            if (capybara != null)
            {
                capybara.OnHit += HandleCapybaraHit;
            }
        }
    }

    private void OnDisable()
    {
        if (_backgroundTouch != null)
        {
            _backgroundTouch.OnTouched -= HandleBackgroundTouched;
        }

        foreach (Capybara capybara in _capybaras)
        {
            if (capybara != null)
            {
                capybara.OnHit -= HandleCapybaraHit;
            }
        }
    }

    private void Start()
    {
        _reportUseCase = new ReportQuestProgressUseCase();
    }

    private void HandleBackgroundTouched(Vector3 worldPosition)
    {
        _reportUseCase?.Execute(QuestGoalType.BackgroundTap);
    }

    private void HandleCapybaraHit(ClickInfo clickInfo)
    {
        if (QuestGoalMapper.TryFromCapybaraHit(clickInfo, out QuestGoalType goalType))
        {
            _reportUseCase?.Execute(goalType);
        }
    }
}
