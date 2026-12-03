using System;
using System.Globalization;

public static class NumberExtension
{
    private static readonly string[] Suffixes =
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc",
    };

    // 큰 숫자를 1.50K, 2.30M처럼 줄여 적는다. 소수점은 기기 언어와 관계없이 마침표다.
    public static string ToFormattedString(this double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        if (value < 0)
        {
            return "-" + (-value).ToFormattedString();
        }

        // 1,000 미만은 소수 없이 적는다. 반올림해서 1000이 되면 K 단위로 넘어간다.
        if (Math.Round(value, MidpointRounding.AwayFromZero) < 1000)
        {
            return Math.Round(value, MidpointRounding.AwayFromZero).ToString("F0", CultureInfo.InvariantCulture);
        }

        int tier = 0;
        double scaled = value;
        while (scaled >= 1000 && tier < Suffixes.Length - 1)
        {
            scaled /= 1000;
            tier++;
        }

        double rounded = RoundByMagnitude(scaled);

        // 반올림해서 1000이 되면 다음 단위로 올린다.
        if (rounded >= 1000 && tier < Suffixes.Length - 1)
        {
            scaled /= 1000;
            tier++;
            rounded = RoundByMagnitude(scaled);
        }

        return rounded.ToString("F" + GetDecimals(rounded), CultureInfo.InvariantCulture) + Suffixes[tier];
    }

    // 100 이상 0자리, 10 이상 1자리, 그 아래 2자리로 반올림한다.
    private static double RoundByMagnitude(double scaled)
    {
        return Math.Round(scaled, GetDecimals(scaled), MidpointRounding.AwayFromZero);
    }

    private static int GetDecimals(double scaled)
    {
        if (scaled >= 100)
        {
            return 0;
        }

        return scaled >= 10 ? 1 : 2;
    }
}
