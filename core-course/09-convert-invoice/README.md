# Core course, lesson 9 — converting an invoice

Converts the received EN 16931 invoice with `IEInvoiceConverter` into BASIC and into XRechnung. Every change of
content is listed with path, identifier and kind; nothing is invented. BASIC is written and valid; XRechnung lacks values
the source does not carry (among others the Leitweg-ID and the seller contact), so the verdict names the rules and nothing is written.

## Run

```bash
dotnet run
```

The program exits with 1 if BASIC is not written or XRechnung is written. Expected output: see [`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

The file in `inbox/` is the sample invoice of the suite (written by the suite, fictitious data).
