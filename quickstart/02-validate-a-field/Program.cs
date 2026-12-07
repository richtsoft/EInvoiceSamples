// Quickstart 2 — validate one field (BT-43, the seller's e-mail) against the XRechnung rules, without an invoice.

using Richtsoft.EInvoice.Core.Validation;
using Richtsoft.EInvoice.Germany.Zugferd;
using Richtsoft.EInvoice.Validation.BusinessRules;

// <snippet:qs-field-validator>
var validator = new BusinessRuleValidator(EInvoiceProfiles.XRechnung.Catalog);
// </snippet>

Check("invoices.example");                  // no @ — violates BR-DE-28
Check("invoices@mueller-soehne.example");   // a well-formed address
return 0;

void Check(string email)
{
    Console.WriteLine($"=== BT-43 = \"{email}\"");
    // <snippet:qs-validate-field>
    ValidationReport report = validator.Validate([new FieldToValidate("BT-43", email)]);
    // </snippet>

    // <snippet:qs-field-verdict>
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
    // </snippet>
    Console.WriteLine();
}
