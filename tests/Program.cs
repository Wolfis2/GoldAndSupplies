using System;
using System.Numerics;
using GoldAndSupplies;

static void Equal<T>(T expected, T actual)
{
    if (!Equals(expected, actual))
        throw new Exception($"Expected {expected}; got {actual}");
}

Equal("--", BalanceText.Format(null));
Equal("--", BalanceText.Format(-1));
Equal("0", BalanceText.Format(0));
Equal("1,234,567", BalanceText.Format(1234567));
Equal(new Vector2(100, 200), OverlayLayout.ClampPosition(new Vector2(100, 200), new Vector2(3840, 2160), new Vector2(400, 100)));
Equal(new Vector2(1520, 980), OverlayLayout.ClampPosition(new Vector2(3700, 2100), new Vector2(1920, 1080), new Vector2(400, 100)));
Equal(Vector2.Zero, OverlayLayout.ClampPosition(new Vector2(-5, -10), new Vector2(1920, 1080), new Vector2(400, 100)));
Equal(Vector2.Zero, OverlayLayout.ClampPosition(new Vector2(10, 10), new Vector2(100, 50), new Vector2(400, 100)));
Console.WriteLine("All balance and layout tests passed.");
