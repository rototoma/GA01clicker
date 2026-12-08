using DG.Tweening;
using UnityEngine;
using UnityEngine.Pool;

// 배경을 터치한 위치에 해바라기씨 아이콘을 띄워 위로 떠오르며 사라지게 한다. 같은 오브젝트의 BackgroundTouch를 구독한다.
[RequireComponent(typeof(BackgroundTouch))]
public class SeedEffectSpawner : MonoBehaviour
{
    [Header("참조 (필수)")]
    [SerializeField] private SpriteRenderer _seedPrefab;

    [Header("연출 (DOTween)")]
    [SerializeField] private float _duration = 0.7f;
    [SerializeField] private float _riseDistance = 1f;

    [Header("렌더링")]
    [SerializeField] private int _sortingOrder = 100;

    private BackgroundTouch _touch;
    private ObjectPool<SpriteRenderer> _pool;

    private void Awake()
    {
        _touch = GetComponent<BackgroundTouch>();

        // 필수 참조가 비었으면 알린다.
        if (_seedPrefab == null)
        {
            Debug.LogError($"{nameof(SeedEffectSpawner)}: _seedPrefab이 비어 있습니다. 해바라기씨 프리팹을 연결하세요.", this);
            return;
        }

        _pool = new ObjectPool<SpriteRenderer>(
            CreateIcon,
            icon => icon.gameObject.SetActive(true),
            icon => icon.gameObject.SetActive(false),
            icon => Destroy(icon.gameObject));
    }

    private void OnEnable()
    {
        _touch.OnTouched += Spawn;
    }

    private void OnDisable()
    {
        _touch.OnTouched -= Spawn;
    }

    private SpriteRenderer CreateIcon()
    {
        SpriteRenderer icon = Instantiate(_seedPrefab);
        icon.sortingOrder = _sortingOrder;
        return icon;
    }

    private void Spawn(Vector3 worldPosition)
    {
        if (_pool == null) return;

        SpriteRenderer icon = _pool.Get();
        icon.transform.position = worldPosition;

        // 풀에서 꺼낸 아이콘은 이전 연출의 투명도가 남아 있으므로 되돌린다.
        Color color = icon.color;
        color.a = 1f;
        icon.color = color;

        // 위로 올라가며 투명해진 뒤 풀로 돌려보낸다.
        Sequence sequence = DOTween.Sequence();
        sequence.Join(icon.transform.DOMoveY(worldPosition.y + _riseDistance, _duration).SetEase(Ease.OutQuad));
        sequence.Join(icon.DOFade(0f, _duration).SetEase(Ease.InQuad));
        sequence.SetLink(icon.gameObject);
        sequence.OnComplete(() => _pool.Release(icon));
    }
}
