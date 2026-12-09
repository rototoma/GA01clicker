using System;
using UnityEngine;
using Random = UnityEngine.Random;

// 햄스터의 행동을 FSM으로 제어한다. 상태 종료 시 가중치 랜덤으로 다음 상태를 고른다.
public class Hamster : MonoBehaviour
{
    [Header("이동")]
    [Tooltip("걸어 다닐 수 있는 월드 좌표 영역")]
    [SerializeField] private Rect _moveArea = new Rect(-2f, -1f, 4f, 2f);
    [SerializeField, Min(0f)] private float _walkSpeed = 0.5f;
    [SerializeField, Min(0f)] private float _arriveDistance = 0.02f;
    [Tooltip("스프라이트 원본이 오른쪽을 보고 있으면 체크")]
    [SerializeField] private bool _spriteFacesRight = true;

    [Header("목적지 (비워 두면 제자리에서 행동)")]
    [SerializeField] private Transform _foodPoint;
    [SerializeField] private Transform _wheelPoint;

    [Header("상태별 지속 시간·선택 가중치")]
    [SerializeField]
    private HamsterStateSetting[] _settings =
    {
        new HamsterStateSetting(HamsterStateType.Idle, 1f, 3f, 3f),
        new HamsterStateSetting(HamsterStateType.Sleep, 5f, 10f, 1f),
        new HamsterStateSetting(HamsterStateType.Walk, 0f, 0f, 4f),
        new HamsterStateSetting(HamsterStateType.Breed, 3f, 5f, 0.5f),
        new HamsterStateSetting(HamsterStateType.Wash, 2f, 4f, 2f),
        new HamsterStateSetting(HamsterStateType.RunWheel, 4f, 8f, 1.5f),
        new HamsterStateSetting(HamsterStateType.Eat, 2f, 4f, 2f),
    };

    private readonly HamsterStateMachine _stateMachine = new HamsterStateMachine();
    private SpriteRenderer _spriteRenderer;

    public Transform FoodPoint => _foodPoint;
    public Transform WheelPoint => _wheelPoint;
    public HamsterStateType? CurrentState => _stateMachine.CurrentType;

    // 애니메이션·사운드 같은 연출은 이 이벤트를 구독해서 붙인다.
    public event Action<HamsterStateType?, HamsterStateType> StateChanged
    {
        add => _stateMachine.StateChanged += value;
        remove => _stateMachine.StateChanged -= value;
    }

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        _stateMachine.Register(new HamsterIdleState(this));
        _stateMachine.Register(new HamsterSleepState(this));
        _stateMachine.Register(new HamsterWalkState(this));
        _stateMachine.Register(new HamsterBreedState(this));
        _stateMachine.Register(new HamsterWashState(this));
        _stateMachine.Register(new HamsterRunWheelState(this));
        _stateMachine.Register(new HamsterEatState(this));
    }

    private void Start()
    {
        _stateMachine.Change(HamsterStateType.Idle);
    }

    private void Update()
    {
        _stateMachine.Tick(Time.deltaTime);
    }

    public void ChangeState(HamsterStateType next)
    {
        _stateMachine.Change(next);
    }

    // 현재 상태가 끝났을 때 상태가 호출한다. 현재 상태를 제외하고 가중치로 뽑는다.
    public void RequestNextState()
    {
        HamsterStateType? current = _stateMachine.CurrentType;

        float totalWeight = 0f;
        foreach (HamsterStateSetting setting in _settings)
        {
            if (setting.Type != current)
            {
                totalWeight += setting.Weight;
            }
        }

        if (totalWeight <= 0f)
        {
            _stateMachine.Change(HamsterStateType.Idle);
            return;
        }

        float pick = Random.value * totalWeight;
        foreach (HamsterStateSetting setting in _settings)
        {
            if (setting.Type == current)
            {
                continue;
            }

            pick -= setting.Weight;
            if (pick <= 0f)
            {
                _stateMachine.Change(setting.Type);
                return;
            }
        }

        _stateMachine.Change(HamsterStateType.Idle);
    }

    public float GetRandomDuration(HamsterStateType type)
    {
        foreach (HamsterStateSetting setting in _settings)
        {
            if (setting.Type == type)
            {
                return Random.Range(setting.MinDuration, setting.MaxDuration);
            }
        }

        return 0f;
    }

    public Vector2 GetRandomWalkTarget()
    {
        return new Vector2(
            Random.Range(_moveArea.xMin, _moveArea.xMax),
            Random.Range(_moveArea.yMin, _moveArea.yMax));
    }

    // target을 향해 한 프레임 이동한다. 도착했으면 true.
    public bool MoveTowards(Vector2 target, float deltaTime)
    {
        Vector2 position = transform.position;
        Vector2 next = Vector2.MoveTowards(position, target, _walkSpeed * deltaTime);

        float directionX = next.x - position.x;
        if (_spriteRenderer != null && Mathf.Abs(directionX) > Mathf.Epsilon)
        {
            _spriteRenderer.flipX = (directionX > 0f) != _spriteFacesRight;
        }

        transform.position = new Vector3(next.x, next.y, transform.position.z);
        return Vector2.Distance(next, target) <= _arriveDistance;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(_moveArea.center, _moveArea.size);
    }
}
