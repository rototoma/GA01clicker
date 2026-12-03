using System;
using UnityEngine;

public class GameManager : SingletonBehaviour<GameManager>
{
    public event Action OnCurrencyChanged;

    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    private double _gold;
    private double _gem;

    public double Gold => _gold;
    public double Gem => _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    private protected void Awake()
    {
        base.Awake();
    }

    public void AddGold(double amount)
    {
        if (amount <= 0)
        {
            Debug.LogError($"AddGold: 0 이하의 값은 추가할 수 없습니다. (amount: {amount})");
            return;
        }

        _gold += amount;
        OnCurrencyChanged?.Invoke();
    }

    public bool ConsumeGold(double amount)
    {
        if (amount <= 0)
        {
            Debug.LogError($"ConsumeGold: 0 이하의 값은 소비할 수 없습니다. (amount: {amount})");
            return false;
        }

        if (_gold < amount) return false;

        _gold -= amount;
        OnCurrencyChanged?.Invoke();
        return true;
    }

    public void AddGem(double amount)
    {
        if (amount <= 0)
        {
            Debug.LogError($"AddGem: 0 이하의 값은 추가할 수 없습니다. (amount: {amount})");
            return;
        }

        _gem += amount;
        OnCurrencyChanged?.Invoke();
    }

    public bool ConsumeGem(double amount)
    {
        if (amount <= 0)
        {
            Debug.LogError($"ConsumeGem: 0 이하의 값은 소비할 수 없습니다. (amount: {amount})");
            return false;
        }

        if (_gem < amount) return false;

        _gem -= amount;
        OnCurrencyChanged?.Invoke();
        return true;
    }
}