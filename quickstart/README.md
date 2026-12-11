# Quickstart

Quickstart course: three recipes, first success in ten minutes; sample 04 shows the three tasks at a glance. Needs the .NET 10 SDK and the packages
`Richtsoft.*` (see the README in the root folder).

| Sample | What it shows | Packages |
|---|---|---|
| [`01-create-invoice`](01-create-invoice/README.md) | Invoice model → hybrid PDF (EN 16931); the suite calculates the amounts | `Richtsoft.EInvoice.Germany` |
| [`02-validate-a-field`](02-validate-a-field/README.md) | Validate one field (BT-43) against the rules, without an invoice | `Richtsoft.EInvoice.Germany` |
| [`03-import-invoice`](03-import-invoice/README.md) | Import a received invoice and validate it: one call, one verdict | `Richtsoft.EInvoice.Germany` |
| [`04-at-a-glance`](04-at-a-glance/README.md) | The three tasks at a glance: validate a received invoice, create an XRechnung, validate one field | `Richtsoft.EInvoice.Germany` |

## Building without a licence key

The suite works fully without a licence key. If the key is missing, the build reports the warning `RSEINV0001` — a notice,
not an error. Put the key into the environment variable `RICHTSOFT_EINVOICE_LICENSE_TOKEN` or into the file
`.richtsoft/einvoice-license.token` in your user profile; then the warning goes away.

If your build turns MSBuild warnings into errors (`-warnaserror` or `MSBuildTreatWarningsAsErrors`), exempt exactly this one
identifier instead of switching off all warnings:

```xml
<WarningsNotAsErrors>$(WarningsNotAsErrors);RSEINV0001</WarningsNotAsErrors>
```

The samples do the same (see `Directory.Build.props`).
