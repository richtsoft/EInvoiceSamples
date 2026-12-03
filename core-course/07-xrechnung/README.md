# Core course, lesson 7 — XRechnung

Changes the profile to XRechnung. The first try with the calculated invoice of lesson 5, now sent to a public
authority, is refused on purpose (`BR-DE-15` Leitweg-ID, `BR-DE-2` seller contact, electronic addresses);
`ForPublicAuthority` adds what XRechnung requires, and the completed invoice is valid.

## Run

```bash
dotnet run
```

The program exits with 1 if the completed invoice is not valid. Expected output: see
[`expected-output.txt`](expected-output.txt).

## Package

- `Richtsoft.EInvoice.Germany.Zugferd.V2_5_2` — version pinned in [`Directory.Build.props`](../../Directory.Build.props)

All data in the sample is fictitious: the authority, its Leitweg-ID, the `.example` addresses, and the phone number
from the Berlin block 23125 reserved for film and television.
