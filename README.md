# Plugin.Wpf.MVVMExpress

Modular MVVM for **WPF** on .NET 11: ViewModels, async commands, Frame navigation, dialogs, validation, pagination.

**Product:** MVVMExpress (WPF family)
**Package prefix:** `Plugin.Wpf.MVVMExpress`
**Status:** `1.0.1` (stable)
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

## Templates and IDE extensions

```bash
dotnet new install Plugin.Wpf.MVVMExpress.Templates
dotnet new wpf-mvvmexpress -n MyApp
dotnet new wpf-mvvmexpress-page -n Catalog --namespace MyApp
```

| Host | How |
| --- | --- |
| CLI | [`Plugin.Wpf.MVVMExpress.Templates`](https://www.nuget.org/packages/Plugin.Wpf.MVVMExpress.Templates) |
| Visual Studio Code | Search [WPF MVVMExpress](https://marketplace.visualstudio.com/search?term=WPF%20MVVMExpress&target=VSCode&category=All%20categories&sortBy=Relevance) |
| Visual Studio 2022+ | Search [WPF MVVMExpress](https://marketplace.visualstudio.com/search?term=WPF%20MVVMExpress&target=VS&category=All%20categories&vsVersion=&sortBy=Relevance) |

Extensions install the NuGet template pack and run `dotnet new`. They do not embed a second scaffold. Marketplace publish is manual from the `ide-extensions` workflow artifact.

## Packages

| Package | TFM | Role |
| --- | --- | --- |
| `Plugin.Wpf.MVVMExpress.Core` | `net11.0` | ViewModels, commands, state, abstractions |
| `Plugin.Wpf.MVVMExpress` | `net11.0-windows10.0.17763.0` | Host, dispatcher, lifecycle |
| `Plugin.Wpf.MVVMExpress.Navigation` | `net11.0-windows10.0.17763.0` | `WpfFrameNavigator` |
| `Plugin.Wpf.MVVMExpress.Dialogs` | `net11.0-windows10.0.17763.0` | MessageBox + AdornerLayer toast |
| `Plugin.Wpf.MVVMExpress.Validation` | `net11.0` | DataAnnotations |
| `Plugin.Wpf.MVVMExpress.Pagination` | `net11.0` | Lists / search |
| `Plugin.Wpf.MVVMExpress.Testing` | `net11.0` | Fakes / leak probe |
| `Plugin.Wpf.MVVMExpress.Templates` | `net11.0` | `dotnet new wpf-mvvmexpress` / `wpf-mvvmexpress-page` |

Playground: `samples/Playground`. Docs: [getting started](docs/getting-started.md) · [API design](API-DESIGN.md) · [parity](API-PARITY.md).

Usual WPF alternative: [CommunityToolkit.Mvvm](https://www.nuget.org/packages/CommunityToolkit.Mvvm).
