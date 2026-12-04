using System;
using System.Collections.Generic;
using UnityEngine;

// 업그레이드 레벨을 관리한다. 재화를 빼는 구매와 저장은 아직 하지 않는다.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

    [Header("기본 대미지 (업그레이드 전)")]
    [SerializeField] private double _baseClickPower = 1;
    [SerializeField] private double _baseAutoPower = 1;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();

    // 수동 클릭 대미지 = (기본 + 클릭 고정) × (1 + 클릭 퍼센트) × (1 + 전체 퍼센트)
    public double ClickPower => Calculate(_baseClickPower, UpgradeType.ClickFlat, UpgradeType.ClickPercent);

    // 자동 클릭 대미지 = (기본 + 자동 고정) × (1 + 자동 퍼센트) × (1 + 전체 퍼센트)
    public double AutoPower => Calculate(_baseAutoPower, UpgradeType.AutoFlat, UpgradeType.AutoPercent);

    // 레벨이 오른 Upgrade를 넘긴다.
    public event Action<Upgrade> OnUpgradeChanged;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;

        CreateUpgrades();
    }

    private void CreateUpgrades()
    {
        if (_specTable == null)
        {
            throw new InvalidOperationException("UpgradeManager: UpgradeSpecTableSO가 연결되어 있지 않습니다.");
        }

        _upgrades.Clear();
        List<UpgradeType> duplicated = new List<UpgradeType>();
        for (int i = 0; i < _specTable.Specs.Count; i++)
        {
            UpgradeSpec spec = _specTable.Specs[i];
            if (spec == null)
            {
                throw new InvalidOperationException($"UpgradeManager: 테이블의 {i}번째 줄이 비어 있습니다.");
            }

            Upgrade upgrade = new Upgrade(spec);
            if (!_upgrades.TryAdd(upgrade.Type, upgrade) && !duplicated.Contains(upgrade.Type))
            {
                duplicated.Add(upgrade.Type);
            }
        }

        List<UpgradeType> missing = new List<UpgradeType>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            if (!_upgrades.ContainsKey(type))
            {
                missing.Add(type);
            }
        }

        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"UpgradeManager: 테이블에는 업그레이드 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }
    }

    private double Calculate(double basePower, UpgradeType flat, UpgradeType percent)
    {
        double flatBonus = Get(flat).Effect;
        double percentBonus = Get(percent).Effect;
        double allBonus = Get(UpgradeType.AllPercent).Effect;
        return (basePower + flatBonus) * (1 + percentBonus) * (1 + allBonus);
    }

    public Upgrade Get(UpgradeType type)
    {
        if (!_upgrades.TryGetValue(type, out Upgrade upgrade))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "사용할 수 없는 업그레이드 종류입니다.");
        }

        return upgrade;
    }

    // 구매: 최대 레벨이거나 재화가 모자라면 아무것도 바꾸지 않고 false. 성공하면 재화를 빼고 레벨을 올린다.
    public bool TryPurchase(UpgradeType type)
    {
        Upgrade upgrade = Get(type);
        if (upgrade.IsMaxLevel) return false;
        if (!CurrencyManager.Instance.Consume(upgrade.Cost)) return false;

        return TryLevelUp(type);
    }

    // 레벨만 올린다. 최대 레벨이면 false. 재화는 건드리지 않는다.
    public bool TryLevelUp(UpgradeType type)
    {
        Upgrade upgrade = Get(type);
        if (!upgrade.TryLevelUp()) return false;

        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }
}
