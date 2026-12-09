using System;
using System.Diagnostics;

// 서버가 붙기 전까지 쓰는 로컬 구현. 만들 때 시각을 한 번 맞추고, 그 뒤로는 단조 증가 시계로 흐른 시간만 더한다.
// 그래서 실행 중에 기기 시계를 바꿔도 영향이 없다. 확인용으로 시각을 앞당기거나 미룰 수 있다.
public class LocalServerTimeProvider : IServerTimeProvider
{
    private readonly DateTime _startUtc;
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

    public TimeSpan DebugOffset { get; set; }

    public DateTime UtcNow => _startUtc + _stopwatch.Elapsed + DebugOffset;

    public LocalServerTimeProvider()
    {
        _startUtc = DateTime.UtcNow;
    }
}
