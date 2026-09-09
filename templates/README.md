# WPF MVVMExpress templates

Install the packed template, then scaffold an app:

```bash
dotnet new install Plugin.Wpf.MVVMExpress.Templates
dotnet new wpf-mvvmexpress -n MyApp
dotnet new wpf-mvvmexpress-page -n Catalog --namespace MyApp
```

| Short name | Creates |
| --- | --- |
| `wpf-mvvmexpress` | WPF app: login replace-root, home list, details, form, tests. Frame named `NavigationHost`. |
| `wpf-mvvmexpress-page` | XAML page, ViewModel, service, `Add{Name}()`, `{Binding}` and `Command` |

There is no Shell. Sign in with `demo@mvvmexpress.dev` / `secret`.

IDE extensions (same `dotnet new` commands): [VS Code Marketplace](https://marketplace.visualstudio.com/search?term=WPF%20MVVMExpress&target=VSCode&category=All%20categories&sortBy=Relevance) · [Visual Studio Marketplace](https://marketplace.visualstudio.com/search?term=WPF%20MVVMExpress&target=VS&category=All%20categories&vsVersion=&sortBy=Relevance). Details: [extensions/README.md](../extensions/README.md).

From this repo (no NuGet install of the template pack):

```bash
dotnet new install templates/wpf-app
dotnet new install templates/page
dotnet new wpf-mvvmexpress -n MyApp -o $TMPDIR/MyApp
```

This is not Plugin.Maui.MVVMExpress.Templates.
