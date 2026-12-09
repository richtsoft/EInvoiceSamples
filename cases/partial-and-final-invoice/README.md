# Case study: partial and final invoice

A project is invoiced in instalments (invoice type 326); the final invoice states the whole supply, refers to both
instalments (BG-3) and deducts the amount paid (BT-113). Profile EN 16931; the same final invoice as an XRechnung
is rejected on purpose with `RS-CARD-BG-3`, because XRechnung carries one preceding invoice only.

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
