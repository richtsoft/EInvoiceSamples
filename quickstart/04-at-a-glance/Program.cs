// Quickstart 4 — the suite at a glance: validate a received invoice, create an XRechnung, validate one field.

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Core.Validation;
using Richtsoft.EInvoice.Germany;
using Richtsoft.EInvoice.Validation.BusinessRules;

// The received invoice and the written invoices live next to the program, so the short file names below resolve there.
Directory.SetCurrentDirectory(AppContext.BaseDirectory);
File.Delete("xrechnung.xml");
File.Delete("invoice.xml");

Console.WriteLine("=== validate a received invoice");
// <snippet:home-validate>
// Import a received e-invoice and validate it
ReadResult result = new EInvoiceSuite().ReadFile("received.xml");
Console.WriteLine(result.IsValid ? "valid" : "not valid");
foreach (Finding finding in result.Findings)
{
    Console.WriteLine($"[{finding.Severity}] {finding.Id}");
}
// </snippet>
if (!result.IsValid || result.Findings.Count == 0)
{
    return 1;   // the sample shows a valid invoice with one warning
}

Console.WriteLine();
Console.WriteLine("=== create an XRechnung");
// <snippet:home-create>
// Create an XRechnung; the suite calculates the totals
var suite = new EInvoiceSuite();
var settings = new CreateSettings(EInvoiceProfiles.XRechnung)
    { CalculateMissing = true };
InvoiceModel invoice = SmallInvoice();
CreateResult xrechnung = suite.CreateXml(invoice, settings);
Console.WriteLine(xrechnung.IsValid ? "valid" : "not valid");
xrechnung.SaveAs("xrechnung.xml");
// </snippet>
if (!xrechnung.IsValid || xrechnung.Findings.Count != 0 || !File.Exists("xrechnung.xml"))
{
    return 1;   // the sample shows a valid XRechnung without findings
}

Console.WriteLine();
Console.WriteLine("=== validate one field");
// <snippet:home-validate-field>
var validator = new BusinessRuleValidator(
    EInvoiceProfiles.XRechnung.Catalog);
var email = new FieldToValidate("BT-43", "invoices.example");
ValidationReport report = validator.Validate([email]);
foreach (ValidationIssue issue in report.Issues)
{
    Console.WriteLine($"[{issue.Severity}] {issue.RuleId}");
}
// </snippet>
if (report.Issues.Count == 0)
{
    return 1;   // the address without @ must be objected to (BR-DE-28)
}

Console.WriteLine();
Console.WriteLine("=== step: create");
// <snippet:home-step-create>
CreateResult created = suite.CreateXml(invoice, settings);
created.SaveAs("invoice.xml");
// </snippet>
bool written = created.IsValid && File.Exists("invoice.xml");
Console.WriteLine(written ? "written" : "not written");

Console.WriteLine();
Console.WriteLine("=== step: validate");
// <snippet:home-step-validate>
ReadResult imported = suite.ReadFile("invoice.xml");
Console.WriteLine(imported.IsValid ? "valid" : "not valid");
// </snippet>
return written && imported.IsValid ? 0 : 1;

// A small invoice to a public authority: only what a person types in, the suite calculates the totals.
// XRechnung adds the buyer reference (BT-10), the electronic addresses (BT-34, BT-49) and the seller contact (BG-6).
// All data is fictitious.
static InvoiceModel SmallInvoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0104",
        IssueDate = new DateOnly(2026, 9, 22),
        InvoiceTypeCode = "380",
        InvoiceCurrencyCode = "EUR",
        BuyerReferences = { new BuyerReference { Identifier = "991-12345-67" } },
        Seller = new Party
        {
            Name = "Mueller & Soehne GmbH",
            PostalAddress = new PostalAddress
            {
                StreetName = "Hauptstrasse 1", PostalZone = "10115", CityName = "Berlin", CountryCode = "DE"
            },
            TaxRegistration = new TaxRegistration { VatIdentifier = "DE123456789" },
            ElectronicAddress = new ElectronicAddress { SchemeIdentifier = "EM", Value = "rechnung@mueller-soehne.example" },
            Contacts =
            {
                new TradeContact
                {
                    Name = "Erika Mustermann", PhoneNumber = "+49 30 23125001", Email = "rechnung@mueller-soehne.example"
                }
            }
        },
        Buyer = new Party
        {
            Name = "Bezirksamt Beispielstadt",
            PostalAddress = new PostalAddress
            {
                StreetName = "Rathausplatz 1", PostalZone = "10178", CityName = "Berlin", CountryCode = "DE"
            },
            ElectronicAddress = new ElectronicAddress { SchemeIdentifier = "EM", Value = "eingang@bezirksamt-beispielstadt.example" }
        },
        PaymentTerms = { new PaymentTerms { DueDate = new DateOnly(2026, 10, 6) } },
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
