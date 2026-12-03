// Quickstart 3 — import a received e-invoice and validate it: one call, one verdict.

using System.Globalization;
using Richtsoft.EInvoice;

string path = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "inbox", "invoice-cii.xml");

// <snippet:qs-import>
ReadResult result = new EInvoiceSuite().ReadFile(path);
// </snippet>

// <snippet:qs-imported-invoice>
if (result.Invoice is { } invoice)
{
    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
        $"imported: {invoice.InvoiceNumber} of {invoice.IssueDate:yyyy-MM-dd}, " +
        $"{invoice.Seller?.Name} to {invoice.Buyer?.Name}, " +
        $"{invoice.MonetarySummation?.GrandTotalAmount:N2} {invoice.InvoiceCurrencyCode}"));
}
else
{
    Console.WriteLine("no invoice imported - the reason is a finding:");
}
// </snippet>

// <snippet:qs-import-verdict>
Console.WriteLine($"Validation {result.Profile?.DisplayName ?? "unknown"}: {(result.IsValid ? "valid" : "not valid")}");
foreach (Finding finding in result.Findings)
{
    string where = finding.Location is null ? string.Empty : $" at {finding.Location}";
    Console.WriteLine($"  [{finding.Severity}] {finding.Id}{where}: {finding.Message}");
}
foreach (var discarded in result.Details?.Discarded ?? [])
{
    Console.WriteLine($"  discarded: {discarded.Path}: {discarded.Reason}");
}
// </snippet>
return result.Invoice is null ? 1 : 0;
