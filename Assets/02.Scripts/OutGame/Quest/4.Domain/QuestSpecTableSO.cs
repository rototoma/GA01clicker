using System.Collections.Generic;
using UnityEngine;

// QuestSpec 목록을 들고 있는 기획 데이터 에셋. 목록 순서가 곧 팝업 정렬의 "테이블 순서"이다.
[CreateAssetMenu(fileName = "QuestSpecTable", menuName = "GA01clicker/Quest Spec Table")]
public class QuestSpecTableSO : ScriptableObject
{
    [SerializeField] private List<QuestSpec> _specs = new List<QuestSpec>();

    public IReadOnlyList<QuestSpec> Specs => _specs;
}
