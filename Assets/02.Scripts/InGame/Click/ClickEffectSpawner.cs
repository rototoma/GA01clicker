using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

// 화면을 클릭한 위치에 동그란 이펙트를 띄워 서서히 사라지게 하는 컴포넌트.
public class ClickEffectSpawner : MonoBehaviour
{
    [Header("참조 (필수)")]
    [SerializeField] private SpriteRenderer _effectPrefab;

    [Header("페이드아웃 (DOFade)")]
    [SerializeField] private float _effectDuration = 0.3f;

    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;

        // 필수 참조가 비었으면 알린다.
        if (_effectPrefab == null)
        {
            Debug.LogError($"{nameof(ClickEffectSpawner)}: _effectPrefab이 비어 있습니다. 이펙트 프리팹을 연결하세요.", this);
        }

        if (_camera == null)
        {
            Debug.LogError($"{nameof(ClickEffectSpawner)}: MainCamera 태그가 붙은 카메라가 없습니다.", this);
        }
    }

    private void Update()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame) return;
        if (_effectPrefab == null || _camera == null) return;

        // 클릭한 화면 좌표를 월드 좌표로 바꿔 그 자리에 이펙트를 만든다.
        Vector3 worldPosition = _camera.ScreenToWorldPoint(pointer.position.ReadValue());
        worldPosition.z = 0f;
        SpriteRenderer effect = Instantiate(_effectPrefab, worldPosition, Quaternion.identity);

        // 투명해진 뒤 사라진다. 매번 새 이펙트라 끊을 이전 Tween은 없다.
        effect.DOFade(0f, _effectDuration)
            .SetEase(Ease.Linear)
            .SetLink(effect.gameObject)
            .OnComplete(() => Destroy(effect.gameObject));
    }
}
