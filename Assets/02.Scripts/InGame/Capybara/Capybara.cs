using System;
using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 움찔하며 빨갛게 번쩍인다.
public class Capybara : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    // 실제로 맞았을 때(대미지가 0보다 클 때) 클릭 정보를 알린다. 수동·자동 구분은 ClickInfo.ClickType으로 한다.
    public event Action<ClickInfo> OnHit;

    private void Awake()
    {
        // 자식(Visual)에 붙은 연출 컴포넌트를 찾아 둔다.
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Hit(ClickInfo clickInfo)
    {
        // 대미지가 0 이하면 아무것도 하지 않는다.
        if (clickInfo.Damage <= 0)
        {
            return;
        }

        // 움찔과 번쩍임 연출을 재생한다.
        foreach (var feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }

        OnHit?.Invoke(clickInfo);
    }
}