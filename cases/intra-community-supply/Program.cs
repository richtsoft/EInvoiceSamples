// Case study: intra-community supply — VAT category K to a buyer in another EU country, with both VAT IDs, delivery date and
// deliver-to country (EN 16931); the same invoice without the deliver-to address is rejected on purpose (BR-IC-12).

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany;
using static System.FormattableString;

var suite = new EInvoiceSuite();
InvoiceModel invoice = Invoice();

// <snippet:intra-community-buyer>
invoice.Buyer = new Party
{
    Name = "Beispielhandel Wien GmbH",
    PostalAddress = new PostalAddress { StreetName = "Musterplatz 1", PostalZone = "1010", CityName = "Wien", CountryCode = "AT" },
    TaxRegistration = new TaxRegistration { VatIdentifier = "ATU12345678" }   // buyer VAT ID (BT-48)
};
// </snippet>

// <snippet:intra-community-delivery>
invoice.Delivery = new Delivery
{
    ActualDeliveryDate = new DateOnly(2026, 9, 20),                          // BT-72
    ShipToParty = new Party
    {
        Name = "Beispielhandel Wien GmbH",
        PostalAddress = new PostalAddress
        {
            StreetName = "Lagerstrasse 5", PostalZone = "1100", CityName = "Wien", CountryCode = "AT"   // deliver-to country (BT-80)
        }
    }
};
// </snippet>

// <snippet:intra-community-exemption>
invoice.Lines[0].Taxes.Add(new LineTax { CategoryCode = "K", Rate = 0m });   // intra-community supply (BT-151, BT-152)
invoice.VatBreakdowns.Add(new VatBreakdown
{
    CategoryCode = "K", RateApplicablePercent = 0m,
    ExemptionReason = "Steuerfreie innergemeinschaftliche Lieferung",        // BT-120
    ExemptionReasonCode = "VATEX-EU-IC"                                       // BT-121
});
// </snippet>

// <snippet:intra-community-runs>
var settings = new CreateSettings(EInvoiceProfiles.En16931) { CalculateMissing = true };
CreateResult complete = suite.CreateXml(invoice, settings);
Report("Intra-community supply, EN 16931", complete);
ReadResult? imported = complete.IsWritten ? suite.Read(complete.Bytes.ToArray()) : null;
InvoiceModel? received = imported?.Invoice;
Console.WriteLine($"imported: seller VAT ID {received?.Seller?.TaxRegistration?.VatIdentifier}, buyer VAT ID {received?.Buyer?.TaxRegistration?.VatIdentifier}");
Console.WriteLine(Invariant($"imported: delivered {received?.Delivery?.ActualDeliveryDate:yyyy-MM-dd} to {received?.Delivery?.ShipToParty?.PostalAddress?.CountryCode}"));
Console.WriteLine(Invariant($"imported: VAT {received?.MonetarySummation?.TaxTotalAmount:N2}, gross {received?.MonetarySummation?.GrandTotalAmount:N2} EUR"));
Console.WriteLine();

invoice.Delivery.ShipToParty = null;   // without the deliver-to address; the delivery date stays
CreateResult withoutShipTo = suite.CreateXml(invoice, settings);
Report("Intra-community supply without deliver-to address, EN 16931", withoutShipTo);
// </snippet>

bool asExpected = complete.IsValid && complete.Findings.Count == 0 && imported?.IsValid == true && received is not null
    && received.Seller?.TaxRegistration?.VatIdentifier == "DE123456789"
    && received.Buyer?.TaxRegistration?.VatIdentifier == "ATU12345678"
    && received.Delivery?.ActualDeliveryDate == new DateOnly(2026, 9, 20)
    && received.Delivery.ShipToParty?.PostalAddress?.CountryCode == "AT"
    && received.MonetarySummation?.TaxTotalAmount == 0.00m && received.MonetarySummation.GrandTotalAmount == 1000.00m
    && !withoutShipTo.IsValid && !withoutShipTo.IsWritten
    && withoutShipTo.Findings.Count == 1 && withoutShipTo.Findings[0] is { Id: "FX-EN-BR-IC-12", IsError: true };
return asExpected ? 0 : 1;

// <snippet:intra-community-report>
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

// Ten office chairs from Berlin to Vienna; buyer and delivery are set above. The suite calculates the amounts.
// All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0170",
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
            TaxRegistration = new TaxRegistration { VatIdentifier = "DE123456789" }   // seller VAT ID (BT-31)
        },
        PaymentTerms = { new PaymentTerms { DueDate = new DateOnly(2026, 10, 22) } },
        Notes = { new InvoiceNote { Content = "DEMO - fictitious invoice." } }
    };

    invoice.Lines.Add(new InvoiceLine
    {
        Id = "1", ItemName = "Bürostuhl", Quantity = 10m, QuantityUnitCode = "C62", NetPrice = 100m
    });
    invoice.PaymentMeans.Add(new PaymentMeans
    {
        TypeCode = "58", CreditTransferAccount = new FinancialAccount { Iban = "DE02120300000000202051" }
    });

    return invoice;
}
