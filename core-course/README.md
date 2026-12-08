# Core course

Core course: modules 1–3, one new concept per lesson. Needs the .NET 10 SDK and the packages `Richtsoft.*`
(see the README in the root folder).

## Module 1 — validating master data

| Lesson | Sample | New concept | Packages |
|---|---|---|---|
| 1 | [`01-one-field`](01-one-field/README.md) | `FieldToValidate`, the four verdicts per field, only `Passed` acquits, spaces only are an error | `Richtsoft.EInvoice.Germany` |
| 2 | [`02-missing-terms`](02-missing-terms/README.md) | `ExplainTerm` beforehand, read `MissingTerms` from the report and supply them | `Richtsoft.EInvoice.Germany` |
| 3 | [`03-groups-and-limits`](03-groups-and-limits/README.md) | Group rule BR-DE-16, declare a group empty, the limit of field validation (totals) | `Richtsoft.EInvoice.Germany` |

## Module 2 — writing invoices

| Lesson | Sample | New concept | Packages |
|---|---|---|---|
| 4 | [`04-invoice-model`](04-invoice-model/README.md) | `InvoiceModel`, profile, `CreateXml`, one verdict, findings by identifier | `Richtsoft.EInvoice.Germany` |
| 5 | [`05-amounts`](05-amounts/README.md) | Who calculates? `CalculateMissing` versus the customer; one cent off | `Richtsoft.EInvoice.Germany` |
| 6 | [`06-hybrid-pdf`](06-hybrid-pdf/README.md) | Font, `CreatePdfAsync`, `SaveAs`/`Summary`, `Details` | `Richtsoft.EInvoice.Germany` |
| 7 | [`07-xrechnung`](07-xrechnung/README.md) | Profile XRechnung, Leitweg-ID (BT-10), `BR-DE-*` | `Richtsoft.EInvoice.Germany` |

## Module 3 — receiving invoices

| Lesson | Sample | New concept | Packages |
|---|---|---|---|
| 8 | [`08-incoming-invoice`](08-incoming-invoice/README.md) | Import CII and UBL, profile of the document, discarded fields, importing is not validating (prescribe a profile) | `Richtsoft.EInvoice.Germany` |
| 9 | [`09-convert-invoice`](09-convert-invoice/README.md) | `IEInvoiceConverter`: nothing invented, nothing lost silently (`RS-CONV-01`) | `Richtsoft.EInvoice.Germany` |
| 10 | [`10-round-trip`](10-round-trip/README.md) | Round trip: create, import from memory, compare | `Richtsoft.EInvoice.Germany` |
