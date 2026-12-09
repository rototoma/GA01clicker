using UnityEngine;

// 상태 공통 흐름: (목적지가 있으면 이동) → 지정 시간 동안 행동 → 다음 상태 요청.
public abstract class HamsterStateBase : IHamsterState
{
    protected readonly Hamster Owner;

    private float _elapsed;
    private float _duration;
    private bool _arrived;
    private Vector2 _destination;

    public abstract HamsterStateType Type { get; }

    protected HamsterStateBase(Hamster owner)
    {
        Owner = owner;
    }

    // 목적지가 필요한 상태만 재정의한다. null이면 제자리에서 행동한다.
    protected virtual Vector2? GetDestination()
    {
        return null;
    }

    protected virtual void OnEnter() { }
    protected virtual void OnAct(float deltaTime) { }
    protected virtual void OnExit() { }

    public void Enter()
    {
        _elapsed = 0f;
        _duration = Owner.GetRandomDuration(Type);

        Vector2? destination = GetDestination();
        _arrived = !destination.HasValue;
        if (destination.HasValue)
        {
            _destination = destination.Value;
        }

        OnEnter();
    }

    public void Tick(float deltaTime)
    {
        if (!_arrived)
        {
            _arrived = Owner.MoveTowards(_destination, deltaTime);
            if (!_arrived)
            {
                return;
            }
        }

        _elapsed += deltaTime;
        OnAct(deltaTime);

        if (_elapsed >= _duration)
        {
            Owner.RequestNextState();
        }
    }

    public void Exit()
    {
        OnExit();
    }
}
