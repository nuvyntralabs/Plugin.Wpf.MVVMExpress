# Plugin.Wpf.MVVMExpress Architecture

Independent WPF MVVM family. **0.1.2-preview.** Aligned with the Plugin.Maui.MVVMExpress 1.3 Core contract, but **not** a package reference to that family.

## Principles

1. Core is UI-framework-free (`net10.0`). No WPF, no MAUI.
2. Host / Navigation / Dialogs target `net10.0-windows10.0.17763.0` with `UseWPF`.
3. ViewModels depend on `INavigator`, `IDialogs`, `IMainThread` — never `MessageBox` or `Frame`.
4. One navigator per `Window` (`IWindowContext` / `WindowNavigatorRegistry`).
5. No sibling MauiEssentials `PackageReference`. Apps may compose shared `net10.0` libraries themselves.
6. No Shell. Frame + `SectionHostViewModel` cover stack and in-place tabs.

## Packages

- `Plugin.Wpf.MVVMExpress.Core` — ViewModels, commands, state, navigation abstractions
- `Plugin.Wpf.MVVMExpress` — `UseWpfMvvmExpress`, `DispatcherMainThread`, lifecycle
- `Plugin.Wpf.MVVMExpress.Navigation` — `WpfFrameNavigator`
- `Plugin.Wpf.MVVMExpress.Dialogs` — `WpfDialogs`, AdornerLayer toasts
- `Plugin.Wpf.MVVMExpress.Validation` / `.Pagination` / `.Testing`
- `Plugin.Wpf.MVVMExpress.Templates` — `dotnet new wpf-mvvmexpress` / `wpf-mvvmexpress-page`

## Host

```csharp
builder.Services.UseWpfMvvmExpress(o => o
    .UseFrameNavigation((nav, _) => nav.Map<HomeViewModel, HomePage>("home"))
    .UseDialogs()
    .UseAuth<LoginViewModel>());
```

Put a `Frame` named `NavigationHost` in the window. Wrap content in `AdornerDecorator` so toasts can draw without replacing `Content`.
