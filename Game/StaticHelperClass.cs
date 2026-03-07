using Godot;
using System;

public static class StaticHelperClass
{
    public static readonly Random Random = new();

    public static int GetIntBetween(int atLeast, int atMost)
    {
        return Random.Next(atLeast, atMost + 1);
    }

    public static float GetFloatBetween(float atLeast, float atMost)
    {
        var random = Random.NextDouble();
        var calculated = Mathf.Lerp(atMost, atLeast, random);
        return (float)calculated;
    }

    public static void ShuffleList<T>(Span<T> list)
    {
        Random.Shared.Shuffle(list);
    }
}
