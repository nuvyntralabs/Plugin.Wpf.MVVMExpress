# Plugin.Wpf.MVVMExpress.Dialogs

`WpfDialogs` adapts `IDialogs` to `MessageBox`. `WpfNotifier` draws an `AdornerLayer` toast and never wraps `Window.Content`.

```csharp
o.UseDialogs();
await Dialogs.AlertAsync("Saved", "The item is stored.");
await notifier.ToastAsync("Saved");
```

ViewModels must not call `MessageBox.Show`. Use `IDialogs` / `INotifier`.

License: MIT.
