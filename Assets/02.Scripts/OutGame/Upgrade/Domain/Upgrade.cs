using System;

// 업그레이드 엔티티. 기획 값(UpgradeSpec)과 지금 레벨을 들고 있고, 종류(Type)로 서로를 구별한다.
public class Upgrade : IEquatable<Upgrade>
{
    private readonly UpgradeSpec _spec;

    public UpgradeType Type => _spec.Type;
    public UpgradeSpec Spec => _spec;
    public int Level { get; private set; }

    public bool IsMaxLevel => Level >= _spec.MaxLevel;

    // 지금 레벨에서 다음 레벨로 올리는 데 드는 비용 = 기본 비용 × 비용 증가율^레벨
    public Currency Cost => new Currency(_spec.CostCurrencyType, _spec.BaseCost * Math.Pow(_spec.CostGrowthRate, Level));

    // 지금 레벨의 효과 = 레벨당 효과 × 레벨
    public double Effect => _spec.EffectPerLevel * Level;

    public Upgrade(UpgradeSpec spec, int level = 0)
    {
        Validate(spec, level);

        _spec = spec;
        Level = level;
    }

    // 최대 레벨이면 올리지 않고 false를 돌려준다. 재화는 건드리지 않는다.
    public bool TryLevelUp()
    {
        if (IsMaxLevel) return false;

        Level++;
        return true;
    }

    public bool Equals(Upgrade other)
    {
        return other != null && Type == other.Type;
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as Upgrade);
    }

    public override int GetHashCode()
    {
        return Type.GetHashCode();
    }

    private static void Validate(UpgradeSpec spec, int level)
    {
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "업그레이드 기획 값이 없습니다.");
        }

        if (!Enum.IsDefined(typeof(UpgradeType), spec.Type))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.Type, "사용할 수 없는 업그레이드 종류입니다.");
        }

        if (!IsFinite(spec.BaseCost) || spec.BaseCost <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.BaseCost, $"{spec.Type}: 기본 비용은 0보다 큰 유한한 수여야 합니다.");
        }

        if (!IsFinite(spec.CostGrowthRate) || spec.CostGrowthRate <= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.CostGrowthRate, $"{spec.Type}: 비용 증가율은 1보다 큰 유한한 수여야 합니다.");
        }

        if (!IsFinite(spec.EffectPerLevel) || spec.EffectPerLevel <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.EffectPerLevel, $"{spec.Type}: 레벨당 효과는 0보다 큰 유한한 수여야 합니다.");
        }

        if (spec.MaxLevel <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.MaxLevel, $"{spec.Type}: 최대 레벨은 0보다 커야 합니다.");
        }

        if (level < 0 || level > spec.MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, $"{spec.Type}: 레벨은 0부터 최대 레벨({spec.MaxLevel})까지여야 합니다.");
        }
    }

    private static bool IsFinite(double value)
    {
        return !double.IsNaN(value) && !double.IsInfinity(value);
    }
}
