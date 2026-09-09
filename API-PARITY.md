# API parity — Maui 1.3 vs WPF 1.0

| Surface | Status |
| --- | --- |
| Core ViewModel / commands / AsyncState / Outcome / messenger | Port |
| `INavigator` method surface | Port |
| `UseAuth<TChallenge>` / `GuardedNavigator` | Port |
| Validation / Pagination / Testing | Port |
| `UseMauiApp` / `UseMvvmExpress` | Adapt → `UseWpfMvvmExpress` |
| `MauiMainThread` | Adapt → `DispatcherMainThread` |
| Lifecycle behavior | Adapt → Loaded / Unloaded attached property |
| `MauiPageNavigator` | Adapt → `WpfFrameNavigator` |
| Modal stack | Adapt → owned `Window.Show` |
| Multi-window | Enhance — first-class `IWindowContext` per `Window` |
| `MauiDialogs` | Adapt → `MessageBox` |
| Toast overlay | Adapt → `AdornerLayer` |
| Form XAML `Validation.For` | Adapt → `INotifyDataErrorInfo` on `WpfFormViewModel` |
| Shell / `UseShell` | Skip |
| `UseDeepLinks` | Skip |
| `UseSecureSessionAuth` | Skip |
| KeyboardManager / LeakAnalyser / native plugins | Skip |
| Source generators | Skip |
| Templates / VS Code / Visual Studio extensions | Port — `wpf-mvvmexpress` / `wpf-mvvmexpress-page`; wrappers call `dotnet new` |
