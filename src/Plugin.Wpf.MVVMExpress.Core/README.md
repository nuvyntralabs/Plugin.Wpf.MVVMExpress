# Plugin.Wpf.MVVMExpress.Core

UI-framework-free MVVM primitives for **.NET**. No WPF or MAUI reference.

`ObservableModel`, `ViewModel` lifecycle, async commands, `AsyncState<T>`, `Outcome`, messaging, `INavigator`, `ICache`, and `IAuthState`.

```csharp
public sealed class HomeViewModel : ViewModel
{
  public AsyncState<IReadOnlyList<Product>> Products { get; } = new();
  public AsyncModelCommand RefreshCommand { get; }

  public HomeViewModel(ICatalog catalog)
  {
    RefreshCommand = new AsyncModelCommand(
      ct => Products.LoadAsync(token => catalog.ListAsync(token), ct));
  }
}
```

## Install

```bash
dotnet add package Plugin.Wpf.MVVMExpress.Core
```

Target framework: `net10.0`. Version `0.1.0-preview`.

```csharp
services.AddMvvmExpress(); // tests and shared libraries
```

WPF apps also add [Plugin.Wpf.MVVMExpress](https://www.nuget.org/packages/Plugin.Wpf.MVVMExpress) and call `UseWpfMvvmExpress()`.

Do not call `MessageBox.Show` from a ViewModel. Use `IDialogs` / `INavigator`.

License: MIT. Niladri Padhy / MauiEssentials.
