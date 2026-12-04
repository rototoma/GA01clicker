using UnityEngine;

public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;
    private float _elapsed;

    private Capybara _capybara;


    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        if (_capybara == null) return;

        _elapsed += Time.deltaTime;

        if (_elapsed >= _interval)
        {
            _elapsed = 0f;
            ClickInfo clickInfo = new ClickInfo
            {
                Damage = UpgradeManager.Instance.AutoPower,
                HitPosition = _capybara.transform.position,
                ClickType = ClickType.Auto,
            };
            _capybara.Hit(clickInfo);
        }
    }
}