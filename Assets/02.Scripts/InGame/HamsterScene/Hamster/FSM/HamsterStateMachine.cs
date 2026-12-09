using System;
using System.Collections.Generic;

public class HamsterStateMachine
{
    private readonly Dictionary<HamsterStateType, IHamsterState> _states = new Dictionary<HamsterStateType, IHamsterState>();
    private IHamsterState _current;

    public HamsterStateType? CurrentType => _current?.Type;

    // (이전 상태, 새 상태). 첫 진입이면 이전 상태는 null.
    public event Action<HamsterStateType?, HamsterStateType> StateChanged;

    public void Register(IHamsterState state)
    {
        _states[state.Type] = state;
    }

    public void Change(HamsterStateType next)
    {
        if (!_states.TryGetValue(next, out IHamsterState nextState))
        {
            return;
        }

        HamsterStateType? previous = CurrentType;
        _current?.Exit();
        _current = nextState;
        _current.Enter();
        StateChanged?.Invoke(previous, next);
    }

    public void Tick(float deltaTime)
    {
        _current?.Tick(deltaTime);
    }
}
