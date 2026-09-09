# Plugin.Wpf.MVVMExpress

WPF host for MVVMExpress. Target: `net10.0-windows10.0.17763.0` with `UseWPF`. DI, dispatcher, window context, and Loaded/Unloaded lifecycle.

Depends on [Plugin.Wpf.MVVMExpress.Core](https://www.nuget.org/packages/Plugin.Wpf.MVVMExpress.Core).

```csharp
var builder = Host.CreateApplicationBuilder();
builder.Services.UseWpfMvvmExpress(o => o
    .UseFrameNavigation((nav, _) => nav
        .Map<HomeViewModel, HomePage>("home"))
    .UseDialogs()
    .UseAuth<LoginViewModel>());
```

`UseWpfMvvmExpress` calls `AddMvvmExpress()`, replaces `IMainThread` with `DispatcherMainThread`, and maps `IWindowContext` to `WpfWindowContext`. `UseFrameNavigation` / `UseDialogs` live in the Navigation and Dialogs packages.

## Install

```bash
dotnet add package Plugin.Wpf.MVVMExpress.Core
dotnet add package Plugin.Wpf.MVVMExpress
```

Version `0.1.0-preview`. Shared / test code can stay on Core + `AddMvvmExpress()` without this package.

License: MIT. Niladri Padhy / MauiEssentials.
