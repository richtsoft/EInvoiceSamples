// Demo course "demo" — page "invoice-totals".
// This sample tests the course framework (markers, pages, package). It calls no suite API on purpose:
// it only computes the document totals of a small invoice the way EN 16931 defines them.
using System.Globalization;

// <snippet:define-lines>
// One invoice of the running case "Mueller & Soehne": three lines, two VAT rates.
var lines = new List<InvoiceLine>
{
    new("Consulting (hours)", Quantity: 12m, NetPrice: 95.00m, VatRate: 19m),
    new("Travel expenses (flat rate)", Quantity: 1m, NetPrice: 120.00m, VatRate: 19m),
    new("Reference book", Quantity: 2m, NetPrice: 39.90m, VatRate: 7m),
};
// </snippet>

// <snippet:compute-totals>
// Line net amount (BT-131) = quantity x net price, rounded to two decimals.
// VAT is computed once per rate on the sum of the line amounts (BT-116 -> BT-117), not per line.
var lineTotal = lines.Sum(l => l.LineNet);                       // BT-106
var breakdown = lines
    .GroupBy(l => l.VatRate)
    .OrderByDescending(g => g.Key)
    .Select(g => new VatBreakdown(
        Rate: g.Key,
        TaxableAmount: g.Sum(l => l.LineNet),                    // BT-116
        TaxAmount: Round(g.Sum(l => l.LineNet) * g.Key / 100m))) // BT-117
    .ToList();
var taxTotal = breakdown.Sum(b => b.TaxAmount);                  // BT-110
var grandTotal = lineTotal + taxTotal;                           // BT-112
// </snippet>

var c = CultureInfo.InvariantCulture;
Console.WriteLine("Invoice Mueller & Soehne");
foreach (var l in lines)
    Console.WriteLine(string.Format(c, "  {0,-28} {1,6:0.##} x {2,8:0.00} = {3,9:0.00}  ({4:0}%)",
        l.Name, l.Quantity, l.NetPrice, l.LineNet, l.VatRate));
Console.WriteLine(string.Format(c, "Sum of line net amounts (BT-106): {0,10:0.00}", lineTotal));
foreach (var b in breakdown)
    Console.WriteLine(string.Format(c, "VAT {0,2:0}% on {1,9:0.00} (BT-116/117): {2,10:0.00}", b.Rate, b.TaxableAmount, b.TaxAmount));
Console.WriteLine(string.Format(c, "Total VAT (BT-110):               {0,10:0.00}", taxTotal));
Console.WriteLine(string.Format(c, "Amount due (BT-112):              {0,10:0.00}", grandTotal));

// A demo must fail audibly: the expected amount due is fixed, a different result is an error.
if (grandTotal != 1584.79m)
{
    Console.Error.WriteLine($"Unexpected amount due: {grandTotal.ToString(c)}");
    return 1;
}
return 0;

static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

record InvoiceLine(string Name, decimal Quantity, decimal NetPrice, decimal VatRate)
{
    public decimal LineNet => Math.Round(Quantity * NetPrice, 2, MidpointRounding.AwayFromZero);
}

record VatBreakdown(decimal Rate, decimal TaxableAmount, decimal TaxAmount);
