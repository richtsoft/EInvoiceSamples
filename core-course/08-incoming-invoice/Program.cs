// Core course, lesson 8 — a received invoice: import CII and UBL, read the verdict, then prescribe a profile.

using System.Globalization;
using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Germany.Zugferd;

var suite = new EInvoiceSuite();
string cii = Path.Combine(AppContext.BaseDirectory, "inbox", "invoice-cii.xml");
string ubl = Path.Combine(AppContext.BaseDirectory, "inbox", "invoice-ubl.xml");
bool allImported = true;

// A) The same invoice as CII and as UBL, judged in the profile the document names itself.
foreach (string path in new[] { cii, ubl })
{
    // <snippet:l8-import>
    ReadResult result = suite.ReadFile(path);
    // </snippet>
    allImported &= Report(Path.GetFileName(path), result);
}

// B) A public authority accepts XRechnung only: it prescribes the profile.
// <snippet:l8-force-profile>
var asXRechnung = new ReadSettings { Profile = EInvoiceProfiles.XRechnung };
ReadResult forced = suite.ReadFile(cii, asXRechnung);
// </snippet>
allImported &= Report("invoice-cii.xml as XRechnung", forced);

// Every file holds an invoice; a missing model here is unexpected.
return allImported ? 0 : 1;

static bool Report(string title, ReadResult result)
{
    Console.WriteLine($"=== {title}");
    // <snippet:l8-model>
    if (result.Invoice is { } invoice)
    {
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"imported: {invoice.InvoiceNumber} of {invoice.IssueDate:yyyy-MM-dd}, " +
            $"{invoice.Seller?.Name} to {invoice.Buyer?.Name}, " +
            $"{invoice.MonetarySummation?.GrandTotalAmount:N2} {invoice.InvoiceCurrencyCode}"));
    }
    else
    {
        Console.WriteLine("no invoice imported");
    }
    // </snippet>

    // <snippet:l8-verdict>
    Console.WriteLine($"validation {result.Profile?.DisplayName ?? "unknown"}: {(result.IsValid ? "valid" : "not valid")}");
    foreach (Finding finding in result.Findings)
    {
        string where = finding.Location is null ? string.Empty : $" at {finding.Location}";
        Console.WriteLine($"  [{finding.Severity}] {finding.Id}{where}");
    }
    // </snippet>

    // <snippet:l8-discarded>
    Console.WriteLine($"discarded: {result.Details?.Discarded.Count ?? 0} field(s)");
    // </snippet>
    Console.WriteLine();
    return result.Invoice is not null;
}
