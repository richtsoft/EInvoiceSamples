# Richtsoft.EInvoice — samples

Runnable samples that show how to build the e-invoicing suite **Richtsoft.EInvoice** into your own .NET applications.
Every sample is a project of its own with one `Program.cs`; all of them are in the solution `EInvoiceSamples.slnx`.

> The samples use version 1.0.0 of the suite from nuget.org. They grow course by course.

## Prerequisites

- **.NET 10 SDK** (the version is fixed in [`global.json`](global.json))
- The packages `Richtsoft.*` from nuget.org. `dotnet restore` fetches them; no other package source is needed.
- No licence key is needed to build and run the samples. Without a key the build reports the warning `RSEINV0001`,
  a notice and not an error; see [Building without a licence key](quickstart/README.md#building-without-a-licence-key).

## Folders

| Folder | Content |
|---|---|
| [`quickstart/`](quickstart/) | Three recipes: create an e-invoice, validate a field, import a received invoice |
| [`core-course/`](core-course/) | Core course, one new concept per lesson |
| [`cases/`](cases/) | Case studies: one business case per sample |
| [`demo/`](demo/) | A small sample without the suite: invoice totals according to EN 16931 |

The version of the suite is pinned in one place: `RichtsoftSuiteVersion` in [`Directory.Build.props`](Directory.Build.props).
Every sample that prints a result has an `expected-output.txt` with the exact console output.

## Build and run

```bash
dotnet build EInvoiceSamples.slnx
dotnet run --project quickstart/01-create-invoice
```

## Licence

The samples are licensed under MIT-0 ([`LICENSE`](LICENSE)). The font in [`fonts/`](fonts/) has its own licence
(SIL Open Font License 1.1, see [`fonts/LiberationSans-2.1.5/LICENSE`](fonts/LiberationSans-2.1.5/LICENSE)).
