# Core course, lesson 5 — who calculates the amounts?

Four runs of the same invoice: A) the suite calculates (`CalculateMissing`), B) the customer calculates and is one
cent off, C) the customer calculates correctly, D) nobody calculates. B and D are refused on purpose; their findings
are part of the output. Compared with lesson 4 the invoice also carries a delivery date, which removes the
warning `FX-EN-PEPPOL-EN16931-R008`.

## Run

```bash
dotnet run
```

The program exits with 1 if A or C is not valid. Expected output: see [`expected-output.txt`](expected-output.txt).
The output is UTF-8 (the suite's messages contain `—` and `·`); on a Windows console run `chcp 65001` first
when you compare it with the file.

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

All data in the sample is fictitious.
