using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private void Awake()
    {
        _messageText.SetText(string.Empty);
    }

    private void OnEnable()
    {
        _loginButton.onClick.AddListener(OnClickLogin);
    }

    private void OnDisable()
    {
        _loginButton.onClick.RemoveListener(OnClickLogin);
    }

    private void OnClickLogin()
    {
        // TODO: 로그인 처리는 나중에 만든다.
    }
}
