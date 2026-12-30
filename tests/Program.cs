using System;
using Osnovica;

int count = 0;
void Check(string input, int? rate, string? expected, bool invalid = false)
{
    var (value, error) = Calculator.Calculate(input, rate);
    var actual = value.HasValue ? Calculator.Format(value.Value) : null;
    if (actual != expected || (error.Length > 0) != invalid)
        throw new Exception($"{input} / {rate} -> {actual} {error}, expected {expected}");
    count++;
}

Check("113,00 €", 13, "100,00 €");
Check("105,00 €", 5, "100,00 €");
Check("100,00 €", 13, "88,50 €");
Check("100,00 €", 5, "95,24 €");
Check("1.130,00 €", 13, "1.000,00 €");
Check("113.50", 13, "100,44 €");
Check("113,50", 13, "100,44 €");
Check("  1.050,0 € ", 5, "1.000,00 €");
Check("0", 5, "0,00 €");
Check("0,01", 13, "0,01 €");
Check("999.999.999.999,99", 5, "952.380.952.380,94 €");
Check(" ", 13, null);
Check("113", null, null);
Check("0", null, null);
Check("100", 25, null);
foreach (var input in new[] { "abc", "-1", "1.130", "113,555", "1,130.00", "1,",
    "1.00,10", "0.001,00", "€", "1 2", "1e3", "1000000000000", new string('9', 5000) })
    Check(input, 13, null, true);
Console.WriteLine($"{count} OK");
