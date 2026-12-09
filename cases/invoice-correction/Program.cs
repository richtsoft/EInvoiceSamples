// Case study: invoice correction — invoice type 384 replaces a wrong invoice (XRechnung), once with and once without the reference.

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Core.Validation;
using Richtsoft.EInvoice.Germany;
using static System.FormattableString;

var suite = new EInvoiceSuite();

// <snippet:invoice-correction-type>
InvoiceModel correction = Invoice();
correction.InvoiceTypeCode = "384";   // corrected invoice (BT-3)
correction.PrecedingInvoiceReferences.Add(new PrecedingInvoiceReference
{
    Reference = "RE-2026-0104", IssueDate = new DateOnly(2026, 9, 22)   // the wrong invoice (BT-25, BT-26)
});
// </snippet>

// <snippet:invoice-correction-runs>
var settings = new CreateSettings(EInvoiceProfiles.XRechnung) { CalculateMissing = true };
CreateResult withReference = suite.CreateXml(correction, settings);
correction.PrecedingInvoiceReferences.Clear();
CreateResult withoutReference = suite.CreateXml(correction, settings);
// </snippet>

Report("Correction with reference, XRechnung", withReference);
InvoiceModel? received = withReference.IsWritten ? suite.Read(withReference.Bytes.ToArray()).Invoice : null;
if (received is null) return 1;
PrecedingInvoiceReference reference = received.PrecedingInvoiceReferences[0];
Console.WriteLine(Invariant($"imported: type {received.InvoiceTypeCode}, refers to {reference.Reference} of {reference.IssueDate:yyyy-MM-dd}"));
Console.WriteLine(Invariant($"imported: amount due {received.MonetarySummation?.DuePayableAmount:N2} {received.InvoiceCurrencyCode}"));
Console.WriteLine();

Report("Correction without reference, XRechnung", withoutReference);

bool asExpected = withReference.IsValid && withReference.Findings.Count == 0
    && received.InvoiceTypeCode == "384" && reference.Reference == "RE-2026-0104"
    && reference.IssueDate == new DateOnly(2026, 9, 22) && received.InvoiceCurrencyCode == "EUR"
    && received.MonetarySummation?.DuePayableAmount == 1071.00m
    && withoutReference.IsValid && withoutReference.Findings.Count == 1 && withoutReference.Findings[0].Id == "BR-DE-26"
    && withoutReference.Findings[0].Severity == RuleSeverity.Warning;
return asExpected ? 0 : 1;

// <snippet:invoice-correction-report>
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

// Nine of ten hours were worked; the corrected invoice lists the whole supply again. XRechnung to a public
// authority with the additions of the core course (Leitweg-ID, seller contact, electronic addresses).
// All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0120",
        IssueDate = new DateOnly(2026, 10, 5),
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
        PaymentTerms = { new PaymentTerms { DueDate = new DateOnly(2026, 10, 19) } },
        Notes = { new InvoiceNote { Content = "DEMO - fictitious invoice." } },
        Delivery = new Delivery { ActualDeliveryDate = new DateOnly(2026, 9, 20) }
    };

    invoice.Lines.Add(new InvoiceLine
    {
        Id = "1", ItemName = "Beratung", Quantity = 9m, QuantityUnitCode = "HUR",
        NetPrice = 100m, Taxes = { new LineTax { CategoryCode = "S", Rate = 19m } }
    });
    invoice.PaymentMeans.Add(new PaymentMeans
    {
        TypeCode = "58", CreditTransferAccount = new FinancialAccount { Iban = "DE02120300000000202051" }
    });

    return invoice;
}
