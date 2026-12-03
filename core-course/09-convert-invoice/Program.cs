// Core course, lesson 9 — converting an invoice: the received EN 16931 invoice into BASIC and into XRechnung.

using Richtsoft.EInvoice;
using Richtsoft.EInvoice.Core.Validation;
using Richtsoft.EInvoice.Germany.Zugferd;
using Richtsoft.EInvoice.ProfileMapping;
using Richtsoft.EInvoice.Validation.Profiles;

byte[] source = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "inbox", "invoice-cii.xml"));

// <snippet:l9-converter>
IEInvoiceConverter converter = new EInvoiceConverter();
// </snippet>

// BASIC carries less than EN 16931; XRechnung requires more (Leitweg-ID, seller contact).
bool basicWritten = Convert(source, EInvoiceProfiles.Basic);
bool xRechnungWritten = Convert(source, EInvoiceProfiles.XRechnung);

// BASIC must be written; XRechnung must be refused (values missing in the source). Anything else is unexpected.
return basicWritten && !xRechnungWritten ? 0 : 1;

bool Convert(byte[] source, EInvoiceProfile target)
{
    Console.WriteLine($"=== to {target.ConformanceLevel}");
    // <snippet:l9-convert>
    EInvoiceConversionResult result = converter.Convert(source, target);
    // </snippet>

    // <snippet:l9-changes>
    foreach (ProfileMappingChange change in result.ProfileMappingChanges)
    {
        Console.WriteLine($"  changed: {change.Path} ({change.Term ?? "-"}): {change.Kind}");
    }
    // </snippet>

    // <snippet:l9-verdict>
    Console.WriteLine(result.Written
        ? "written, verdict valid"
        : $"not written: {result.Issues.Count(issue => issue.Severity == RuleSeverity.Error)} error(s)");
    foreach (ValidationIssue issue in result.Issues)
    {
        Console.WriteLine($"  [{issue.Severity}] {issue.RuleId}");
    }
    // </snippet>
    Console.WriteLine();
    return result.Written;
}
