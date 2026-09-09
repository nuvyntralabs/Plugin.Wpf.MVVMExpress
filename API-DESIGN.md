# Plugin.Wpf.MVVMExpress Public API Design

**0.1.0-preview** contract. Namespaces start with `Plugin.Wpf.MVVMExpress`. Core shapes match Maui 1.3 so a ViewModel ports with a namespace swap. This is **not** a type-forward of `Plugin.Maui.MVVMExpress.*`.

## Hosting

```csharp
services.AddMvvmExpress();
services.AddWpfMvvmExpress(configure);
builder.UseWpfMvvmExpress(configure);
options.UseFrameNavigation(configure);
options.UseDialogs();
options.UseAuth<TChallenge>();
```

## Core (shipped)

`ObservableModel`, `ViewModel`, `PageViewModel`, `ModelCommand`, `AsyncModelCommand`, `AsyncState<T>`, `Outcome`, `IMessageHub`, `INavigator`, `IPageNavigator`, `InMemoryNavigator`, `GuardedNavigator`, `IDialogs`, `INotifier`, `IMainThread`, `IWindowContext`, `FormViewModel`, `SectionHostViewModel`, `IAuthState`, `ICache`, `IConnectivityProbe`.

## WPF hosts (shipped)

- `DispatcherMainThread`
- `WpfWindowContext.For(Window)` / `.Current`
- `ViewModelLifecycle.SetAuto`
- `WpfFrameNavigator.Map<TViewModel, TView>`
- `WpfDialogs` / `WpfNotifier` / `WpfToastPresenter`
- `WpfFormViewModel` (`INotifyDataErrorInfo`)

## Skipped in 0.1

Shell, `UseDeepLinks`, `UseSecureSessionAuth`, source generators, templates, Reactive, CommunityToolkit compatibility, `NavigateForResultAsync`.
