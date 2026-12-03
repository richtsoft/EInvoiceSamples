// Core course, lesson 7 — XRechnung: change the profile, then add what XRechnung requires on top of EN 16931.

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany.Zugferd;

var suite = new EInvoiceSuite();

// <snippet:l7-profile>
var xrechnung = new CreateSettings(EInvoiceProfiles.XRechnung);
// </snippet>

// <snippet:l7-profile-info>
Console.WriteLine($"profile: {xrechnung.Profile.DisplayName}, BT-24 {xrechnung.Profile.SpecificationIdentifier}");
Console.WriteLine();
// </snippet>

// <snippet:l7-first-try>
Report("XRechnung, as in lesson 5", suite.CreateXml(Invoice(), xrechnung));
// </snippet>

// <snippet:l7-complete>
CreateResult completed = suite.CreateXml(ForPublicAuthority(Invoice()), xrechnung);
Report("XRechnung, completed", completed);
// </snippet>

return completed.IsValid ? 0 : 1;

static void Report(string title, CreateResult result)
{
    // <snippet:l7-report>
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

// <snippet:l7-additions>
static InvoiceModel ForPublicAuthority(InvoiceModel invoice)
{
    invoice.BuyerReferences.Add(new BuyerReference { Identifier = "991-12345-67" });   // Leitweg-ID (BT-10)
    invoice.Seller!.Contacts.Add(new TradeContact
    {
        Name = "Erika Mustermann", PhoneNumber = "+49 30 23125001", Email = "rechnung@mueller-soehne.example"
    });
    invoice.Seller.ElectronicAddress = new ElectronicAddress
    {
        SchemeIdentifier = "EM", Value = "rechnung@mueller-soehne.example"
    };
    invoice.Buyer!.ElectronicAddress = new ElectronicAddress
    {
        SchemeIdentifier = "EM", Value = "eingang@bezirksamt-beispielstadt.example"
    };
    return invoice;
}
// </snippet>

// The calculated invoice of lesson 5, now to a public authority. All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0107",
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
            Name = "Bezirksamt Beispielstadt",
            PostalAddress = new PostalAddress
            {
                StreetName = "Rathausplatz 1", PostalZone = "10178", CityName = "Berlin", CountryCode = "DE"
            }
        },
        PaymentTerms = { new PaymentTerms { DueDate = new DateOnly(2026, 10, 6) } },
        Delivery = new Delivery { ActualDeliveryDate = new DateOnly(2026, 9, 20) },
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
