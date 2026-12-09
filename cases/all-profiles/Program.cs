// Case study: all six profiles — the same invoice as XML and hybrid PDF in MINIMUM, BASIC WL, BASIC, EN 16931, EXTENDED and XRechnung,
// each imported again; plus which of them is an e-invoice in Germany.

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany;
using Richtsoft.EInvoice.Validation.Profiles;
using Richtsoft.Renderer.Core.Fonts;

var suite = new EInvoiceSuite();
RsFontFamily font = RsFontFamily.FromFiles(
    Path.Combine(AppContext.BaseDirectory, "LiberationSans-Regular.ttf"),
    Path.Combine(AppContext.BaseDirectory, "LiberationSans-Bold.ttf"));

// <snippet:all-profiles-list>
// "E-invoice in Germany" is no verdict of the suite: the usage guide of the contract ("What a profile carries") says that
// MINIMUM and BASIC WL are no e-invoice under section 14 UStG; the suite writes them valid and does not report it.
(EInvoiceProfile Profile, bool EInvoiceInGermany)[] profiles =
[
    (EInvoiceProfiles.Minimum, false),
    (EInvoiceProfiles.BasicWl, false),
    (EInvoiceProfiles.Basic, true),
    (EInvoiceProfiles.En16931, true),
    (EInvoiceProfiles.Extended, true),
    (EInvoiceProfiles.XRechnung, true)
];
// </snippet>

// <snippet:all-profiles-loop>
bool asExpected = true;
foreach ((EInvoiceProfile profile, bool eInvoice) in profiles)
{
    InvoiceModel invoice = profile == EInvoiceProfiles.XRechnung ? ForXRechnung(Invoice()) : Invoice();
    var settings = new CreateSettings(profile) { Font = font };
    CreateResult xml = suite.CreateXml(invoice, settings);
    CreateResult pdf = await suite.CreatePdfAsync(invoice, settings);
    ReadResult? xmlImport = xml.IsWritten ? suite.Read(xml.Bytes.ToArray()) : null;
    ReadResult? pdfImport = pdf.IsWritten ? suite.Read(pdf.Bytes.ToArray()) : null;
    Report(profile, xml, pdf, pdfImport, invoice.Lines.Count, eInvoice);

    int expectedLines = profile == EInvoiceProfiles.Minimum || profile == EInvoiceProfiles.BasicWl ? 0 : 1;
    asExpected &= xml.IsValid && pdf.IsValid && xml.Findings.Count == 0 && pdf.Findings.Count == 0
        && xmlImport is { IsValid: true, Invoice: not null } && pdfImport is { IsValid: true, Invoice: not null }
        && xmlImport.Profile == profile && pdfImport.Profile == profile
        && xmlImport.Invoice.Lines.Count == expectedLines && pdfImport.Invoice.Lines.Count == expectedLines;
}
// </snippet>
return asExpected ? 0 : 1;

// <snippet:all-profiles-report>
static void Report(EInvoiceProfile profile, CreateResult xml, CreateResult pdf, ReadResult? import, int linesSent, bool eInvoice)
{
    static string Verdict(CreateResult result) => result.IsValid ? "valid" : "not valid";
    Console.WriteLine(
        $"{profile.DisplayName,-10} XML {Verdict(xml)}, PDF {Verdict(pdf)}, imported as {import?.Profile?.DisplayName ?? "-"}, " +
        $"lines {import?.Invoice?.Lines.Count.ToString() ?? "-"} of {linesSent}, e-invoice in Germany: {(eInvoice ? "yes" : "no")}");
    foreach (Finding finding in xml.Findings.Concat(pdf.Findings))
    {
        Console.WriteLine($"  [{finding.Severity}] {finding.Id}{(finding.Location is null ? string.Empty : $" at {finding.Location}")}");
    }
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

// Ten consulting hours with all amounts given (no CalculateMissing: the contract names a limit for MINIMUM).
// All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0180",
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
        Delivery = new Delivery { ActualDeliveryDate = new DateOnly(2026, 9, 30) },
        MonetarySummation = new MonetarySummation
        {
            LineTotalAmount = 1000.00m, TaxBasisTotalAmount = 1000.00m, TaxTotalAmount = 190.00m,
            GrandTotalAmount = 1190.00m, DuePayableAmount = 1190.00m
        }
    };

    invoice.Lines.Add(new InvoiceLine
    {
        Id = "1", ItemName = "Beratung", Quantity = 10m, QuantityUnitCode = "HUR",
        NetPrice = 100m, NetAmount = 1000m, Taxes = { new LineTax { CategoryCode = "S", Rate = 19m } }
    });
    invoice.VatBreakdowns.Add(new VatBreakdown
    {
        BasisAmount = 1000m, CalculatedAmount = 190m, RateApplicablePercent = 19m, CategoryCode = "S"
    });
    invoice.PaymentMeans.Add(new PaymentMeans
    {
        TypeCode = "58", CreditTransferAccount = new FinancialAccount { Iban = "DE02120300000000202051" }
    });

    return invoice;
}
