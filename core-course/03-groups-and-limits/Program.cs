// Core course, lesson 3 — groups and limits: an "or" rule, a group declared empty, and where field validation ends.

using Richtsoft.EInvoice.Core.Validation;
using Richtsoft.EInvoice.Germany.Zugferd;
using Richtsoft.EInvoice.Validation.BusinessRules;

var validator = new BusinessRuleValidator(EInvoiceProfiles.XRechnung.Catalog);

// Part A: BR-DE-16 wants a VAT ID or a tax number or a tax representative.
// <snippet:l3-group-rule>
Console.WriteLine($"BR-DE-16, neither: {RuleOutcome(validator.Validate(SellerTaxIdentity(null, null)), "BR-DE-16")}");
Console.WriteLine($"BR-DE-16, VAT ID: {RuleOutcome(validator.Validate(SellerTaxIdentity("DE123456789", null)), "BR-DE-16")}");
Console.WriteLine($"BR-DE-16, tax number only: {RuleOutcome(validator.Validate(SellerTaxIdentity(null, "151/815/08155")), "BR-DE-16")}");
Console.WriteLine();
// </snippet>

// Part B: a credit transfer form, first without, then with a statement about card and direct debit.
// <snippet:l3-transfer>
FieldToValidate[] transfer =
[
    new FieldToValidate("BT-81", "58"),                       // payment means: SEPA credit transfer
    new FieldToValidate("BT-84", "DE02120300000000202051"),   // IBAN
    new FieldToValidate("BT-85", "Mueller & Soehne GmbH"),    // account holder
];
// </snippet>
ValidationReport plain = validator.Validate(transfer);
Console.WriteLine($"payment form as is: {plain.NotEvaluated.Count} rule(s) not yet decidable");
Report("payment form as is", plain);

// <snippet:l3-empty-groups>
ValidationReport declared = validator.Validate([.. transfer, new FieldToValidate("BG-18", null), new FieldToValidate("BG-19", null)]);
Console.WriteLine($"payment form with card and direct debit empty: {declared.NotEvaluated.Count} rule(s) not yet decidable");
Report("payment form with card and direct debit empty", declared);
// </snippet>

// Part C: a total on its own cannot be decided.
// <snippet:l3-limit>
ValidationReport total = validator.Validate([new FieldToValidate("BT-112", 1190.00m)]);
Report("BT-112 alone", total);
Console.WriteLine($"IsValid: {total.IsValid}");
// </snippet>

return 0;

// <snippet:l3-tax-identity>
static FieldToValidate[] SellerTaxIdentity(string? vatId, string? taxNumber) =>
[
    new FieldToValidate("BT-31", vatId),       // seller VAT ID
    new FieldToValidate("BT-32", taxNumber),   // seller tax number
    new FieldToValidate("BT-63", null),        // tax representative (BG-11): none
    new FieldToValidate("BT-151", "S"),        // VAT category of the line: standard rate
    new FieldToValidate("BT-95", null),        // VAT category of an allowance: none
];
// </snippet>

// <snippet:l3-rule-outcome>
static string RuleOutcome(ValidationReport report, string ruleId) =>
    report.Issues.Any(issue => issue.RuleId == ruleId) ? "violated"
    : report.NotEvaluated.Any(diagnostic => diagnostic.RuleId == ruleId) ? "not yet decidable"
    : "decided, satisfied";
// </snippet>

static void Report(string title, ValidationReport report)
{
    // <snippet:l3-report>
    Console.WriteLine($"=== {title}");
    foreach (FieldVerdict verdict in report.FieldVerdicts)
    {
        Console.WriteLine($"  verdict {verdict.FieldId}: {verdict.Kind}");
    }
    foreach (ValidationIssue issue in report.Issues)
    {
        Console.WriteLine($"  finding [{issue.Severity}] {issue.RuleId}");
    }
    foreach (RuleDiagnostic diagnostic in report.NotEvaluated)
    {
        string reason = diagnostic.MissingTerms.Count == 0 ? "needs the whole invoice" : "missing " + string.Join(", ", diagnostic.MissingTerms);
        Console.WriteLine($"  not yet decidable: {diagnostic.RuleId} ({reason})");
    }
    Console.WriteLine();
    // </snippet>
}
