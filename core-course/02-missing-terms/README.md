# Core course, lesson 2 — what is still missing

Looks up with `ExplainTerm` which rules concern the e-mail address (BT-43), validates it alone, reads the
missing fields from `MissingTerms` and supplies them from the contact form. No value is invented: a field that is not
in the form is reported. With the supplied fields BT-43 gets the verdict `Passed`.

## Run

```bash
dotnet run
```

The program exits with 1 if BT-43 is not `Passed` in the second run. Expected output: see [`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

All data in the sample is fictitious; addresses use the reserved domain `.example`.
