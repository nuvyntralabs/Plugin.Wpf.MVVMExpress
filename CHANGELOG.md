# Changelog

## 1.0.1

- Adds .NET 11. Multi-target libraries keep their existing frameworks and add net11. Single-target libraries are net11.


## 1.0.0

- First stable release. Same Core contract as 0.1.2-preview: Frame navigation, dialogs, validation, pagination, templates, and IDE extensions.
- Host navigator / toast tests and known-limitations doc.

## 0.1.2-preview

- `Plugin.Wpf.MVVMExpress.Templates`: `dotnet new wpf-mvvmexpress` (app) and `wpf-mvvmexpress-page` (item).
- Visual Studio Code (`nuvyntralabs.wpf-mvvmexpress`) and Visual Studio (`nuvyntralabs.WpfMVVMExpress.VisualStudio`) extensions install the template pack and run `dotnet new`.

## 0.1.1-preview

- Debounce coalesces rapid `ExecuteAsync` calls without a 20ms timing gap that could let both runs start on a loaded CI runner.

## 0.1.0-preview

- Independent WPF family (no `Plugin.Maui.MVVMExpress.*` package references).
- Core, Validation, Pagination, Testing ported to `Plugin.Wpf.MVVMExpress` namespaces.
- Host: `UseWpfMvvmExpress`, `DispatcherMainThread`, `WpfWindowContext`, Loaded/Unloaded lifecycle.
- Navigation: `WpfFrameNavigator`, modal owned windows, `UseAuth<TChallenge>()`.
- Dialogs: `WpfDialogs` (`MessageBox`) and `AdornerLayer` toasts.
- Playground sample: login replace-root, list, form, toast, second window.
