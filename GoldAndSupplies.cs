using System;
using System.Numerics;
using ExileCore2;
using Hexa.NET.ImGui;

namespace GoldAndSupplies;

public sealed class GoldAndSupplies : BaseSettingsPlugin<GoldAndSuppliesSettings>
{
    private static readonly Vector4 Gold = new(0.95f, 0.76f, 0.38f, 1f);
    private static readonly Vector4 Supplies = new(0.58f, 0.80f, 0.87f, 1f);
    private static readonly Vector4 Value = new(0.96f, 0.94f, 0.88f, 1f);
    private static readonly Vector4 Shadow = new(0f, 0f, 0f, 0.9f);
    private Vector2 _dragOrigin;
    private Vector2 _mouseOrigin;

    public override bool Initialise()
    {
        Name = "Gold and Supplies";
        CanUseMultiThreading = false;
        return true;
    }

    public override void Render()
    {
        if (!Settings.Enable || !GameController.InGame || GameController.IsLoading || GameController.Player == null)
            return;

        var server = GameController.IngameState?.ServerData;
        int? gold = server != null && server.Address != 0 ? server.Gold : null;
        var conquerors = server != null && server.Address != 0 ? server.Conquerors : null;
        int? supplies = conquerors != null && conquerors.Address != 0 ? conquerors.Supplies : null;

        DrawOverlay(BalanceText.Format(gold), BalanceText.Format(supplies));
    }

    private void DrawOverlay(string gold, string supplies)
    {
        float size = Math.Clamp(Settings.FontSize.Value, 16, 96);
        float labelSize = size * 0.48f;
        ImGui.PushFont(ImGui.GetFont(), size);
        float goldWidth = Math.Max(size * 3.2f, ImGui.CalcTextSize(gold).X);
        float suppliesWidth = Math.Max(size * 3.2f, ImGui.CalcTextSize(supplies).X);
        float gap = size * 1.1f;
        var contentSize = new Vector2(goldWidth + gap + suppliesWidth, size * 1.75f);
        var screen = ImGui.GetIO().DisplaySize;
        var position = OverlayLayout.ClampPosition(new Vector2(Settings.PositionX, Settings.PositionY), screen, contentSize + new Vector2(16, 12));
        ImGui.SetNextWindowPos(position, ImGuiCond.Always);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(8, 6));
        var flags = ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoBackground |
                    ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoMove |
                    ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoFocusOnAppearing | ImGuiWindowFlags.NoNav;
        if (Settings.LockOverlay)
            flags |= ImGuiWindowFlags.NoInputs;

        if (ImGui.Begin("Gold and Supplies###GoldAndSuppliesOverlay", flags))
        {
            var origin = ImGui.GetCursorScreenPos();
            ImGui.InvisibleButton("DragOverlay", contentSize);
            if (!Settings.LockOverlay)
            {
                if (ImGui.IsItemActivated())
                {
                    _dragOrigin = position;
                    _mouseOrigin = ImGui.GetIO().MousePos;
                }
                if (ImGui.IsItemActive() && ImGui.IsMouseDragging(ImGuiMouseButton.Left))
                {
                    var target = OverlayLayout.ClampPosition(_dragOrigin + ImGui.GetIO().MousePos - _mouseOrigin, screen, contentSize + new Vector2(16, 12));
                    Settings.PositionX = (int)target.X;
                    Settings.PositionY = (int)target.Y;
                }
                if (ImGui.IsItemDeactivated())
                    _SaveSettings();
                if (ImGui.IsItemHovered())
                    ImGui.SetTooltip("Drag to move. Lock the overlay in plugin settings when finished.");
            }

            var draw = ImGui.GetWindowDrawList();
            DrawBalance(draw, origin, labelSize, size, "GOLD", gold, Gold);
            DrawBalance(draw, origin + new Vector2(goldWidth + gap, 0), labelSize, size, "SUPPLIES", supplies, Supplies);
        }
        ImGui.End();
        ImGui.PopStyleVar();
        ImGui.PopFont();
    }

    private static unsafe void DrawBalance(ImDrawListPtr draw, Vector2 position, float labelSize, float valueSize, string label, string value, Vector4 accent)
    {
        var font = ImGui.GetFont();
        var shadow = ImGui.GetColorU32(Shadow);
        var labelPosition = position + new Vector2(0, 1);
        var valuePosition = position + new Vector2(0, labelSize + valueSize * 0.12f);
        var offset = new Vector2(1.5f, 2f);
        draw.AddText(font, labelSize, labelPosition + offset, shadow, label);
        draw.AddText(font, labelSize, labelPosition, ImGui.GetColorU32(accent), label);
        draw.AddText(font, valueSize, valuePosition + offset, shadow, value);
        draw.AddText(font, valueSize, valuePosition, ImGui.GetColorU32(Value), value);
    }
}
