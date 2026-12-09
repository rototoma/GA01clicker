// 플레이어 행동 하나를 퀘스트 진행도로 보고한다(ADR-2 단일 보고 창구).
public class ReportQuestProgressUseCase
{
    private readonly QuestBoard _board;

    public ReportQuestProgressUseCase()
        : this(QuestManager.Instance != null ? QuestManager.Instance.Board : null)
    {
    }

    public ReportQuestProgressUseCase(QuestBoard board)
    {
        _board = board;
    }

    public void Execute(QuestGoalType goalType, long amount = 1)
    {
        _board?.Report(goalType, amount);
    }
}
