using UnityEngine;

public class Capybara : MonoBehaviour
{
    public void Click()
    {
    }

    public void Hit(double damage)
    {
        Debug.Log($"capybara hit! damage: {damage}");
        GameManager.Instance.AddGold(damage);
    }
}