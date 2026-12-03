// Core course, lesson 6 — the hybrid PDF: font, CreatePdfAsync, SaveAs/Summary, and the door to the details.

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany.Zugferd;
using Richtsoft.Renderer.Core.Fonts;

var suite = new EInvoiceSuite();

// <snippet:l6-no-font>
CreateResult withoutFont = await suite.CreatePdfAsync(
    Invoice(), new CreateSettings(EInvoiceProfiles.En16931) { CalculateMissing = true });
Report("Without a font", withoutFont);
// </snippet>

// <snippet:l6-font>
RsFontFamily font = RsFontFamily.FromFiles(
    Path.Combine(AppContext.BaseDirectory, "LiberationSans-Regular.ttf"),
    Path.Combine(AppContext.BaseDirectory, "LiberationSans-Bold.ttf"));
// </snippet>

// <snippet:l6-create-pdf>
var settings = new CreateSettings(EInvoiceProfiles.En16931) { Font = font, CalculateMissing = true };
CreateResult result = await suite.CreatePdfAsync(Invoice(), settings);
// </snippet>
Report("With a font", result);

// <snippet:l6-save>
if (!result.SaveAs("invoice-l6.pdf"))
{
    Console.WriteLine($"not saved: {result.Summary}");
    return 1;
}
Console.WriteLine("saved: invoice-l6.pdf");
// </snippet>

// <snippet:l6-details>
Console.WriteLine($"attachment: {result.Details?.AttachmentName}");
// </snippet>
return result.IsValid ? 0 : 1;

static void Report(string title, CreateResult result)
{
    // <snippet:l6-report>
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

// The entered invoice of lesson 5 with a note (BT-22); the suite calculates the amounts. All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0106",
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
