# Getting started

Scaffold an app:

```bash
dotnet new install Plugin.Wpf.MVVMExpress.Templates
dotnet new wpf-mvvmexpress -n MyApp
```

Or add the packages to an existing WPF project:

```bash
dotnet add package Plugin.Wpf.MVVMExpress.Core
dotnet add package Plugin.Wpf.MVVMExpress
dotnet add package Plugin.Wpf.MVVMExpress.Navigation
dotnet add package Plugin.Wpf.MVVMExpress.Dialogs
```

```csharp
var builder = Host.CreateApplicationBuilder();
builder.Services.AddSingleton<IAuthState, DemoAuthState>();
builder.Services.UseWpfMvvmExpress(o => o
    .UseFrameNavigation((nav, _) => nav
        .Map<LoginViewModel, LoginPage>("login")
        .Map<HomeViewModel, HomePage>("home"))
    .UseDialogs()
    .UseAuth<LoginViewModel>());
builder.Services.AddSingleton<MainWindow>();
var host = builder.Build();
await host.StartAsync();
host.Services.GetRequiredService<MainWindow>().Show();
```

Add a `Frame` named `NavigationHost` to `MainWindow`. Wrap the tree in `AdornerDecorator` for toasts.

Demo credentials in Playground: `demo@mvvmexpress.dev` / `secret`.

After sign-in, `ResetAsync<HomeViewModel>()` replaces the Frame journal so Back cannot return to login.

Do not call `MessageBox.Show` or `Frame.Navigate` from a ViewModel.
