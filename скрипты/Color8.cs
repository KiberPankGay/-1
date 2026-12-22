using UnityEngine;

public enum Color8
{
    Red8,
    Green8,
    Blue8
}

public enum Dir8
{
    Up8,
    Right8,
    Down8,
    Left8
}

public static class Color8Ext
{
    public static Color ToColor8(this Color8 c8)
    {
        switch (c8)
        {
            case Color8.Red8: return new Color(1f, 0.15f, 0.15f, 1f);
            case Color8.Green8: return new Color(0.15f, 1f, 0.25f, 1f);
            case Color8.Blue8: return new Color(0.25f, 0.5f, 1f, 1f);
            default: return Color.white;
        }
    }

    public static Vector2 ToVector8(this Dir8 d8)
    {
        switch (d8)
        {
            case Dir8.Up8: return Vector2.up;
            case Dir8.Right8: return Vector2.right;
            case Dir8.Down8: return Vector2.down;
            case Dir8.Left8: return Vector2.left;
            default: return Vector2.right;
        }
    }
}