# Case study: cash discount

A 2 % cash discount in the payment terms (BT-20) in the notation XRechnung prescribes:
`#SKONTO#TAGE=14#PROZENT=2.00#` followed by a line break. A second run without the closing line break is rejected
on purpose with `BR-DE-18`.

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
