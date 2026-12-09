using System;
using UnityEngine;

// PlayerPrefs에 JSON으로 저장하는 로컬 구현. 서버가 붙으면 이 구현만 바꾼다.
public class LocalQuestRepository : IQuestRepository
{
    private const string Key = "Quest_SaveData";

    public QuestSaveData Load()
    {
        string json = PlayerPrefs.GetString(Key, string.Empty);
        if (string.IsNullOrEmpty(json)) return null;

        try
        {
            QuestSaveData data = JsonUtility.FromJson<QuestSaveData>(json);
            if (data == null || data.Quests == null)
            {
                Debug.LogError($"LocalQuestRepository: 저장된 값이 비어 있어 처음 상태로 시작합니다. (value: {json})");
                return null;
            }

            return data;
        }
        catch (ArgumentException exception)
        {
            Debug.LogError($"LocalQuestRepository: 저장된 값을 읽을 수 없어 처음 상태로 시작합니다. ({exception.Message})");
            return null;
        }
    }

    public void Save(QuestSaveData data)
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }
}
