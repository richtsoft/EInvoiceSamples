# Core course, lesson 10 — checking your own invoice

Creates the invoice of lesson 5 ("the customer calculates", with a delivery date) as EN 16931 XML, imports the
written bytes again from memory with `Read` — no file — and compares nine fields: number, date, seller, buyer, number of
lines and VAT breakdowns, and the totals BT-109, BT-112 and BT-115.

## Run

```bash
dotnet run
```

The program exits with 1 if the created invoice is not valid, the import yields no model or a field differs. Expected output: see [`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

All data in the sample is fictitious.
