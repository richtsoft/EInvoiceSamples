// Core course, lesson 5 — who calculates? The suite (CalculateMissing) or the customer; and one cent off.

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany.Zugferd;

var suite = new EInvoiceSuite();
var settings = new CreateSettings(EInvoiceProfiles.En16931);

// <snippet:l5-suite-calculates>
var calculating = new CreateSettings(EInvoiceProfiles.En16931) { CalculateMissing = true };
CreateResult suiteCalculates = suite.CreateXml(EnteredInvoice(), calculating);
// </snippet>
Report("A) The suite calculates", suiteCalculates);

// <snippet:l5-cent-off>
InvoiceModel centOff = CalculatedInvoice();
centOff.MonetarySummation!.GrandTotalAmount += 0.01m;
centOff.MonetarySummation.DuePayableAmount += 0.01m;
// </snippet>
Report("B) The customer calculates, one cent off", suite.CreateXml(centOff, settings));

CreateResult customerCalculates = suite.CreateXml(CalculatedInvoice(), settings);
Report("C) The customer calculates correctly", customerCalculates);

Report("D) Nobody calculates", suite.CreateXml(EnteredInvoice(), settings));

return suiteCalculates.IsValid && customerCalculates.IsValid ? 0 : 1;

static void Report(string title, CreateResult result)
{
    // <snippet:l5-report>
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

// <snippet:l5-entered>
static InvoiceModel EnteredInvoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0105",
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
        Delivery = new Delivery { ActualDeliveryDate = new DateOnly(2026, 9, 20) }
    };

    invoice.Lines.Add(new InvoiceLine
    {
        Id = "1", ItemName = "Beratung", Quantity = 10m, QuantityUnitCode = "HUR",
        NetPrice = 100m, Taxes = { new LineTax { CategoryCode = "S", Rate = 19m } }
    });
    invoice.PaymentMeans.Add(new PaymentMeans
    {
        TypeCode = "58", CreditTransferAccount = new FinancialAccount { Iban = "DE02120300000000202051" }
    });

    return invoice;
}
// </snippet>

// <snippet:l5-calculated>
static InvoiceModel CalculatedInvoice()
{
    InvoiceModel invoice = EnteredInvoice();
    invoice.Lines[0].NetAmount = 1000m;
    invoice.VatBreakdowns.Add(new VatBreakdown
    {
        BasisAmount = 1000m, CalculatedAmount = 190m, RateApplicablePercent = 19m, CategoryCode = "S"
    });
    invoice.MonetarySummation = new MonetarySummation
    {
        LineTotalAmount = 1000.00m,
        TaxBasisTotalAmount = 1000.00m,
        TaxTotalAmount = 190.00m,
        GrandTotalAmount = 1190.00m,
        DuePayableAmount = 1190.00m
    };
    return invoice;
}
// </snippet>
