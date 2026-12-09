// 퀘스트 저장 값을 저장하고 불러온다. 저장 값이 없거나 읽을 수 없으면 Load는 null을 돌려준다.
public interface IQuestRepository
{
    QuestSaveData Load();
    void Save(QuestSaveData data);
}
