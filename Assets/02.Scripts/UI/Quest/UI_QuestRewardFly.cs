using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// 보상 아이콘이 HUD 재화 표시 쪽으로 날아가는 연출(R47). 재화 종류마다 한 번씩 재생한다(R48).
public class UI_QuestRewardFly : MonoBehaviour
{
    [Serializable]
    private struct CurrencyTarget
    {
        [SerializeField] private CurrencyType _type;
        [SerializeField] private RectTransform _target;

        public CurrencyType Type => _type;
        public RectTransform Target => _target;
    }

    [Header("참조")]
    [SerializeField] private QuestUIConfigSO _config;
    [Tooltip("날아가는 아이콘을 둘 곳. 팝업보다 위에 그려지도록 캔버스 맨 아래 자식으로 옮겨 쓴다.")]
    [SerializeField] private RectTransform _flyLayer;
    [SerializeField] private List<CurrencyTarget> _targets = new List<CurrencyTarget>();

    [Header("연출 (DOTween)")]
    [SerializeField] private float _iconSize = 90f;
    [SerializeField] private float _duration = 0.6f;
    [SerializeField] private float _delayBetweenTypes = 0.12f;
    [SerializeField] private float _endScale = 0.6f;
    [SerializeField] private float _targetPunch = 0.25f;

    public void Play(IReadOnlyList<Currency> rewards, Vector3 fromWorldPosition)
    {
        if (_flyLayer == null || _config == null)
        {
            Debug.LogError($"{nameof(UI_QuestRewardFly)}: 연출 레이어나 UI 설정 에셋이 비어 있습니다.", this);
            return;
        }

        _flyLayer.SetAsLastSibling();
        for (int i = 0; i < rewards.Count; i++)
        {
            Fly(rewards[i].Type, fromWorldPosition, i * _delayBetweenTypes);
        }
    }

    private void Fly(CurrencyType type, Vector3 from, float delay)
    {
        RectTransform target = FindTarget(type);
        Sprite sprite = _config.GetCurrencyIcon(type);
        if (target == null || sprite == null) return;

        GameObject iconObject = new GameObject($"RewardFly_{type}", typeof(RectTransform), typeof(Image));
        RectTransform icon = (RectTransform)iconObject.transform;
        icon.SetParent(_flyLayer, false);
        icon.sizeDelta = new Vector2(_iconSize, _iconSize);
        icon.position = from;

        Image image = iconObject.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;

        // 매번 새로 만드는 아이콘이므로 SetLink로 삭제와 함께 정리한다.
        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(delay);
        sequence.Append(icon.DOMove(target.position, _duration).SetEase(Ease.InBack));
        sequence.Join(icon.DOScale(_endScale, _duration).SetEase(Ease.InQuad));
        sequence.SetUpdate(true);
        sequence.SetLink(iconObject);
        sequence.OnComplete(() =>
        {
            Destroy(iconObject);
            PunchTarget(target);
        });
    }

    private void PunchTarget(RectTransform target)
    {
        if (target == null) return;

        target.DOKill(true);
        target.DOPunchScale(Vector3.one * _targetPunch, 0.25f, 6).SetUpdate(true).SetLink(target.gameObject);
    }

    private RectTransform FindTarget(CurrencyType type)
    {
        foreach (CurrencyTarget entry in _targets)
        {
            if (entry.Type == type) return entry.Target;
        }

        return null;
    }
}
