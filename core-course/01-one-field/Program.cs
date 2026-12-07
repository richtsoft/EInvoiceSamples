// Core course, lesson 1 — one field: validate single input fields and read the four verdicts per field.

using Richtsoft.EInvoice.Core.Validation;
using Richtsoft.EInvoice.Germany.Zugferd;
using Richtsoft.EInvoice.Validation.BusinessRules;

// <snippet:l1-validator>
var validator = new BusinessRuleValidator(EInvoiceProfiles.XRechnung.Catalog);
// </snippet>

// The seller's e-mail address (BT-43) without @: Objected, finding BR-DE-28.
// <snippet:l1-no-at>
Report("BT-43 without @", validator.Validate([new FieldToValidate("BT-43", "rechnung.mueller-soehne.example")]));
// </snippet>

// Nothing but spaces: a wrong value, not an empty one.
// <snippet:l1-blank>
Report("BT-43 only spaces", validator.Validate([new FieldToValidate("BT-43", "   ")]));
// </snippet>

// Well-formed: no finding, but rules still lack further fields of the contact.
// <snippet:l1-well-formed>
Report("BT-43 well-formed", validator.Validate([new FieldToValidate("BT-43", "rechnung@mueller-soehne.example")]));
// </snippet>

// The seller's trading name (BT-28): no rule of the catalog concerns it.
// <snippet:l1-no-rule>
Report("BT-28 trading name", validator.Validate([new FieldToValidate("BT-28", "Mueller & Soehne")]));
// </snippet>

return 0;

static void Report(string title, ValidationReport report)
{
    // <snippet:l1-report>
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
