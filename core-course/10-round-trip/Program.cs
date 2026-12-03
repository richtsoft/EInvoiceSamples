// Core course, lesson 10 — checking your own invoice: create it, import it again from memory, compare field by field.

using System.Globalization;
using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany.Zugferd;

var suite = new EInvoiceSuite();
var settings = new CreateSettings(EInvoiceProfiles.En16931);
InvoiceModel model = CalculatedInvoice();   // the model that goes in, kept for the comparison

// <snippet:l10-create>
CreateResult created = suite.CreateXml(CalculatedInvoice(), settings);
// </snippet>

// <snippet:l10-import>
ReadResult imported = suite.Read(created.Bytes.ToArray());
// </snippet>

// <snippet:l10-verdict>
Console.WriteLine($"created: {(created.IsValid ? "valid" : "not valid")}");
Console.WriteLine($"imported: {(imported.IsValid ? "valid" : "not valid")}");
// </snippet>
if (!created.IsValid || imported.Invoice is not { } back)
{
    Console.Error.WriteLine("Unexpected: the created invoice is not valid or the import holds no invoice.");
    foreach (Finding finding in created.Findings.Concat(imported.Findings))
    {
        Console.Error.WriteLine($"  [{finding.Severity}] {finding.Id}");
    }
    return 1;
}

// <snippet:l10-compare>
// model = what went in (CalculatedInvoice()), back = imported.Invoice.
bool Same(string name, object? written, object? read)
{
    bool same = Equals(written, read);
    Console.WriteLine(same
        ? $"  {name}: same"
        : string.Create(CultureInfo.InvariantCulture, $"  {name}: DIFFERENT ({written} / {read})"));
    return same;
}

bool allSame = Same("invoice number", model.InvoiceNumber, back.InvoiceNumber)
    & Same("invoice date", model.IssueDate, back.IssueDate)
    & Same("seller", model.Seller?.Name, back.Seller?.Name)
    & Same("buyer", model.Buyer?.Name, back.Buyer?.Name)
    & Same("number of lines", model.Lines.Count, back.Lines.Count)
    & Same("number of VAT breakdowns", model.VatBreakdowns.Count, back.VatBreakdowns.Count)
    & Same("net total (BT-109)", model.MonetarySummation?.TaxBasisTotalAmount, back.MonetarySummation?.TaxBasisTotalAmount)
    & Same("grand total (BT-112)", model.MonetarySummation?.GrandTotalAmount, back.MonetarySummation?.GrandTotalAmount)
    & Same("amount due (BT-115)", model.MonetarySummation?.DuePayableAmount, back.MonetarySummation?.DuePayableAmount);
// </snippet>

Console.WriteLine(allSame ? "round trip: ok" : "round trip: differences");
return allSame ? 0 : 1;

// The invoice of lesson 5 the way "the customer calculates", with a delivery date and a number of its own.
static InvoiceModel CalculatedInvoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0110",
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
        NetPrice = 100m, NetAmount = 1000m, Taxes = { new LineTax { CategoryCode = "S", Rate = 19m } }
    });
    invoice.PaymentMeans.Add(new PaymentMeans
    {
        TypeCode = "58", CreditTransferAccount = new FinancialAccount { Iban = "DE02120300000000202051" }
    });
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
