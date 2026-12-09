using System;
using System.Collections.Generic;

// 퀘스트 저장 값. 퀘스트별 진행도·상태·해금 여부와 마지막 초기화 날짜를 담는다.
[Serializable]
public class QuestSaveData
{
    public int LastResetDayKey;
    public List<QuestSaveEntry> Quests = new List<QuestSaveEntry>();
}

[Serializable]
public class QuestSaveEntry
{
    public int Id;
    public long Progress;
    public int State;
    public bool IsUnlocked;
}
