using TMPro;
using UnityEngine;

public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;
    [SerializeField] private TextMeshProUGUI _seedText;

    private void OnEnable()
    {
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        _goldText.SetText(CurrencyManager.Instance.Gold.ToFormattedString());
        _gemText.SetText($"{CurrencyManager.Instance.Gem:N0}");

        // 해바라기씨 텍스트는 Inspector에 연결된 경우에만 갱신한다.
        if (_seedText != null)
        {
            _seedText.SetText($"{CurrencyManager.Instance.SunflowerSeed:N0}");
        }
    }
}