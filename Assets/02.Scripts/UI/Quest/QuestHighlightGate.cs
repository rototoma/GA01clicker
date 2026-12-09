// 완료 강조 연출을 재생할지 정한다. 짧은 시간 안에 여러 번 완료되어도 한 번만 재생한다(R36).
public class QuestHighlightGate
{
    private readonly float _cooldown;
    private float _lastPlayTime;
    private bool _hasPlayed;

    public QuestHighlightGate(float cooldown)
    {
        _cooldown = cooldown;
    }

    // now는 초 단위 시각. 재생해야 하면 true를 돌려주고 그 시각을 기억한다.
    public bool TryPlay(float now)
    {
        if (_hasPlayed && now - _lastPlayTime < _cooldown) return false;

        _hasPlayed = true;
        _lastPlayTime = now;
        return true;
    }
}
