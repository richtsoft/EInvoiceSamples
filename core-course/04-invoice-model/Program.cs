// Core course, lesson 4 — the invoice model: fill an InvoiceModel, pick a profile, create the XML, read one verdict.

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany.Zugferd;

var suite = new EInvoiceSuite();

// <snippet:l4-profile>
var settings = new CreateSettings(EInvoiceProfiles.En16931);
// </snippet>

// <snippet:l4-create-xml>
CreateResult complete = suite.CreateXml(Invoice(), settings);
// </snippet>
Report("Complete invoice", complete);

// <snippet:l4-remove-vat>
InvoiceModel withoutVat = Invoice();
withoutVat.VatBreakdowns.Clear();
// </snippet>
Report("Without VAT breakdown", suite.CreateXml(withoutVat, settings));

return complete.IsValid ? 0 : 1;

static void Report(string title, CreateResult result)
{
    // <snippet:l4-report>
    Console.WriteLine($"=== {title}");
    Console.WriteLine($"{(result.IsValid ? "valid" : "not valid")}, {(result.IsWritten ? "written" : "nothing written")}");
    foreach (Finding finding in result.Findings)
    {
        string where = finding.Location is null ? string.Empty : $" at {finding.Location}";
        Console.WriteLine($"  [{finding.Severity}] {finding.Id}{where}");
    }
    if (!result.IsWritten) Console.WriteLine($"  summary: {result.Summary}");
    Console.WriteLine();
    // </snippet>
}

// <snippet:l4-model>
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0104",
        IssueDate = new DateOnly(2026, 9, 22),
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
        PaymentTerms = { new PaymentTerms { DueDate = new DateOnly(2026, 10, 6) } },
        MonetarySummation = new MonetarySummation
        {
            LineTotalAmount = 1000.00m,
            TaxBasisTotalAmount = 1000.00m,
            TaxTotalAmount = 190.00m,
            GrandTotalAmount = 1190.00m,
            DuePayableAmount = 1190.00m
        }
    };

    invoice.Lines.Add(new InvoiceLine
    {
        Id = "1", ItemName = "Beratung", Quantity = 10m, QuantityUnitCode = "HUR",
        NetPrice = 100m, NetAmount = 1000m, Taxes = { new LineTax { CategoryCode = "S", Rate = 19m } }
    });
    invoice.VatBreakdowns.Add(new VatBreakdown
    {
        BasisAmount = 1000m, CalculatedAmount = 190m, RateApplicablePercent = 19m, CategoryCode = "S"
    });
    invoice.PaymentMeans.Add(new PaymentMeans
    {
        TypeCode = "58", CreditTransferAccount = new FinancialAccount { Iban = "DE02120300000000202051" }
    });

    return invoice;
}
// </snippet>
