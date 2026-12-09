using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// -Bg- 오브젝트를 터치하면 해바라기씨 하나를 지급하고, 터치한 위치를 이벤트로 알린다.
[RequireComponent(typeof(Collider2D))]
public class BackgroundTouch : MonoBehaviour
{
    [Header("지급")]
    [SerializeField] private double _seedAmount = 1;

    public event Action<Vector3> OnTouched;

    private readonly List<RaycastResult> _uiHits = new List<RaycastResult>();
    private Collider2D _collider;
    private Camera _camera;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        _camera = Camera.main;

        if (_camera == null)
        {
            Debug.LogError($"{nameof(BackgroundTouch)}: MainCamera 태그가 붙은 카메라가 없습니다.", this);
        }
    }

    private void Update()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame) return;
        if (_camera == null) return;

        Vector2 screenPosition = pointer.position.ReadValue();

        // 팝업·HUD 버튼 등 UI 위를 누른 터치는 배경 터치가 아니다.
        if (IsOverUI(screenPosition)) return;

        Vector3 worldPosition = _camera.ScreenToWorldPoint(screenPosition);
        worldPosition.z = 0f;

        // 터치는 맨 위 대상 하나로만 센다. 카피바라 등 다른 콜라이더가 겹쳐 있으면 그 대상을 터치한 것으로 본다.
        if (!IsBackgroundAt(worldPosition)) return;

        CurrencyManager.Instance.Add(CurrencyType.SunflowerSeed, _seedAmount);
        OnTouched?.Invoke(worldPosition);
    }

    // 터치 위치에 레이캐스트를 받는 UI가 하나라도 있으면 true. 터치·마우스 모두 같은 방식으로 판정한다.
    private bool IsOverUI(Vector2 screenPosition)
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null) return false;

        PointerEventData eventData = new PointerEventData(eventSystem) { position = screenPosition };
        _uiHits.Clear();
        eventSystem.RaycastAll(eventData, _uiHits);
        return _uiHits.Count > 0;
    }

    // 배경 콜라이더만 있을 때 true. 배경 위에 다른 콜라이더가 겹쳐 있으면 그쪽이 맨 위 대상이다.
    private bool IsBackgroundAt(Vector2 worldPosition)
    {
        Collider2D[] hits = Physics2D.OverlapPointAll(worldPosition);
        bool hasBackground = false;
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] != _collider) return false;

            hasBackground = true;
        }

        return hasBackground;
    }
}
