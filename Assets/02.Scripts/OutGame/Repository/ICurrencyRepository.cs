using UnityEngine;

public interface ICurrencyRepository
{
    public void Save(CurrencyType type, double balance);
    public double Load(CurrencyType type);
}