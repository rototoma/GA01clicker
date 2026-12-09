using System;
using System.Collections.Generic;
using UnityEngine;

// 화면에만 필요한 퀘스트 표시 값: 목표 타입별 이름 문구 틀·아이콘(R43, R44), 재화별 아이콘.
[CreateAssetMenu(fileName = "QuestUIConfig", menuName = "GA01clicker/Quest UI Config")]
public class QuestUIConfigSO : ScriptableObject
{
    private const string AmountToken = "{N}";

    [Serializable]
    private class GoalEntry
    {
        [SerializeField] private QuestGoalType _type;
        [Tooltip("{N} 자리에 목표 수량이 들어간다. 예: 화면 {N}회 탭하기")]
        [SerializeField] private string _nameFormat;
        [SerializeField] private Sprite _icon;

        public QuestGoalType Type => _type;
        public string NameFormat => _nameFormat;
        public Sprite Icon => _icon;
    }

    [Serializable]
    private class CurrencyEntry
    {
        [SerializeField] private CurrencyType _type;
        [SerializeField] private Sprite _icon;

        public CurrencyType Type => _type;
        public Sprite Icon => _icon;
    }

    [SerializeField] private List<GoalEntry> _goals = new List<GoalEntry>();
    [SerializeField] private List<CurrencyEntry> _currencies = new List<CurrencyEntry>();

    public string GetQuestName(QuestGoalType type, long goalAmount)
    {
        GoalEntry entry = FindGoal(type);
        string amount = ((double)goalAmount).ToFormattedString();
        if (entry == null || string.IsNullOrEmpty(entry.NameFormat))
        {
            Debug.LogError($"QuestUIConfigSO: 목표 타입 {type}의 문구 틀이 없습니다.", this);
            return $"{type} {amount}";
        }

        return entry.NameFormat.Replace(AmountToken, amount);
    }

    public Sprite GetGoalIcon(QuestGoalType type)
    {
        return FindGoal(type)?.Icon;
    }

    public Sprite GetCurrencyIcon(CurrencyType type)
    {
        foreach (CurrencyEntry entry in _currencies)
        {
            if (entry.Type == type) return entry.Icon;
        }

        return null;
    }

    private GoalEntry FindGoal(QuestGoalType type)
    {
        foreach (GoalEntry entry in _goals)
        {
            if (entry.Type == type) return entry;
        }

        return null;
    }
}
