using System;
using System.Collections.Generic;

// 퀘스트 테이블이 올바른지 검사한다. 잘못된 줄마다 원인을 적은 오류 문장을 돌려준다.
public static class QuestSpecValidator
{
    public static IReadOnlyList<string> Validate(IReadOnlyList<QuestSpec> specs)
    {
        List<string> errors = new List<string>();
        if (specs == null)
        {
            errors.Add("퀘스트 테이블이 없습니다.");
            return errors;
        }

        Dictionary<int, QuestSpec> byId = new Dictionary<int, QuestSpec>();
        for (int i = 0; i < specs.Count; i++)
        {
            QuestSpec spec = specs[i];
            if (spec == null)
            {
                errors.Add($"{i}번째 줄이 비어 있습니다.");
                continue;
            }

            if (!byId.TryAdd(spec.Id, spec))
            {
                errors.Add($"퀘스트 ID {spec.Id}가 겹칩니다.");
            }

            ValidateValues(spec, errors);
        }

        ValidatePrerequisites(byId, errors);
        return errors;
    }

    private static void ValidateValues(QuestSpec spec, List<string> errors)
    {
        if (!Enum.IsDefined(typeof(QuestGoalType), spec.GoalType))
        {
            errors.Add($"퀘스트 {spec.Id}: 사용할 수 없는 목표 타입입니다. ({spec.GoalType})");
        }

        if (spec.GoalAmount <= 0)
        {
            errors.Add($"퀘스트 {spec.Id}: 목표 수량은 0보다 커야 합니다. ({spec.GoalAmount})");
        }

        if (!Enum.IsDefined(typeof(CurrencyType), spec.RewardCurrencyType))
        {
            errors.Add($"퀘스트 {spec.Id}: 사용할 수 없는 보상 재화입니다. ({spec.RewardCurrencyType})");
        }

        if (double.IsNaN(spec.RewardAmount) || double.IsInfinity(spec.RewardAmount) || spec.RewardAmount <= 0)
        {
            errors.Add($"퀘스트 {spec.Id}: 보상 수량은 0보다 큰 유한한 수여야 합니다. ({spec.RewardAmount})");
        }

        if (!Enum.IsDefined(typeof(QuestUnlockType), spec.UnlockType))
        {
            errors.Add($"퀘스트 {spec.Id}: 사용할 수 없는 해금 타입입니다. ({spec.UnlockType})");
        }
    }

    private static void ValidatePrerequisites(Dictionary<int, QuestSpec> byId, List<string> errors)
    {
        foreach (QuestSpec spec in byId.Values)
        {
            if (spec.UnlockType != QuestUnlockType.PrerequisiteClaimed) continue;

            if (!byId.ContainsKey(spec.PrerequisiteQuestId))
            {
                errors.Add($"퀘스트 {spec.Id}: 선행 퀘스트 ID {spec.PrerequisiteQuestId}가 테이블에 없습니다.");
            }
        }

        // 선행 관계를 따라가다 처음 퀘스트로 돌아오면 순환이다.
        foreach (QuestSpec start in byId.Values)
        {
            HashSet<int> visited = new HashSet<int> { start.Id };
            QuestSpec current = start;
            while (current.UnlockType == QuestUnlockType.PrerequisiteClaimed
                && byId.TryGetValue(current.PrerequisiteQuestId, out QuestSpec next))
            {
                if (!visited.Add(next.Id))
                {
                    if (next.Id == start.Id)
                    {
                        errors.Add($"퀘스트 {start.Id}: 선행 퀘스트 관계가 순환합니다.");
                    }

                    break;
                }

                current = next;
            }
        }
    }
}
