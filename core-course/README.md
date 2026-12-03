# Core course

Core course: modules 1–3, one new concept per lesson. Needs the .NET 10 SDK and the packages `Richtsoft.*`
(see the README in the root folder).

## Module 2 — writing invoices

| Lesson | Sample | New concept | Packages |
|---|---|---|---|
| 4 | [`04-invoice-model`](04-invoice-model/README.md) | `InvoiceModel`, profile, `CreateXml`, one verdict, findings by identifier | `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` |
| 5 | [`05-amounts`](05-amounts/README.md) | Who calculates? `CalculateMissing` versus the customer; one cent off | `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` |
| 6 | [`06-hybrid-pdf`](06-hybrid-pdf/README.md) | Font, `CreatePdfAsync`, `SaveAs`/`Summary`, `Details` | `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` |
| 7 | [`07-xrechnung`](07-xrechnung/README.md) | Profile XRechnung, Leitweg-ID (BT-10), `BR-DE-*` | `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` |

Modules 1 (field validation) and 3 (receiving) follow later.
