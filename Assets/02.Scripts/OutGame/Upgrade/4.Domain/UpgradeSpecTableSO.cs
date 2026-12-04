using System.Collections.Generic;
using UnityEngine;

// UpgradeSpec 목록을 들고 있는 기획 데이터 에셋.
[CreateAssetMenu(fileName = "UpgradeSpecTable", menuName = "GA01clicker/Upgrade Spec Table")]
public class UpgradeSpecTableSO : ScriptableObject
{
    [SerializeField] private List<UpgradeSpec> _specs = new List<UpgradeSpec>();

    public IReadOnlyList<UpgradeSpec> Specs => _specs;
}
