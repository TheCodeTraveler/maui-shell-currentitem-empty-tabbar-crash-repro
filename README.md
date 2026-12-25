# Shell.CurrentItem = a TabBar with no visible tabs throws

Setting `Shell.CurrentItem` to a `TabBar` with no visible tabs throws `NullReferenceException`.

```shell
dotnet run -c Release -- bug
```

It needs only the .NET SDK 11.0.100 or later (no workload or device). The package is Microsoft.Maui.Controls 11.0.20.

| Case | What it does | Expected from the run |
|---|---|---|
| `bug` | Sets `CurrentItem`, then shows or adds the tab | `NullReferenceException` for both |
| `control` | Shows the tab without setting `CurrentItem` | The tab's page is the current page |
| `fix` | Workaround: shows the tab, then sets `CurrentItem` | The tab's page is the current page |

A case exits with code 0 when it behaves as the table says, so CI is green only when the bug shows and the other cases are clean.

To try another version: `dotnet run -c Release -p:MauiVersion=<version> -- bug`

- Issue: https://github.com/dotnet/maui/issues/42450
- CI run: https://github.com/TheCodeTraveler/maui-shell-currentitem-empty-tabbar-crash-repro/actions/runs/51824944858

Drafted by Brandon's Claude (AI) on Brandon's behalf.
