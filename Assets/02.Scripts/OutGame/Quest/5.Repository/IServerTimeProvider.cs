using System;

// 서버 기준 현재 UTC 시각을 준다. 날짜가 바뀌었는지는 기기 시계가 아니라 이 시각으로 판단한다(R26).
public interface IServerTimeProvider
{
    DateTime UtcNow { get; }
}
