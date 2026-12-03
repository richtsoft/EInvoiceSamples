# Core course, lesson 3 — groups and limits

Three short parts: the "or" rule BR-DE-16 (VAT ID or tax number or tax representative) with the outcome of the one
rule; a credit transfer form whose payment card (BG-18) and direct debit (BG-19) are declared empty, so fewer rules
stay open; and the grand total (BT-112) alone, which field validation cannot decide (`IsValid: False`).

## Run

```bash
dotnet run
```

Expected output: see [`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

All data in the sample is fictitious; addresses use the reserved domain `.example`.
