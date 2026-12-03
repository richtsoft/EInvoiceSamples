# Core course, lesson 4 — the invoice model

Fills an `InvoiceModel` by hand (amounts included), picks the profile EN 16931 and creates the CII XML with
`CreateXml`. One verdict (`IsValid`), one list of findings, told apart by their identifier. A second run without
the VAT breakdown shows what happens when a detail is missing: nothing is written, and `Summary` says why.

## Run

```bash
dotnet run
```

The program exits with 1 if the complete invoice is not valid. Expected output: see
[`expected-output.txt`](expected-output.txt).
The output is UTF-8 (the suite's messages contain `—` and `·`); on a Windows console run `chcp 65001` first
when you compare it with the file.

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

All data in the sample is fictitious.
