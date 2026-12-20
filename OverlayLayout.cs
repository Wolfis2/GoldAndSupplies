using System;
using System.Numerics;

namespace GoldAndSupplies;

internal static class OverlayLayout
{
    internal static Vector2 ClampPosition(Vector2 position, Vector2 screen, Vector2 size) =>
        new(Math.Clamp(position.X, 0, Math.Max(0, screen.X - size.X)),
            Math.Clamp(position.Y, 0, Math.Max(0, screen.Y - size.Y)));
}
