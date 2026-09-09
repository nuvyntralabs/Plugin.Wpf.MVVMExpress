# WpfApp1

WPF app scaffolded with **Plugin.Wpf.MVVMExpress**.

```bash
dotnet new install Plugin.Wpf.MVVMExpress.Templates
dotnet new wpf-mvvmexpress -n WpfApp1
```

Sign in with `demo@mvvmexpress.dev` / `secret`. There is no Shell — navigation uses a `Frame` named `NavigationHost`.

Add a page:

```bash
dotnet new wpf-mvvmexpress-page -n Catalog --namespace WpfApp1
```

Then register `services.AddCatalog()` and `.Map<CatalogViewModel, CatalogPage>("catalog")` in `App.xaml.cs`.
