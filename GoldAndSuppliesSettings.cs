using ExileCore2.Shared.Attributes;
using ExileCore2.Shared.Interfaces;
using ExileCore2.Shared.Nodes;

namespace GoldAndSupplies;

public sealed class GoldAndSuppliesSettings : ISettings
{
    public ToggleNode Enable { get; set; } = new(true);

    [Menu("Lock overlay", "Unlock to drag the overlay, then lock it to make it click-through.")]
    public ToggleNode LockOverlay { get; set; } = new(true);

    [Menu("Font size (pixels)", "The default is designed for 4K. Adjust to suit your screen.")]
    public RangeNode<int> FontSize { get; set; } = new(36, 16, 96);

    public int PositionX { get; set; } = 60;
    public int PositionY { get; set; } = 180;
}
