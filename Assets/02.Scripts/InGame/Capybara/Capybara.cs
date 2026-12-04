using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 대미지만큼 골드를 올리고, 움찔하며 빨갛게 번쩍인다.
public class Capybara : MonoBehaviour
{
    private IFeedback[] _feedbacks;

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

        // 대미지만큼 골드를 올린다.
        CurrencyManager.Instance.Add(CurrencyType.Gold, clickInfo.Damage);

        // 움찔과 번쩍임 연출을 재생한다.
        foreach (var feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }
    }
}