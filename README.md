# Gold and Supplies

A transparent ExileCore2 overlay showing your current gold and Conquerors supplies. It reads the balances from ExileCore2 and does not automate gameplay.

## Install

Clone this repository into your ExileCore2 `Plugins\Source\GoldAndSupplies` directory and restart ExileCore2. Enable **Gold and Supplies** in its plugin settings.

The overlay is locked and click-through by default. To move it, turn off **Lock overlay**, drag it, and turn the lock back on. Adjust **Font size (pixels)** to suit your display; the default is 36 pixels for 4K. The overlay uses ExileCore2's active font, so it follows your host font configuration.

Balances are shown while in game. `--` means a balance is unavailable; supplies depend on the Conquerors data exposed by your installed ExileCore2 version. Zero is shown as `0`.

## Build

Build with .NET 10 and point `exileCore2Package` at the directory containing your ExileCore2 DLLs:

```powershell
dotnet build -p:exileCore2Package="C:\path\to\ExileCore2"
```
