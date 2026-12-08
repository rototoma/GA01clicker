using System;
using UnityEngine;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    public event Action OnCurrencyChanged;

    // 인덱스 = (int)CurrencyType. 재화 종류가 늘어도 배열 크기가 자동으로 맞춰진다.
    private readonly Currency[] _balances = CreateEmptyBalances();

    public double Gold => Get(CurrencyType.Gold);
    public double Gem => Get(CurrencyType.Gem);
    public double SunflowerSeed => Get(CurrencyType.SunflowerSeed);

    private const float SaveInterval = 60f;

    private LocalCurrencyRepository _repository;
    private bool _isDirty;
    private float _saveTimer;

    private protected void Awake()
    {
        base.Awake();
        if (Instance != this) return;

        _repository = new LocalCurrencyRepository();
        for (int i = 0; i < _balances.Length; i++)
        {
            _balances[i] = LoadBalance((CurrencyType)i);
        }
    }

    private void Update()
    {
        if (_repository == null) return;

        _saveTimer += Time.unscaledDeltaTime;
        if (_saveTimer < SaveInterval) return;

        _saveTimer = 0f;
        SaveAll();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveAll();
        }
    }

    private void OnApplicationQuit()
    {
        SaveAll();
    }

    private static Currency[] CreateEmptyBalances()
    {
        Array types = Enum.GetValues(typeof(CurrencyType));
        Currency[] balances = new Currency[types.Length];
        for (int i = 0; i < balances.Length; i++)
        {
            balances[i] = new Currency((CurrencyType)i, 0);
        }

        return balances;
    }

    // 저장된 값이 음수·NaN·무한대처럼 깨져 있으면 Currency를 만들 수 없으므로 0으로 대체한다.
    private Currency LoadBalance(CurrencyType type)
    {
        double saved = _repository.Load(type);
        if (saved < 0 || double.IsNaN(saved) || double.IsInfinity(saved))
        {
            Debug.LogError($"LoadBalance({type}): 저장된 값이 올바르지 않아 0으로 초기화합니다. (value: {saved})");
            saved = 0;
        }

        return new Currency(type, saved);
    }

    // 변경된 값이 있을 때만 모든 재화를 저장한다.
    private void SaveAll()
    {
        if (_repository == null || !_isDirty) return;

        for (int i = 0; i < _balances.Length; i++)
        {
            _repository.Save(_balances[i].Type, _balances[i].Amount);
        }

        _isDirty = false;
    }

    public Currency GetCurrency(CurrencyType type)
    {
        return _balances[(int)type];
    }

    public double Get(CurrencyType type)
    {
        return GetCurrency(type).Amount;
    }

    public void Add(CurrencyType type, double amount)
    {
        if (amount <= 0 || double.IsNaN(amount) || double.IsInfinity(amount))
        {
            Debug.LogError($"Add({type}): 0 이하이거나 유효하지 않은 값은 추가할 수 없습니다. (amount: {amount})");
            return;
        }

        Add(new Currency(type, amount));
    }

    public void Add(Currency currency)
    {
        if (currency.IsZero)
        {
            Debug.LogError($"Add({currency.Type}): 0은 추가할 수 없습니다.");
            return;
        }

        int index = (int)currency.Type;
        _balances[index] += currency;
        _isDirty = true;
        OnCurrencyChanged?.Invoke();
    }

    public bool Consume(CurrencyType type, double amount)
    {
        if (amount <= 0 || double.IsNaN(amount) || double.IsInfinity(amount))
        {
            Debug.LogError($"Consume({type}): 0 이하이거나 유효하지 않은 값은 소비할 수 없습니다. (amount: {amount})");
            return false;
        }

        return Consume(new Currency(type, amount));
    }

    public bool Consume(Currency currency)
    {
        if (currency.IsZero)
        {
            Debug.LogError($"Consume({currency.Type}): 0은 소비할 수 없습니다.");
            return false;
        }

        int index = (int)currency.Type;
        if (_balances[index] < currency) return false;

        _balances[index] -= currency;
        _isDirty = true;
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
