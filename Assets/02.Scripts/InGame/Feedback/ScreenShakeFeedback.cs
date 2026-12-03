using DG.Tweening;
using UnityEngine;

// 지정한 Transform(보통 메인 카메라)을 흔드는 화면 흔들림 연출 컴포넌트.
public class ScreenShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("참조 (필수)")]
    [SerializeField] private Transform _shakeTarget;

    [Header("흔들림 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.2f;
    [SerializeField] private float _shakeStrength = 0.1f;
    [SerializeField] private int _shakeVibrato = 7;
    [SerializeField] private float _shakeRandomness = 60f;

    private Vector3 _originalLocalPosition;

    private void Awake()
    {
        // 필수 참조가 비었으면 알린다.
        if (_shakeTarget == null)
        {
            Debug.LogError($"{nameof(ScreenShakeFeedback)}: _shakeTarget이 비어 있습니다. 흔들 Transform(카메라)을 연결하세요.", this);
            return;
        }

        // 원래 위치를 기억해 둔다.
        _originalLocalPosition = _shakeTarget.localPosition;
    }

    public void Play(ClickInfo clickInfo)
    {
        if (_shakeTarget == null) return;

        // 이전 흔들림 Tween을 끊는다.
        _shakeTarget.DOKill();

        // 원래 위치로 되돌린 뒤 다시 흔든다.
        _shakeTarget.localPosition = _originalLocalPosition;
        _shakeTarget.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato, _shakeRandomness);
    }
}