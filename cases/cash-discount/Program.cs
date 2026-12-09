// Case study: cash discount — the XRechnung notation in the payment terms (BT-20), once correct and once without
// the closing line break, which XRechnung rejects on purpose (BR-DE-18).

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany;
using static System.FormattableString;

var suite = new EInvoiceSuite();
InvoiceModel invoice = Invoice();

// <snippet:cash-discount-terms>
invoice.PaymentTerms.Add(new PaymentTerms
{
    DueDate = new DateOnly(2026, 11, 11),
    Description = "#SKONTO#TAGE=14#PROZENT=2.00#\n"   // 2 % within 14 days (BT-20), the line break belongs to it
});
// </snippet>

// <snippet:cash-discount-runs>
var settings = new CreateSettings(EInvoiceProfiles.XRechnung) { CalculateMissing = true };
CreateResult withLineBreak = suite.CreateXml(invoice, settings);
invoice.PaymentTerms[0].Description = "#SKONTO#TAGE=14#PROZENT=2.00#";   // the same line without the closing line break
CreateResult withoutLineBreak = suite.CreateXml(invoice, settings);
// </snippet>

Report("Cash discount with line break, XRechnung", withLineBreak);
InvoiceModel? received = withLineBreak.IsWritten ? suite.Read(withLineBreak.Bytes.ToArray()).Invoice : null;
if (received is null) return 1;
ShowImport(received);
Console.WriteLine();
Report("Cash discount without line break, XRechnung", withoutLineBreak);

bool asExpected = withLineBreak.IsValid && withLineBreak.Findings.Count == 0
    && received.PaymentTerms[0].Description == "#SKONTO#TAGE=14#PROZENT=2.00#\n"
    && received.MonetarySummation?.DuePayableAmount == 1190.00m
    && !withoutLineBreak.IsValid && !withoutLineBreak.IsWritten && withoutLineBreak.Findings.Count == 1 && withoutLineBreak.Findings[0].Id == "BR-DE-18";
return asExpected ? 0 : 1;

// <snippet:cash-discount-report>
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

static void ShowImport(InvoiceModel invoice)
{
    Console.WriteLine($"imported: payment terms {invoice.PaymentTerms[0].Description?.Replace("\n", "\\n")}");
    Console.WriteLine(Invariant($"imported: amount due {invoice.MonetarySummation?.DuePayableAmount:N2} EUR"));
}
// </snippet>

// Ten consulting hours to a public authority, as an XRechnung with the additions of the core course
// (Leitweg-ID, seller contact, electronic addresses); the suite calculates the amounts. All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0145",
        IssueDate = new DateOnly(2026, 10, 12),
        InvoiceTypeCode = "380",
        InvoiceCurrencyCode = "EUR",
        Seller = new Party
        {
            Name = "Mueller & Soehne GmbH",
            PostalAddress = new PostalAddress
            {
                StreetName = "Hauptstrasse 1", PostalZone = "10115", CityName = "Berlin", CountryCode = "DE"
            },
            TaxRegistration = new TaxRegistration { VatIdentifier = "DE123456789" },
            Contacts =
            {
                new TradeContact
                {
                    Name = "Erika Mustermann", PhoneNumber = "+49 30 23125001", Email = "rechnung@mueller-soehne.example"
                }
            },
            ElectronicAddress = new ElectronicAddress { SchemeIdentifier = "EM", Value = "rechnung@mueller-soehne.example" }
        },
        Buyer = new Party
        {
            Name = "Bezirksamt Beispielstadt",
            PostalAddress = new PostalAddress
            {
                StreetName = "Rathausplatz 1", PostalZone = "10178", CityName = "Berlin", CountryCode = "DE"
            },
            ElectronicAddress = new ElectronicAddress
            {
                SchemeIdentifier = "EM", Value = "eingang@bezirksamt-beispielstadt.example"
            }
        },
        BuyerReferences = { new BuyerReference { Identifier = "991-12345-67" } },   // Leitweg-ID (BT-10)
        Notes = { new InvoiceNote { Content = "DEMO - fictitious invoice." } },
        Delivery = new Delivery { ActualDeliveryDate = new DateOnly(2026, 10, 9) }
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
