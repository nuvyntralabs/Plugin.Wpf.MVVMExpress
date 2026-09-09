# Plugin.Wpf.MVVMExpress

Modular MVVM for **WPF** on .NET 10: ViewModels, async commands, Frame navigation, dialogs, validation, pagination.

**Product:** MVVMExpress (WPF family)
**Package prefix:** `Plugin.Wpf.MVVMExpress`
**Status:** `0.1.1-preview`
**This is not** Plugin.Maui.MVVMExpress and does not reference those packages.

[![NuGet](https://img.shields.io/nuget/v/Plugin.Wpf.MVVMExpress.Core.svg?label=NuGet)](https://www.nuget.org/packages/Plugin.Wpf.MVVMExpress.Core)

Author: [Niladri Prasad Padhy](https://github.com/NiladriPadhy) · Catalog: [MauiEssentials](https://github.com/nuvyntralabs/MauiEssentials) · License: MIT

## Install

```bash
dotnet add package Plugin.Wpf.MVVMExpress.Core
dotnet add package Plugin.Wpf.MVVMExpress
dotnet add package Plugin.Wpf.MVVMExpress.Navigation
dotnet add package Plugin.Wpf.MVVMExpress.Dialogs
```

```csharp
builder.Services.UseWpfMvvmExpress(o => o
    .UseFrameNavigation((nav, _) => nav
        .Map<HomeViewModel, HomePage>("home"))
    .UseDialogs()
    .UseAuth<LoginViewModel>());
```

There is no Shell host. Use a `Frame` named `NavigationHost`.

## Packages

| Package | TFM | Role |
| --- | --- | --- |
| `Plugin.Wpf.MVVMExpress.Core` | `net10.0` | ViewModels, commands, state, abstractions |
| `Plugin.Wpf.MVVMExpress` | `net10.0-windows10.0.17763.0` | Host, dispatcher, lifecycle |
| `Plugin.Wpf.MVVMExpress.Navigation` | `net10.0-windows10.0.17763.0` | `WpfFrameNavigator` |
| `Plugin.Wpf.MVVMExpress.Dialogs` | `net10.0-windows10.0.17763.0` | MessageBox + AdornerLayer toast |
| `Plugin.Wpf.MVVMExpress.Validation` | `net10.0` | DataAnnotations |
| `Plugin.Wpf.MVVMExpress.Pagination` | `net10.0` | Lists / search |
| `Plugin.Wpf.MVVMExpress.Testing` | `net10.0` | Fakes / leak probe |

Playground: `samples/Playground`. Docs: [getting started](docs/getting-started.md) · [API design](API-DESIGN.md) · [parity](API-PARITY.md).

Usual WPF alternative: [CommunityToolkit.Mvvm](https://www.nuget.org/packages/CommunityToolkit.Mvvm).
