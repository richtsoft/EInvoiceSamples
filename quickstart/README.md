# Quickstart

Quickstart course: three recipes, first success in ten minutes. Needs the .NET 10 SDK and the packages
`Richtsoft.*` (see the README in the root folder).

| Sample | What it shows | Packages |
|---|---|---|
| [`01-create-invoice`](01-create-invoice/README.md) | Invoice model → hybrid PDF (EN 16931); the suite calculates the amounts | `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` |
| [`02-validate-a-field`](02-validate-a-field/README.md) | Validate one field (BT-43) against the rules, without an invoice | `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` |
| [`03-import-invoice`](03-import-invoice/README.md) | Import a received invoice and validate it: one call, one verdict | `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` |
