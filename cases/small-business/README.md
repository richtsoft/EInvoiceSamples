# Case study: small business

A small business under section 19 UStG invoices without VAT: category E with the exemption reason, a tax number
(BT-32) instead of a VAT ID and a seller identifier (BT-29). Without the identifier the invoice is rejected on
purpose with `BR-CO-26`.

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
