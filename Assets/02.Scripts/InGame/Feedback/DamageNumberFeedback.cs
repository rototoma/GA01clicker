using DG.Tweening;
using TMPro;
using UnityEngine;

// 맞은 위치에 대미지 숫자를 띄워 위로 떠오르며 사라지게 하는 연출 컴포넌트.
public class DamageNumberFeedback : MonoBehaviour, IFeedback
{
    [Header("참조 (필수)")]
    [SerializeField] private TextMeshPro _damageTextPrefab;

    [Header("떠오름 (DOMoveY + 페이드)")]
    [SerializeField] private float _riseHeight = 1f;
    [SerializeField] private float _riseDuration = 0.6f;

    private void Awake()
    {
        // 필수 참조가 비었으면 알린다.
        if (_damageTextPrefab == null)
        {
            Debug.LogError($"{nameof(DamageNumberFeedback)}: _damageTextPrefab이 비어 있습니다. 월드 공간 TextMeshPro 프리팹을 연결하세요.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        if (_damageTextPrefab == null) return;

        // 맞은 위치에 숫자 텍스트를 만든다.
        Vector3 spawnPosition = clickInfo.HitPosition;
        TextMeshPro damageText = Instantiate(_damageTextPrefab, spawnPosition, Quaternion.identity);
        damageText.SetText(clickInfo.Damage.ToFormattedString());

        // 위로 떠오르며 투명해진 뒤 사라진다. 매번 새 텍스트라 끊을 이전 Tween은 없다.
        Sequence sequence = DOTween.Sequence().SetLink(damageText.gameObject);
        sequence.Join(damageText.transform.DOMoveY(spawnPosition.y + _riseHeight, _riseDuration));
        sequence.Join(DOTween.ToAlpha(() => damageText.color, color => damageText.color = color, 0f, _riseDuration));
        sequence.OnComplete(() => Destroy(damageText.gameObject));
    }
}
