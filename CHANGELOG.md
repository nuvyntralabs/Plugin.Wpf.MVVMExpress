# Changelog

## 0.1.0-preview

- Independent WPF family (no `Plugin.Maui.MVVMExpress.*` package references).
- Core, Validation, Pagination, Testing ported to `Plugin.Wpf.MVVMExpress` namespaces.
- Host: `UseWpfMvvmExpress`, `DispatcherMainThread`, `WpfWindowContext`, Loaded/Unloaded lifecycle.
- Navigation: `WpfFrameNavigator`, modal owned windows, `UseAuth<TChallenge>()`.
- Dialogs: `WpfDialogs` (`MessageBox`) and `AdornerLayer` toasts.
- Playground sample: login replace-root, list, form, toast, second window.
