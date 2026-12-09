# Case studies

Case studies: one business case per sample, as a recipe. Each folder is a project of its own with its own data,
`dotnet run` and the expected output in `expected-output.txt`.

## Invoice types

| Sample | What it shows | Profile |
|---|---|---|
| [`credit-note`](credit-note/) | Credit note (invoice type 381) with a reference to the invoice it refunds | EN 16931 |
| [`invoice-correction`](invoice-correction/) | Corrected invoice (384), with and without the reference (warning `BR-DE-26`) | XRechnung |
| [`partial-and-final-invoice`](partial-and-final-invoice/) | Partial invoice (326) and final invoice with two references and the amount paid (BT-113) | EN 16931, XRechnung as a rejection |

## Prices and payment

| Sample | What it shows | Profile |
|---|---|---|
| [`allowances-and-charges`](allowances-and-charges/) | Allowances and charges on price, line and document level; the suite calculates the totals | EN 16931 |
| [`cash-discount`](cash-discount/) | Cash discount in the payment terms in the XRechnung notation, with and without the closing line break | XRechnung |

Every sample uses one package, `Richtsoft.EInvoice.Germany`, version pinned in
[`Directory.Build.props`](../Directory.Build.props). All data is fictitious. Further cases follow.
