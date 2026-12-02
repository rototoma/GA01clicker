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
            _capybara.Hit(GameManager.Instance.AutoPower);
        }
    }
}