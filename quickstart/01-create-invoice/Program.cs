// Quickstart 1 — create an e-invoice: invoice model -> hybrid PDF (EN 16931), the suite calculates the amounts.

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany.Zugferd;
using Richtsoft.Renderer.Core.Fonts;

// <snippet:qs-font>
RsFontFamily font = RsFontFamily.FromFiles(
    Path.Combine(AppContext.BaseDirectory, "LiberationSans-Regular.ttf"),
    Path.Combine(AppContext.BaseDirectory, "LiberationSans-Bold.ttf"));
// </snippet>

// <snippet:qs-create-pdf>
var settings = new CreateSettings(EInvoiceProfiles.En16931) { Font = font, CalculateMissing = true };
CreateResult result = await new EInvoiceSuite().CreatePdfAsync(Invoice(), settings);
// </snippet>

// <snippet:qs-verdict>
Console.WriteLine($"Validation {settings.Profile.DisplayName}: {(result.IsValid ? "valid" : "not valid")}");
foreach (Finding finding in result.Findings)
{
    Console.WriteLine($"  [{finding.Severity}] {finding.Id}: {finding.Message}");
}
// </snippet>

// <snippet:qs-save>
const string pdfPath = "invoice.pdf";
if (!result.SaveAs(pdfPath))
{
    Console.WriteLine($"not written: {result.Summary}");
    return 1;
}
Console.WriteLine($"written: {pdfPath} (attachment {result.Details?.AttachmentName})");
// </snippet>
return result.IsValid ? 0 : 1;

// Only what a person types in: no line amount, no totals, no VAT breakdown — CalculateMissing enters them.
// All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0101",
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
        Notes = { new InvoiceNote { Content = "DEMO - fictitious invoice. Payable within 14 days." } },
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
