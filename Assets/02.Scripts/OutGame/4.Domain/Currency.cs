using System;


// 재화 종류와 금액을 한 값으로 묶는 값 객체. 만든 뒤에는 바뀌지 않는다.
// 값 객체: 단순 값의 편의성을 가지면서도 객체의 규칙을 부여할 수 있음
public readonly struct Currency : IEquatable<Currency>
{
    private const string CountName = "Count";

    public CurrencyType Type { get; }
    public double Amount { get; }

    public bool IsZero => Amount == 0;

    public Currency(CurrencyType type, double amount)
    {
        if (!Enum.IsDefined(typeof(CurrencyType), type) || Enum.GetName(typeof(CurrencyType), type) == CountName)
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "사용할 수 없는 재화 종류입니다.");
        }

        if (double.IsNaN(amount) || double.IsInfinity(amount))
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "금액은 유한한 수여야 합니다.");
        }

        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "금액은 음수일 수 없습니다.");
        }

        Type = type;
        Amount = amount;
    }

    public Currency Add(Currency other)
    {
        EnsureSameType(other);
        return new Currency(Type, Amount + other.Amount);
    }

    // 결과가 음수가 되면 0에서 멈춘다.
    public Currency Subtract(Currency other)
    {
        EnsureSameType(other);
        return new Currency(Type, Math.Max(0, Amount - other.Amount));
    }

    public Currency Multiply(double multiplier)
    {
        return new Currency(Type, Amount * multiplier);
    }

    public int CompareTo(Currency other)
    {
        EnsureSameType(other);
        return Amount.CompareTo(other.Amount);
    }

    public string ToFormattedString()
    {
        return Amount.ToFormattedString();
    }

    public override string ToString()
    {
        return ToFormattedString();
    }

    public bool Equals(Currency other)
    {
        return Type == other.Type && Amount.Equals(other.Amount);
    }

    public override bool Equals(object obj)
    {
        return obj is Currency other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Type, Amount);
    }

    public static Currency operator +(Currency left, Currency right) => left.Add(right);
    public static Currency operator -(Currency left, Currency right) => left.Subtract(right);
    public static Currency operator *(Currency currency, double multiplier) => currency.Multiply(multiplier);
    public static Currency operator *(double multiplier, Currency currency) => currency.Multiply(multiplier);

    public static bool operator ==(Currency left, Currency right) => left.Equals(right);
    public static bool operator !=(Currency left, Currency right) => !left.Equals(right);
    public static bool operator <(Currency left, Currency right) => left.CompareTo(right) < 0;
    public static bool operator >(Currency left, Currency right) => left.CompareTo(right) > 0;
    public static bool operator <=(Currency left, Currency right) => left.CompareTo(right) <= 0;
    public static bool operator >=(Currency left, Currency right) => left.CompareTo(right) >= 0;

    private void EnsureSameType(Currency other)
    {
        if (Type != other.Type)
        {
            throw new InvalidOperationException($"서로 다른 재화는 계산하거나 비교할 수 없습니다. ({Type}, {other.Type})");
        }
    }
}