// Case study: invoice with an attachment — one supporting document (BG-24) with the file embedded, as a hybrid PDF (EN 16931).

using System.Text;
using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany;
using Richtsoft.Renderer.Core.Fonts;

var suite = new EInvoiceSuite();
InvoiceModel invoice = Invoice();
byte[] timesheet = Encoding.UTF8.GetBytes(
    "date;hours;task\n2026-09-14;4;Workshop\n2026-09-15;3;Concept\n2026-09-16;3;Review\n");   // created here, fictitious

// <snippet:attachment-document>
invoice.AdditionalSupportingDocuments.Add(new AdditionalSupportingDocument
{
    Reference = "TS-2026-09",                                // BT-122
    Description = "Stundennachweis September 2026",          // BT-123
    AttachmentContent = timesheet,                           // BT-125
    AttachmentMimeCode = "text/csv",                         // BT-125-1
    AttachmentFilename = "timesheet-2026-09.csv"             // BT-125-2
});
// </snippet>

RsFontFamily font = RsFontFamily.FromFiles(
    Path.Combine(AppContext.BaseDirectory, "LiberationSans-Regular.ttf"),
    Path.Combine(AppContext.BaseDirectory, "LiberationSans-Bold.ttf"));

// <snippet:attachment-create>
var settings = new CreateSettings(EInvoiceProfiles.En16931) { Font = font, CalculateMissing = true };
CreateResult created = await suite.CreatePdfAsync(invoice, settings);
ReadResult? imported = created.IsWritten ? suite.Read(created.Bytes.ToArray()) : null;
InvoiceModel? received = imported?.Invoice;
// </snippet>

Report("Invoice with attachment, EN 16931, hybrid PDF", created);
if (received is null) return 1;
ShowAttachments(received, timesheet);

AdditionalSupportingDocument? document = received.AdditionalSupportingDocuments.FirstOrDefault();
bool asExpected = created.IsValid && created.Findings.Count == 0 && imported?.IsValid == true
    && received.AdditionalSupportingDocuments.Count == 1
    && document?.Reference == "TS-2026-09" && document.Description == "Stundennachweis September 2026"
    && document.AttachmentFilename == "timesheet-2026-09.csv" && document.AttachmentMimeCode == "text/csv"
    && document.AttachmentContent is { } content && content.AsSpan().SequenceEqual(timesheet);
return asExpected ? 0 : 1;

// <snippet:attachment-report>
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

static void ShowAttachments(InvoiceModel invoice, byte[] sent)
{
    Console.WriteLine($"imported: {invoice.AdditionalSupportingDocuments.Count} attachment(s)");
    foreach (AdditionalSupportingDocument document in invoice.AdditionalSupportingDocuments)
    {
        bool same = document.AttachmentContent is { } content && content.AsSpan().SequenceEqual(sent);
        Console.WriteLine($"imported: {document.Reference} {document.AttachmentFilename} ({document.AttachmentMimeCode}), content same: {(same ? "yes" : "no")}");
    }
}
// </snippet>

// Ten consulting hours; the timesheet goes with the invoice. The suite calculates the amounts. All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0160",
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
        Notes = { new InvoiceNote { Content = "DEMO - fictitious invoice." } },
        Delivery = new Delivery { ActualDeliveryDate = new DateOnly(2026, 9, 16) }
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
