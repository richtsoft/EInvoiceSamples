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

## Details on the invoice

| Sample | What it shows | Profile |
|---|---|---|
| [`service-period`](service-period/) | Billing period for the invoice (BG-14) and per line (BG-26), without a delivery date | EN 16931 |
| [`attachment`](attachment/) | One supporting document (BG-24) embedded in a hybrid PDF | EN 16931 |

## VAT

| Sample | What it shows | Profile |
|---|---|---|
| [`small-business`](small-business/) | Small business under section 19 UStG: category E, tax number; rejection without seller identifier | EN 16931 |
| [`intra-community-supply`](intra-community-supply/) | Intra-community supply: category K, both VAT IDs, deliver-to country; rejection without it | EN 16931 |

## Reference

| Sample | What it shows | Profile |
|---|---|---|
| [`all-profiles`](all-profiles/) | The same invoice in all six profiles as XML and hybrid PDF, imported again | all |

Every sample uses one package, `Richtsoft.EInvoice.Germany`, version pinned in
[`Directory.Build.props`](../Directory.Build.props). All data is fictitious. Further cases follow.
