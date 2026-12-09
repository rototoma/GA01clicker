using System;
using UnityEngine;

// 퀘스트 한 줄의 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
// 진행도·상태처럼 플레이하면서 바뀌는 값은 여기에 두지 않는다.
[Serializable]
public class QuestSpec
{
    [Tooltip("퀘스트를 구별하는 번호. 테이블 안에서 겹치면 안 된다.")]
    [SerializeField] private int _id;

    [Header("목표")]
    [SerializeField] private QuestGoalType _goalType;
    [SerializeField] private long _goalAmount = 10;

    [Header("보상")]
    [SerializeField] private CurrencyType _rewardCurrencyType;
    [SerializeField] private double _rewardAmount = 10;

    [Header("해금")]
    [SerializeField] private QuestUnlockType _unlockType;
    [Tooltip("해금 타입이 선행 퀘스트 수령일 때만 쓰는 선행 퀘스트 번호")]
    [SerializeField] private int _prerequisiteQuestId;

    public int Id => _id;
    public QuestGoalType GoalType => _goalType;
    public long GoalAmount => _goalAmount;
    public CurrencyType RewardCurrencyType => _rewardCurrencyType;
    public double RewardAmount => _rewardAmount;
    public QuestUnlockType UnlockType => _unlockType;
    public int PrerequisiteQuestId => _prerequisiteQuestId;

    public Currency Reward => new Currency(_rewardCurrencyType, _rewardAmount);

    // Unity 직렬화용.
    public QuestSpec()
    {
    }

    public QuestSpec(int id, QuestGoalType goalType, long goalAmount, CurrencyType rewardCurrencyType, double rewardAmount,
        QuestUnlockType unlockType = QuestUnlockType.None, int prerequisiteQuestId = 0)
    {
        _id = id;
        _goalType = goalType;
        _goalAmount = goalAmount;
        _rewardCurrencyType = rewardCurrencyType;
        _rewardAmount = rewardAmount;
        _unlockType = unlockType;
        _prerequisiteQuestId = prerequisiteQuestId;
    }
}
