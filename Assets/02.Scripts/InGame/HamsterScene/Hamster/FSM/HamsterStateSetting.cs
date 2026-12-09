using System;
using UnityEngine;

// 상태별 지속 시간과 다음 상태로 뽑힐 가중치.
[Serializable]
public class HamsterStateSetting
{
    [SerializeField] private HamsterStateType _type;
    [SerializeField, Min(0f)] private float _minDuration = 1f;
    [SerializeField, Min(0f)] private float _maxDuration = 3f;
    [SerializeField, Min(0f)] private float _weight = 1f;

    public HamsterStateType Type => _type;
    public float MinDuration => _minDuration;
    public float MaxDuration => _maxDuration;
    public float Weight => _weight;

    public HamsterStateSetting(HamsterStateType type, float minDuration, float maxDuration, float weight)
    {
        _type = type;
        _minDuration = minDuration;
        _maxDuration = maxDuration;
        _weight = weight;
    }
}
