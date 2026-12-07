using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    [Header("로딩")]
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

    private bool _isLoading;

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
        AuthResult result;
        try
        {
            result = _logInOrRegisterUseCase.Execute(_emailInputField.text, _passwordInputField.text);
        }
        catch (ArgumentException exception)
        {
            // Account가 입력 규칙을 어기면 던지는 예외의 한국어 메시지를 그대로 보여 준다.
            _messageText.SetText(exception.Message);
            return;
        }

        if (!result.IsSuccess)
        {
            _messageText.SetText(GetFailMessage(result.FailReason));
            return;
        }

        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.SetText(message);
        Debug.Log($"[UI_Login] {message}");

        StartLoading();
    }

    private void StartLoading()
    {
        // 불러오는 중에 다시 눌러도 두 번 불러오지 않는다.
        if (_isLoading)
        {
            return;
        }

        _isLoading = true;
        _loginButton.interactable = false;
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        StartCoroutine(LoadGameSceneCoroutine());
    }

    private static string GetFailMessage(AuthFailReason? reason)
    {
        switch (reason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "로그인에 실패했습니다.";
        }
    }

    private IEnumerator LoadGameSceneCoroutine()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);
        if (operation == null)
        {
            Debug.LogError($"[UI_Login] '{GameSceneName}' 씬을 불러올 수 없습니다. Build Settings를 확인하세요.");
            _isLoading = false;
            _loginButton.interactable = true;
            _loadingPanel.SetActive(false);
            _loginPanel.SetActive(true);
            yield break;
        }

        while (!operation.isDone)
        {
            // 비동기 로딩의 progress는 0.9에서 멈추므로 0~1로 환산한다.
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            _progressSlider.value = progress;
            _progressText.SetText($"{Mathf.RoundToInt(progress * 100)}%");
            yield return null;
        }

        _progressSlider.value = 1f;
        _progressText.SetText("100%");
    }
}