using System;

// 날짜 계산 규칙. 서버 UTC 시각과 기기 시간대 오프셋으로 현지 날짜를 구한다(R25).
public static class QuestDay
{
    // 현지 날짜를 yyyyMMdd 숫자로 돌려준다. 예: 2026년 12월 9일 → 20261209
    public static int GetDayKey(DateTime utcNow, TimeSpan utcOffset)
    {
        DateTime local = ToLocal(utcNow, utcOffset);
        return local.Year * 10000 + local.Month * 100 + local.Day;
    }

    // 다음 현지 자정까지 남은 시간(R38).
    public static TimeSpan GetTimeUntilNextMidnight(DateTime utcNow, TimeSpan utcOffset)
    {
        DateTime local = ToLocal(utcNow, utcOffset);
        DateTime nextMidnight = local.Date.AddDays(1);
        return nextMidnight - local;
    }

    private static DateTime ToLocal(DateTime utcNow, TimeSpan utcOffset)
    {
        DateTime utc = DateTime.SpecifyKind(utcNow, DateTimeKind.Unspecified);
        return utc + utcOffset;
    }
}
