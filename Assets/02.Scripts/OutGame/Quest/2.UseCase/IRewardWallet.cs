// 퀘스트 보상을 지급할 지갑. 실제 게임에서는 CurrencyManager로, 테스트에서는 가짜로 바꾼다.
public interface IRewardWallet
{
    void Add(Currency currency);
}
