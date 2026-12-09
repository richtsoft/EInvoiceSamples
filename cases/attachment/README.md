# Case study: invoice with an attachment

A timesheet goes with the invoice as a supporting document (BG-24: BT-122 to BT-125), embedded in the XML of a
hybrid PDF in profile EN 16931. The sample imports the PDF again and checks that the attachment arrives
byte for byte.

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
