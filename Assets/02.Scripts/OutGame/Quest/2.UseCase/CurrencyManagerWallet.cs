// 보상을 CurrencyManager에 지급한다. 재화는 CurrencyManager만 바꾼다.
public class CurrencyManagerWallet : IRewardWallet
{
    public void Add(Currency currency)
    {
        CurrencyManager.Instance.Add(currency);
    }
}
