# Case study: allowances and charges

An invoice with a discount on the price (BT-147, BT-148), an allowance and a charge on a line (BG-27, BG-28) and
on the whole invoice (BG-20, BG-21). The suite calculates the totals (`CalculateMissing`); the sample imports the
XML and prints line net amount, allowances, charges and totals.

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
