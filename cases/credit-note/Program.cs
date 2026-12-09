// Case study: credit note — invoice type 381 with a reference to the invoice it refunds (EN 16931).

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany;
using static System.FormattableString;

var suite = new EInvoiceSuite();

// <snippet:credit-note-type>
InvoiceModel creditNote = Invoice();
creditNote.InvoiceTypeCode = "381";   // credit note (BT-3)
creditNote.PrecedingInvoiceReferences.Add(new PrecedingInvoiceReference
{
    Reference = "RE-2026-0104", IssueDate = new DateOnly(2026, 9, 22)   // the invoice it refers to (BT-25, BT-26)
});
// </snippet>

// <snippet:credit-note-create>
var settings = new CreateSettings(EInvoiceProfiles.En16931) { CalculateMissing = true };
CreateResult created = suite.CreateXml(creditNote, settings);
// </snippet>
Report("Credit note, EN 16931", created);
if (!created.IsValid) return 1;

// <snippet:credit-note-import>
InvoiceModel? received = suite.Read(created.Bytes.ToArray()).Invoice;
if (received is null) return 1;
PrecedingInvoiceReference reference = received.PrecedingInvoiceReferences[0];
Console.WriteLine(Invariant($"imported: type {received.InvoiceTypeCode}, refers to {reference.Reference} of {reference.IssueDate:yyyy-MM-dd}"));
Console.WriteLine(Invariant($"imported: amount due {received.MonetarySummation?.DuePayableAmount:N2} {received.InvoiceCurrencyCode}"));
// </snippet>

bool asSent = created.Findings.Count == 0
    && received.InvoiceTypeCode == "381" && reference.Reference == "RE-2026-0104"
    && reference.IssueDate == new DateOnly(2026, 9, 22)
    && received.MonetarySummation?.DuePayableAmount == 238.00m && received.InvoiceCurrencyCode == "EUR";
return asSent ? 0 : 1;

// <snippet:credit-note-report>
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

// Two of ten consulting hours of invoice RE-2026-0104 are refunded; the suite calculates the amounts.
// All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "GS-2026-0001",
        IssueDate = new DateOnly(2026, 10, 2),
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
        PaymentTerms = { new PaymentTerms { DueDate = new DateOnly(2026, 10, 16) } },
        Notes = { new InvoiceNote { Content = "DEMO - fictitious invoice." } },
        Delivery = new Delivery { ActualDeliveryDate = new DateOnly(2026, 9, 20) }
    };

    invoice.Lines.Add(new InvoiceLine
    {
        Id = "1", ItemName = "Beratung", Quantity = 2m, QuantityUnitCode = "HUR",
        NetPrice = 100m, Taxes = { new LineTax { CategoryCode = "S", Rate = 19m } }
    });
    invoice.PaymentMeans.Add(new PaymentMeans
    {
        TypeCode = "58", CreditTransferAccount = new FinancialAccount { Iban = "DE02120300000000202051" }
    });

    return invoice;
}
