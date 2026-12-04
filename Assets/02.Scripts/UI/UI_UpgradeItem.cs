using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 한 줄의 UI. 구매 버튼을 누르면 UpgradeManager가 재화를 빼고 레벨을 올린다.
public class UI_UpgradeItem : MonoBehaviour
{
    [SerializeField] private UpgradeType _type;

    [Header("참조")]
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private void Awake()
    {
        _buyButton.onClick.AddListener(OnBuyClicked);
    }

    private void OnEnable()
    {
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= OnUpgradeChanged;
        }

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void OnBuyClicked()
    {
        UpgradeManager.Instance.TryPurchase(_type);
    }

    private void OnUpgradeChanged(Upgrade upgrade)
    {
        if (upgrade.Type == _type)
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        Upgrade upgrade = UpgradeManager.Instance.Get(_type);
        UpgradeSpec spec = upgrade.Spec;

        _nameText.SetText(spec.DisplayName);
        _levelText.SetText($"Lv.{upgrade.Level}");
        _descriptionText.SetText(string.Format(spec.DescriptionFormat, upgrade.Effect));

        if (upgrade.IsMaxLevel)
        {
            _costText.SetText("MAX");
            _buyButton.interactable = false;
            return;
        }

        Currency cost = upgrade.Cost;
        _costText.SetText(cost.ToFormattedString());
        _buyButton.interactable = CurrencyManager.Instance.GetCurrency(cost.Type) >= cost;
    }
}
