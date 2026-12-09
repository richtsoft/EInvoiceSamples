# Case study: invoice correction

A wrong invoice to a public authority is replaced by a corrected one: invoice type 384 with all lines and a reference
to the wrong invoice (BG-3), as an XRechnung. A second run without the reference is still valid but shows the
warning `BR-DE-26`.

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
