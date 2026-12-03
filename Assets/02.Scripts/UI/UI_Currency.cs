using TMPro;
using UnityEngine;

public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void OnEnable()
    {
        GameManager.Instance.OnCurrencyChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        _goldText.SetText(GameManager.Instance.Gold.ToFormattedString());
        _gemText.SetText($"{GameManager.Instance.Gem:N0}");
    }
}