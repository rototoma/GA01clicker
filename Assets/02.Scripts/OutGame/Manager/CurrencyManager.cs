using System;
using UnityEngine;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    public event Action OnCurrencyChanged;

    // 인덱스 = (int)CurrencyType. 재화 종류가 늘어도 배열 크기가 자동으로 맞춰진다.
    private readonly double[] _amounts = new double[Enum.GetValues(typeof(CurrencyType)).Length];

    public double Gold => Get(CurrencyType.Gold);
    public double Gem => Get(CurrencyType.Gem);

    private ICurrencyRepository _repository;

    private protected void Awake()
    {
        base.Awake();
        if (Instance != this) return;

        _repository = new PlayerPrefsCurrencyRepository();
        for (int i = 0; i < _amounts.Length; i++)
        {
            _amounts[i] = _repository.Load((CurrencyType)i);
        }
    }

    public double Get(CurrencyType type)
    {
        return _amounts[(int)type];
    }

    public void Add(CurrencyType type, double amount)
    {
        if (amount <= 0)
        {
            Debug.LogError($"Add({type}): 0 이하의 값은 추가할 수 없습니다. (amount: {amount})");
            return;
        }

        _amounts[(int)type] += amount;
        _repository.Save(type, _amounts[(int)type]);
        OnCurrencyChanged?.Invoke();
    }

    public bool Consume(CurrencyType type, double amount)
    {
        if (amount <= 0)
        {
            Debug.LogError($"Consume({type}): 0 이하의 값은 소비할 수 없습니다. (amount: {amount})");
            return false;
        }

        if (_amounts[(int)type] < amount) return false;

        _amounts[(int)type] -= amount;
        _repository.Save(type, _amounts[(int)type]);
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
