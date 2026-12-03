using UnityEngine;

public enum ClickType
{
    Manual,
    Auto,
}

public struct ClickInfo
{
    public double Damage;
    public Vector2 HitPosition;
    public ClickType ClickType;
}