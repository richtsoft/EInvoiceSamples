// Core course, lesson 2 — what is still missing: read the missing fields from the report and supply them.

using Richtsoft.EInvoice.Core.Validation;
using Richtsoft.EInvoice.Germany.Zugferd;
using Richtsoft.EInvoice.Validation.BusinessRules;

var validator = new BusinessRuleValidator(EInvoiceProfiles.XRechnung.Catalog);

// The contact fields of the master data form, as an application takes them from its form.
var contactForm = new Dictionary<string, string>
{
    ["BT-41"] = "Erika Mustermann",
    ["BT-42"] = "+49 30 23125001",
    ["BT-43"] = "rechnung@mueller-soehne.example",
};

// Look it up beforehand: which rules concern BT-43, and what does each of them need?
// <snippet:l2-explain>
Console.WriteLine("=== Rules for BT-43");
foreach (RuleDependency dependency in validator.ExplainTerm("BT-43"))
{
    Console.WriteLine($"  {dependency.RuleId} requires: {string.Join(", ", dependency.RequiredTerms)}");
}
Console.WriteLine();
// </snippet>

// <snippet:l2-first>
ValidationReport first = validator.Validate([new FieldToValidate("BT-43", contactForm["BT-43"])]);
Report("BT-43 alone", first);
// </snippet>

// Read off what the open rules lack instead of knowing their dependencies.
// <snippet:l2-read-missing>
string[] missing = [.. first.NotEvaluated.SelectMany(d => d.MissingTerms).Distinct().Order()];
Console.WriteLine($"missing: {string.Join(", ", missing)}");
// </snippet>

// Supply every missing field from the form; never invent a value.
// <snippet:l2-supply>
List<FieldToValidate> fields = [new FieldToValidate("BT-43", contactForm["BT-43"])];
foreach (string term in missing)
{
    if (contactForm.TryGetValue(term, out string? value))
    {
        fields.Add(new FieldToValidate(term, value));
    }
    else
    {
        Console.WriteLine($"not in the form: {term}");
    }
}
Console.WriteLine();
ValidationReport second = validator.Validate(fields);
Report("BT-43 with what was missing", second);
// </snippet>

// Only Passed is an acquittal; anything else here is unexpected.
if (second.FieldVerdicts.Any(v => v.FieldId == "BT-43" && v.Kind == FieldVerdictKind.Passed))
{
    return 0;
}
Console.Error.WriteLine("Unexpected: BT-43 is not Passed after supplying the missing fields.");
return 1;

static void Report(string title, ValidationReport report)
{
    // <snippet:l2-report>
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
