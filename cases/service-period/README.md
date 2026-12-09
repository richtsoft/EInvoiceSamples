# Case study: service period

Monthly IT support and a training week are invoiced with a billing period for the invoice (BG-14) and one per line
(BG-26), without a single delivery date. The invoice is valid; EN 16931 reports the warning
`PEPPOL-EN16931-R008` for the empty delivery information, and the sample shows it.

## Run

```bash
dotnet run
```

The program exits with 1 if the result differs from the case: a run that should be valid is not, or the import
returns no invoice or another value. Expected output: see
[`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

All data in the sample is fictitious. Not tax advice.
