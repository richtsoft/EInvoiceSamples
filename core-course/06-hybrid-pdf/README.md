# Core course, lesson 6 — the hybrid PDF

Creates a hybrid PDF (PDF/A-3 with embedded CII XML) with `CreatePdfAsync`, saves it with `SaveAs` and opens the
expert details through `Details`. A first run without a font is refused on purpose (`RS-PRINT-03`).

## Run

```bash
dotnet run
```

The program writes `invoice-l6.pdf` into the current folder and exits with 1 if nothing was saved or the invoice is
not valid. Expected output: see [`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

## Font

PDF/A embeds every font, and the suite ships none. The project copies Liberation Sans 2.1.5 (SIL Open Font License
1.1, [`LICENSE`](../../fonts/LiberationSans-2.1.5/LICENSE)) from [`fonts/`](../../fonts/) next to the program.

All data in the sample is fictitious.
