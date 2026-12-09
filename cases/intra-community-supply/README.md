# Case study: intra-community supply

Goods go from Berlin to a buyer in Vienna: VAT category K with exemption reason and code, both VAT IDs, delivery
date and deliver-to country. Without the deliver-to address the invoice is rejected on purpose with `BR-IC-12`.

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
