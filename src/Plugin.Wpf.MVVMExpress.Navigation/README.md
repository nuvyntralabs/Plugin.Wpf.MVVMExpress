# Plugin.Wpf.MVVMExpress.Navigation

`WpfFrameNavigator` maps ViewModel types to `Page` or `UserControl` instances on a WPF `Frame`. Modal views open as owned `Window`s. `INavigator` and `GuardedNavigator` live in Core.

```csharp
o.UseFrameNavigation((nav, _) => nav
    .Map<LoginViewModel, LoginPage>("login")
    .Map<HomeViewModel, HomePage>("home"));

await navigator.ResetAsync<HomeViewModel>();
```

Put a `Frame` named `NavigationHost` in `MainWindow`. There is no Shell host on WPF.

License: MIT.
