# Core course, lesson 1 — one field

Validates single fields of a master data form against the XRechnung rules, without an invoice: the seller's
e-mail address (BT-43) without `@`, with spaces only and well-formed, and the seller's trading name (BT-28). It shows the four
verdicts per field — `Objected`, `NotEvaluated`, `NoRule` and, in lesson 2, `Passed` — and that a value made of
spaces only is an error.

## Run

```bash
dotnet run
```

Expected output: see [`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

All data in the sample is fictitious; addresses use the reserved domain `.example`.
