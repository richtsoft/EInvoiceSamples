# Case study: credit note

Two of ten consulting hours are refunded with a credit note: invoice type 381, positive amounts and a reference
to the original invoice (BG-3). The sample creates the XML in profile EN 16931, imports it again and prints what
reaches the recipient.

## Run

```bash
dotnet run
```

The program exits with 1 if the result differs from the case: a run that should be valid is not, the import
returns no invoice or another value, or an intended rejection does not happen. Expected output: see
[`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

All data in the sample is fictitious. Not tax advice.
