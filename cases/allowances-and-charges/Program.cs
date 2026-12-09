// Case study: allowances and charges on the three levels of an e-invoice — price, line and document (EN 16931);
// the suite calculates the totals.

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Model;
using Richtsoft.EInvoice.Germany;
using static System.FormattableString;

var suite = new EInvoiceSuite();
InvoiceModel invoice = Invoice();
InvoiceLine chairs = invoice.Lines[0];

// <snippet:price-discount>
chairs.GrossPrice = 120.00m;                                                      // list price (BT-148)
chairs.PriceAllowanceCharges.Add(new PriceAllowanceCharge { Amount = 20.00m });   // discount on the price (BT-147)
chairs.NetPrice = 100.00m;                                                        // net price (BT-146)
// </snippet>

// <snippet:line-allowance-charge>
chairs.AllowanceCharges.Add(new AllowanceCharge
{
    IsCharge = false, Amount = 50.00m, Reason = "Mengenrabatt", ReasonCode = "95"   // line allowance (BG-27)
});
chairs.AllowanceCharges.Add(new AllowanceCharge
{
    IsCharge = true, Amount = 30.00m, Reason = "Verpackung", ReasonCode = "PC"      // line charge (BG-28)
});
// </snippet>

// <snippet:document-allowance-charge>
invoice.DocumentLevelAllowanceCharges.Add(new AllowanceCharge
{
    // document allowance (BG-20): you state the amount; the suite checks it against 5 % of the base
    IsCharge = false, Amount = 69.00m, Percentage = 5m, BaseAmount = 1380.00m,
    VatCategoryCode = "S", VatRate = 19m, Reason = "Treuerabatt", ReasonCode = "95"
});
invoice.DocumentLevelAllowanceCharges.Add(new AllowanceCharge
{
    IsCharge = true, Amount = 25.00m,                                                // document charge (BG-21)
    VatCategoryCode = "S", VatRate = 19m, Reason = "Fracht", ReasonCode = "FC"
});
// </snippet>

// <snippet:allowances-create>
var settings = new CreateSettings(EInvoiceProfiles.En16931) { CalculateMissing = true };
CreateResult created = suite.CreateXml(invoice, settings);
Report("Allowances and charges, EN 16931", created);

InvoiceModel? received = created.IsWritten ? suite.Read(created.Bytes.ToArray()).Invoice : null;
MonetarySummation? totals = received?.MonetarySummation;
Console.WriteLine(Invariant($"imported: line 1 net {received?.Lines[0].NetAmount:N2}"));
Console.WriteLine(Invariant($"imported: allowances {totals?.AllowanceTotalAmount:N2}, charges {totals?.ChargeTotalAmount:N2}"));
Console.WriteLine(Invariant($"imported: net {totals?.TaxBasisTotalAmount:N2}, VAT {totals?.TaxTotalAmount:N2}, gross {totals?.GrandTotalAmount:N2} EUR"));
// </snippet>

bool asExpected = created.IsValid && created.Findings.Count == 0 && received is not null
    && received.Lines[0].NetAmount == 980.00m
    && totals?.AllowanceTotalAmount == 69.00m && totals.ChargeTotalAmount == 25.00m
    && totals.TaxBasisTotalAmount == 1336.00m && totals.TaxTotalAmount == 253.84m && totals.GrandTotalAmount == 1589.84m;
return asExpected ? 0 : 1;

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

// Ten office chairs and five hours of assembly, no amounts derived; the suite calculates them. All data is fictitious.
static InvoiceModel Invoice()
{
    var invoice = new InvoiceModel
    {
        InvoiceNumber = "RE-2026-0140",
        IssueDate = new DateOnly(2026, 10, 12),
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
        PaymentTerms = { new PaymentTerms { DueDate = new DateOnly(2026, 11, 11) } },
        Notes = { new InvoiceNote { Content = "DEMO - fictitious invoice." } },
        Delivery = new Delivery { ActualDeliveryDate = new DateOnly(2026, 10, 9) }
    };

    invoice.Lines.Add(new InvoiceLine
    {
        Id = "1", ItemName = "Buerostuhl", Quantity = 10m, QuantityUnitCode = "C62",
        Taxes = { new LineTax { CategoryCode = "S", Rate = 19m } }
    });
    invoice.Lines.Add(new InvoiceLine
    {
        Id = "2", ItemName = "Montage", Quantity = 5m, QuantityUnitCode = "HUR",
        NetPrice = 80m, Taxes = { new LineTax { CategoryCode = "S", Rate = 19m } }
    });
    invoice.PaymentMeans.Add(new PaymentMeans
    {
        TypeCode = "58", CreditTransferAccount = new FinancialAccount { Iban = "DE02120300000000202051" }
    });

    return invoice;
}
