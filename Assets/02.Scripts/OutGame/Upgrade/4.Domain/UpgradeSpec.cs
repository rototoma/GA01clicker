using System;
using UnityEngine;

// 업그레이드 한 줄의 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
// 레벨처럼 플레이하면서 바뀌는 값은 여기에 두지 않는다.
[Serializable]
public class UpgradeSpec
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private string _displayName;
    [Tooltip("효과 설명 형식. 예: 클릭 대미지 +{0}")]
    [SerializeField] private string _descriptionFormat;

    [Header("비용")]
    [SerializeField] private CurrencyType _costCurrencyType;
    [SerializeField] private double _baseCost = 10;
    [Tooltip("레벨이 오를 때마다 비용에 곱하는 값")]
    [SerializeField] private double _costGrowthRate = 1.15;

    [Header("효과")]
    [Tooltip("레벨 1당 늘어나는 효과 값")]
    [SerializeField] private double _effectPerLevel = 1;
    [SerializeField] private int _maxLevel = 100;

    public UpgradeType Type => _type;
    public string DisplayName => _displayName;
    public string DescriptionFormat => _descriptionFormat;
    public CurrencyType CostCurrencyType => _costCurrencyType;
    public double BaseCost => _baseCost;
    public double CostGrowthRate => _costGrowthRate;
    public double EffectPerLevel => _effectPerLevel;
    public int MaxLevel => _maxLevel;
}
