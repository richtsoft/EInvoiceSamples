# Quickstart 2 — validate a field

Validates a single field — the seller's e-mail address (BT-43) — against the XRechnung rules, without an invoice.
It shows the verdict per field (`Passed`, `Objected`, `NotEvaluated`, `NoRule`), the findings, and the rules that
cannot be decided yet together with the fields they are missing. The well-formed address is not yet `Passed`:
`BR-DE-2` also needs the contact name (BT-41) and phone (BT-42). A rule that no field list can decide names no field and
shows `(needs the whole invoice)` instead.

## Run

```bash
dotnet run
```

Expected output: see [`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

All addresses use the reserved domain `.example`.
