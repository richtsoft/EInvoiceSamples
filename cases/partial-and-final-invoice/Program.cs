// Case study: partial and final invoice — instalment invoice 326, final invoice 380 with two references and the amount paid (EN 16931);
// the same final invoice as XRechnung is rejected on purpose: XRechnung carries one preceding invoice only.

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany;
using static System.FormattableString;

var suite = new EInvoiceSuite();

// <snippet:partial-invoice>
InvoiceModel partial = Invoice("AR-2026-0002", new DateOnly(2026, 7, 31), "Projektleistung, 2. Abschlag", 3000.00m);
partial.InvoiceTypeCode = "326";   // partial invoice (BT-3)
// </snippet>

// <snippet:final-invoice>
InvoiceModel final = Invoice("SR-2026-0001", new DateOnly(2026, 9, 30), "Projektleistung gesamt", 10000.00m);
final.InvoiceTypeCode = "380";   // commercial invoice; construction work: 875 partial, 876 partial final, 877 final
final.PrecedingInvoiceReferences.Add(new PrecedingInvoiceReference { Reference = "AR-2026-0001", IssueDate = new DateOnly(2026, 6, 1) });
final.PrecedingInvoiceReferences.Add(new PrecedingInvoiceReference { Reference = "AR-2026-0002", IssueDate = new DateOnly(2026, 7, 31) });
final.MonetarySummation = new MonetarySummation { PaidAmount = 7140.00m };   // instalments already paid, gross (BT-113)
// </snippet>

// <snippet:final-invoice-create>
var settings = new CreateSettings(EInvoiceProfiles.En16931) { CalculateMissing = true };
CreateResult partialResult = suite.CreateXml(partial, settings);
CreateResult finalResult = suite.CreateXml(final, settings);
InvoiceModel? partialImported = partialResult.IsWritten ? suite.Read(partialResult.Bytes.ToArray()).Invoice : null;
InvoiceModel? finalImported = finalResult.IsWritten ? suite.Read(finalResult.Bytes.ToArray()).Invoice : null;
// </snippet>

Report("Partial invoice, EN 16931", partialResult);
if (partialImported is not null) ShowImport(partialImported);
Console.WriteLine();
Report("Final invoice, EN 16931", finalResult);
if (finalImported is not null) ShowImport(finalImported);
if (partialImported is null || finalImported is null) return 1;
Console.WriteLine();

// The same final invoice as XRechnung: rejected on purpose (RS-CARD-BG-3).
CreateResult xrechnung = suite.CreateXml(ForXRechnung(final), new CreateSettings(EInvoiceProfiles.XRechnung) { CalculateMissing = true });
Report("Final invoice, XRechnung", xrechnung);

bool asExpected = partialResult.IsValid && partialResult.Findings.Count == 0
    && finalResult.IsValid && finalResult.Findings.Count == 0
    && partialImported.InvoiceTypeCode == "326" && partialImported.MonetarySummation?.DuePayableAmount == 3570.00m
    && finalImported.InvoiceTypeCode == "380"
    && finalImported.PrecedingInvoiceReferences.Select(r => r.Reference).SequenceEqual(["AR-2026-0001", "AR-2026-0002"])
    && finalImported.MonetarySummation?.GrandTotalAmount == 11900.00m
    && finalImported.MonetarySummation.PaidAmount == 7140.00m
    && finalImported.MonetarySummation.DuePayableAmount == 4760.00m
    && !xrechnung.IsValid && !xrechnung.IsWritten
    && xrechnung.Findings.Where(f => f.IsError).Select(f => f.Id).SequenceEqual(["RS-CARD-BG-3"]);
return asExpected ? 0 : 1;

// <snippet:final-invoice-report>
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
    MonetarySummation totals = invoice.MonetarySummation!;
    if (invoice.PrecedingInvoiceReferences.Count == 0)
    {
        Console.WriteLine(Invariant($"imported: type {invoice.InvoiceTypeCode}, due {totals.DuePayableAmount:N2} EUR"));
        return;
    }
    string references = string.Join(", ", invoice.PrecedingInvoiceReferences.Select(r => r.Reference));
    Console.WriteLine($"imported: type {invoice.InvoiceTypeCode}, {invoice.PrecedingInvoiceReferences.Count} preceding invoice(s): {references}");
    Console.WriteLine(Invariant($"imported: gross {totals.GrandTotalAmount:N2}, paid {totals.PaidAmount:N2}, due {totals.DuePayableAmount:N2} EUR"));
}
// </snippet>

// XRechnung additions of the core course: Leitweg-ID, seller contact, electronic addresses.
static InvoiceModel ForXRechnung(InvoiceModel invoice)
{
    invoice.BuyerReferences.Add(new BuyerReference { Identifier = "991-12345-67" });   // Leitweg-ID (BT-10)
    invoice.Seller!.Contacts.Add(new TradeContact
    {
        Name = "Erika Mustermann", PhoneNumber = "+49 30 23125001", Email = "rechnung@mueller-soehne.example"
    });
    invoice.Seller.ElectronicAddress = new ElectronicAddress { SchemeIdentifier = "EM", Value = "rechnung@mueller-soehne.example" };
    invoice.Buyer!.ElectronicAddress = new ElectronicAddress { SchemeIdentifier = "EM", Value = "eingang@beispielkaeufer.example" };
    return invoice;
}

// One project line at 19 %; the suite calculates the amounts. All data is fictitious.
static InvoiceModel Invoice(string number, DateOnly issueDate, string item, decimal netAmount)
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = number,
        IssueDate = issueDate,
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
        PaymentTerms = { new PaymentTerms { DueDate = issueDate.AddDays(14) } },
        Notes = { new InvoiceNote { Content = "DEMO - fictitious invoice." } },
        Delivery = new Delivery { ActualDeliveryDate = issueDate }
    };

    invoice.Lines.Add(new InvoiceLine
    {
        Id = "1", ItemName = item, Quantity = 1m, QuantityUnitCode = "C62",
        NetPrice = netAmount, Taxes = { new LineTax { CategoryCode = "S", Rate = 19m } }
    });
    invoice.PaymentMeans.Add(new PaymentMeans
    {
        TypeCode = "58", CreditTransferAccount = new FinancialAccount { Iban = "DE02120300000000202051" }
    });

    return invoice;
}
