// Case study: small business under section 19 UStG — VAT category E with the exemption reason, tax number instead of a VAT ID (EN 16931);
// the same invoice without the seller identifier is rejected on purpose (BR-CO-26).

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany;
using static System.FormattableString;

const string ExemptionReason = "Kein Ausweis von Umsatzsteuer, da Kleinunternehmer gemäß § 19 UStG";

var suite = new EInvoiceSuite();
InvoiceModel invoice = Invoice();

// <snippet:small-business-seller>
invoice.Seller = new Party
{
    Name = "Grafikbuero Lindner",
    PostalAddress = new PostalAddress
    {
        StreetName = "Musterstraße 3", PostalZone = "10115", CityName = "Berlin", CountryCode = "DE"
    },
    TaxRegistration = new TaxRegistration { TaxRegistrationIdentifier = "12/345/67890" },   // tax number (BT-32), no VAT ID
    Identifiers = { new PartyIdentifier { Identifier = "GL-0001" } }                         // seller identifier (BT-29)
};
// </snippet>

// <snippet:small-business-exemption>
invoice.Lines[0].Taxes.Add(new LineTax { CategoryCode = "E", Rate = 0m });   // exempt (BT-151, BT-152)
invoice.VatBreakdowns.Add(new VatBreakdown
{
    CategoryCode = "E", RateApplicablePercent = 0m,
    ExemptionReason = ExemptionReason                                         // BT-120; the suite calculates the amounts of this row
});
// </snippet>

// <snippet:small-business-runs>
var settings = new CreateSettings(EInvoiceProfiles.En16931) { CalculateMissing = true };
CreateResult complete = suite.CreateXml(invoice, settings);
Report("Small business, EN 16931", complete);
ReadResult? imported = complete.IsWritten ? suite.Read(complete.Bytes.ToArray()) : null;
InvoiceModel? received = imported?.Invoice;
MonetarySummation? totals = received?.MonetarySummation;
Console.WriteLine(Invariant($"imported: VAT {totals?.TaxTotalAmount:N2}, gross {totals?.GrandTotalAmount:N2} EUR"));
bool reasonBack = received?.VatBreakdowns.FirstOrDefault()?.ExemptionReason == ExemptionReason;
Console.WriteLine($"imported: exemption reason present: {(reasonBack ? "yes" : "no")}");
Console.WriteLine();

invoice.Seller.Identifiers.Clear();   // without the seller identifier (BT-29)
CreateResult withoutIdentifier = suite.CreateXml(invoice, settings);
Report("Small business without seller identifier, EN 16931", withoutIdentifier);
// </snippet>

bool asExpected = complete.IsValid && complete.Findings.Count == 0 && imported?.IsValid == true && reasonBack
    && totals?.TaxTotalAmount == 0.00m && totals.GrandTotalAmount == 1000.00m
    && !withoutIdentifier.IsValid && !withoutIdentifier.IsWritten
    && withoutIdentifier.Findings.Count == 1 && withoutIdentifier.Findings[0] is { Id: "FX-EN-BR-CO-26", IsError: true, Location: not null };
return asExpected ? 0 : 1;

// <snippet:small-business-report>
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

// A logo design for Beispielkaeufer AG; the seller is set above. The suite calculates the amounts. All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "GL-2026-0042",
        IssueDate = new DateOnly(2026, 10, 1),
        InvoiceTypeCode = "380",
        InvoiceCurrencyCode = "EUR",
        Buyer = new Party
        {
            Name = "Beispielkaeufer AG",
            PostalAddress = new PostalAddress
            {
                StreetName = "Marktplatz 5", PostalZone = "80331", CityName = "Muenchen", CountryCode = "DE"
            }
        },
        PaymentTerms = { new PaymentTerms { DueDate = new DateOnly(2026, 10, 15) } },
        Notes = { new InvoiceNote { Content = "DEMO - fictitious invoice." } },
        Delivery = new Delivery { ActualDeliveryDate = new DateOnly(2026, 9, 28) }
    };

    invoice.Lines.Add(new InvoiceLine
    {
        Id = "1", ItemName = "Logo-Entwurf", Quantity = 1m, QuantityUnitCode = "C62", NetPrice = 1000m
    });
    invoice.PaymentMeans.Add(new PaymentMeans
    {
        TypeCode = "58", CreditTransferAccount = new FinancialAccount { Iban = "DE02120300000000202051" }
    });

    return invoice;
}
