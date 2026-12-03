# Quickstart 1 — create an e-invoice

Turns an invoice model into a hybrid PDF (PDF/A-3 with embedded CII XML, profile EN 16931). Only what a person types
in is set; the suite calculates the line amount, the totals and the VAT breakdown (`CalculateMissing`).

## Run

```bash
dotnet run
```

The program writes `invoice.pdf` into the current folder and exits with 1 if the invoice is not valid or
nothing was written.
Expected output: see [`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

## Font

PDF/A embeds every font, and the suite ships none. The project copies Liberation Sans 2.1.5 (SIL Open Font License
1.1, [`LICENSE`](../../fonts/LiberationSans-2.1.5/LICENSE)) from [`fonts/`](../../fonts/) next to the program.

All data in the sample is fictitious.
