using UnityEngine;

// 가만히 서 있는다.
public class HamsterIdleState : HamsterStateBase
{
    public override HamsterStateType Type => HamsterStateType.Idle;

    public HamsterIdleState(Hamster owner) : base(owner) { }
}

// 자는 상태. 시간이 길다.
public class HamsterSleepState : HamsterStateBase
{
    public override HamsterStateType Type => HamsterStateType.Sleep;

    public HamsterSleepState(Hamster owner) : base(owner) { }
}

// 이동 영역 안의 무작위 지점까지 걷는다. 도착하면 곧바로 끝난다(지속 시간 0).
public class HamsterWalkState : HamsterStateBase
{
    public override HamsterStateType Type => HamsterStateType.Walk;

    public HamsterWalkState(Hamster owner) : base(owner) { }

    protected override Vector2? GetDestination()
    {
        return Owner.GetRandomWalkTarget();
    }
}

// 번식 행동. 제자리에서 한다.
public class HamsterBreedState : HamsterStateBase
{
    public override HamsterStateType Type => HamsterStateType.Breed;

    public HamsterBreedState(Hamster owner) : base(owner) { }
}

// 털 고르기·씻기. 제자리에서 한다.
public class HamsterWashState : HamsterStateBase
{
    public override HamsterStateType Type => HamsterStateType.Wash;

    public HamsterWashState(Hamster owner) : base(owner) { }
}

// 쳇바퀴 위치로 가서 달린다. 위치가 지정되지 않으면 제자리에서 한다.
public class HamsterRunWheelState : HamsterStateBase
{
    public override HamsterStateType Type => HamsterStateType.RunWheel;

    public HamsterRunWheelState(Hamster owner) : base(owner) { }

    protected override Vector2? GetDestination()
    {
        return Owner.WheelPoint != null ? (Vector2)Owner.WheelPoint.position : (Vector2?)null;
    }
}

// 먹이 위치로 가서 먹는다. 위치가 지정되지 않으면 제자리에서 한다.
public class HamsterEatState : HamsterStateBase
{
    public override HamsterStateType Type => HamsterStateType.Eat;

    public HamsterEatState(Hamster owner) : base(owner) { }

    protected override Vector2? GetDestination()
    {
        return Owner.FoodPoint != null ? (Vector2)Owner.FoodPoint.position : (Vector2?)null;
    }
}
