# Case study: all six profiles

The same invoice as XML and hybrid PDF in MINIMUM, BASIC WL, BASIC, EN 16931, EXTENDED and XRechnung, each
imported again. The output shows how many lines come back and which profiles are an e-invoice in Germany (from
the contract, not a verdict of the suite). Each line shows the import of the PDF; the import of the XML is
checked the same way.

## Run

```bash
dotnet run
```

The program exits with 1 if the result differs from the case: a run that should be valid is not, or the import
returns no invoice or another value. Expected output: see
[`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)
- Font: Liberation Sans from [`fonts/`](../../fonts/) (SIL Open Font License 1.1), copied next to the program

All data in the sample is fictitious. Not tax advice.
