# Core course, lesson 8 — a received invoice

Imports the received invoice `RE-2026-0815` once as CII and once as UBL with `ReadFile`: the model, one verdict in
the profile the document names itself, the findings by identifier and the number of discarded fields. Then it imports the
CII file again with a prescribed profile (`ReadSettings.Profile` = XRechnung): the invoice is imported, but not valid
under XRechnung.

## Run

```bash
dotnet run
```

The program exits with 1 if a file yields no invoice model. Expected output: see [`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

The files in `inbox/` are the sample invoices of the suite (written by the suite, fictitious data).
