using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Osnovica;

public static class Calculator
{
    private static readonly CultureInfo Croatian = new("hr-HR", false);
    private static readonly Regex Amount = new(
        @"\A(?:[0-9]+(?:[.,][0-9]{1,2})?|[1-9][0-9]{0,2}(?:\.[0-9]{3})+,[0-9]{1,2})\z",
        RegexOptions.NonBacktracking);

    public static (decimal? Value, string Error) Calculate(string input, int? rate)
    {
        string text = input.Trim();
        if (text.Length == 0) return (null, "");
        if (text.EndsWith('€')) text = text[..^1].TrimEnd();
        if (text.StartsWith('-')) return (null, "Iznos ne može biti negativan.");
        if (text.Length > 64) return (null, "Iznos je predug.");
        if (!Amount.IsMatch(text))
            return (null, "Upišite iznos s najviše dvije decimale, npr. 113,50.");

        if (text.Contains(',')) text = text.Replace(".", "").Replace(',', '.');
        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var gross) || gross > 999_999_999_999.99m)
            return (null, "Najveći iznos je 999.999.999.999,99 €.");

        decimal? divisor = rate switch { 5 => 1.05m, 13 => 1.13m, _ => null };
        return divisor.HasValue
            ? (Math.Round(gross / divisor.Value, 2, MidpointRounding.AwayFromZero), "")
            : (null, "");
    }

    public static string Format(decimal value) => value.ToString("N2", Croatian) + " €";
}
