// Case study: service period — a billing period for the invoice (BG-14) and one per line (BG-26), without a delivery date (EN 16931).

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany;
using static System.FormattableString;

var suite = new EInvoiceSuite();
InvoiceModel invoice = Invoice();

// <snippet:service-period-invoice>
invoice.BillingPeriod = new BillingPeriod
{
    StartDate = new DateOnly(2026, 9, 1), EndDate = new DateOnly(2026, 9, 30)   // billing period (BG-14: BT-73, BT-74)
};
// </snippet>

// <snippet:service-period-lines>
invoice.Lines[0].LinePeriod = new BillingPeriod { StartDate = new DateOnly(2026, 9, 1), EndDate = new DateOnly(2026, 9, 30) };   // BG-26
invoice.Lines[1].LinePeriod = new BillingPeriod { StartDate = new DateOnly(2026, 9, 7), EndDate = new DateOnly(2026, 9, 11) };   // BG-26
// </snippet>

// <snippet:service-period-create>
var settings = new CreateSettings(EInvoiceProfiles.En16931) { CalculateMissing = true };
CreateResult created = suite.CreateXml(invoice, settings);
Report("Service period, EN 16931", created);

ReadResult? imported = created.IsWritten ? suite.Read(created.Bytes.ToArray()) : null;
InvoiceModel? received = imported?.Invoice;
if (received?.BillingPeriod is not { } period) return 1;
Console.WriteLine(Invariant($"imported: period {period.StartDate:yyyy-MM-dd} to {period.EndDate:yyyy-MM-dd}"));
for (int i = 0; i < received.Lines.Count; i++)
{
    BillingPeriod? line = received.Lines[i].LinePeriod;
    Console.WriteLine(Invariant($"imported: line {i + 1} period {line?.StartDate:yyyy-MM-dd} to {line?.EndDate:yyyy-MM-dd}"));
}
// </snippet>

bool asExpected = created.IsValid && imported?.IsValid == true
    && created.Findings.Count == 1 && created.Findings[0] is { Id: "FX-EN-PEPPOL-EN16931-R008", Location: not null }
    && period.StartDate == new DateOnly(2026, 9, 1) && period.EndDate == new DateOnly(2026, 9, 30)
    && received.Lines.Count == 2
    && received.Lines[0].LinePeriod?.StartDate == new DateOnly(2026, 9, 1) && received.Lines[0].LinePeriod?.EndDate == new DateOnly(2026, 9, 30)
    && received.Lines[1].LinePeriod?.StartDate == new DateOnly(2026, 9, 7) && received.Lines[1].LinePeriod?.EndDate == new DateOnly(2026, 9, 11);
return asExpected ? 0 : 1;

// <snippet:service-period-report>
static void Report(string title, CreateResult result)
{
    Console.WriteLine($"=== {title}");
    Console.WriteLine($"{(result.IsValid ? "valid" : "not valid")}, {(result.IsWritten ? "written" : "nothing written")}");
    foreach (Finding finding in result.Findings)
    {
        string where = finding.Location is null ? string.Empty : $" at {finding.Location}";
        Console.WriteLine($"  [{finding.Severity}] {finding.Id}{where}");
    }
}
// </snippet>

// IT support for September and a training week; no single delivery date and no deliver-to address.
// The suite calculates the amounts. All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0150",
        IssueDate = new DateOnly(2026, 10, 1),
        InvoiceTypeCode = "380",
        InvoiceCurrencyCode = "EUR",
        Seller = new Party
        {
            Name = "Mueller & Soehne GmbH",
            PostalAddress = new PostalAddress
            {
                StreetName = "Hauptstrasse 1", PostalZone = "10115", CityName = "Berlin", CountryCode = "DE"
            },
            TaxRegistration = new TaxRegistration { VatIdentifier = "DE123456789" }
        },
        Buyer = new Party
        {
            Name = "Beispielkaeufer AG",
            PostalAddress = new PostalAddress
            {
                StreetName = "Marktplatz 5", PostalZone = "80331", CityName = "Muenchen", CountryCode = "DE"
            }
        },
        PaymentTerms = { new PaymentTerms { DueDate = new DateOnly(2026, 10, 15) } },
        Notes = { new InvoiceNote { Content = "DEMO - fictitious invoice." } }
    };

    invoice.Lines.Add(new InvoiceLine
    {
        Id = "1", ItemName = "IT-Betreuung September", Quantity = 1m, QuantityUnitCode = "C62",
        NetPrice = 800m, Taxes = { new LineTax { CategoryCode = "S", Rate = 19m } }
    });
    invoice.Lines.Add(new InvoiceLine
    {
        Id = "2", ItemName = "Schulung", Quantity = 1m, QuantityUnitCode = "C62",
        NetPrice = 1200m, Taxes = { new LineTax { CategoryCode = "S", Rate = 19m } }
    });
    invoice.PaymentMeans.Add(new PaymentMeans
    {
        TypeCode = "58", CreditTransferAccount = new FinancialAccount { Iban = "DE02120300000000202051" }
    });

    return invoice;
}
