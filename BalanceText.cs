using System.Globalization;

namespace GoldAndSupplies;

internal static class BalanceText
{
    internal static string Format(int? balance) =>
        balance is >= 0 ? balance.Value.ToString("N0", CultureInfo.InvariantCulture) : "--";
}
