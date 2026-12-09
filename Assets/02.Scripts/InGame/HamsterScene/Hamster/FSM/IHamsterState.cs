public interface IHamsterState
{
    HamsterStateType Type { get; }

    void Enter();
    void Tick(float deltaTime);
    void Exit();
}
