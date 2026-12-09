using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 누르면 지정한 씬으로 이동하는 버튼. 씬은 Build Settings에 들어 있어야 한다.
[RequireComponent(typeof(Button))]
public class UI_SceneMoveButton : MonoBehaviour
{
    [SerializeField] private string _sceneName;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();

        if (string.IsNullOrEmpty(_sceneName))
        {
            Debug.LogError($"{nameof(UI_SceneMoveButton)}: 이동할 씬 이름이 비어 있습니다.", this);
        }
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(OnClicked);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnClicked);
    }

    private void OnClicked()
    {
        if (string.IsNullOrEmpty(_sceneName)) return;

        if (!Application.CanStreamedLevelBeLoaded(_sceneName))
        {
            Debug.LogError($"{nameof(UI_SceneMoveButton)}: '{_sceneName}' 씬을 불러올 수 없습니다. Build Settings를 확인하세요.", this);
            return;
        }

        // 연속으로 눌러 두 번 불러오지 않도록 막는다.
        _button.interactable = false;
        SceneManager.LoadScene(_sceneName);
    }
}
