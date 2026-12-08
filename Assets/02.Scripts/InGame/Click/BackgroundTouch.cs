using System;
using UnityEngine;
using UnityEngine.InputSystem;

// -Bg- 오브젝트를 터치하면 해바라기씨 하나를 지급하고, 터치한 위치를 이벤트로 알린다.
[RequireComponent(typeof(Collider2D))]
public class BackgroundTouch : MonoBehaviour
{
    [Header("지급")]
    [SerializeField] private double _seedAmount = 1;

    public event Action<Vector3> OnTouched;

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

        Vector3 worldPosition = _camera.ScreenToWorldPoint(pointer.position.ReadValue());
        worldPosition.z = 0f;

        // 카피바라 등 다른 콜라이더가 겹쳐 있어도 배경이 그 자리에 있으면 배경을 터치한 것으로 본다.
        if (!IsBackgroundAt(worldPosition)) return;

        CurrencyManager.Instance.Add(CurrencyType.SunflowerSeed, _seedAmount);
        OnTouched?.Invoke(worldPosition);
    }

    private bool IsBackgroundAt(Vector2 worldPosition)
    {
        Collider2D[] hits = Physics2D.OverlapPointAll(worldPosition);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == _collider)
            {
                return true;
            }
        }

        return false;
    }
}
