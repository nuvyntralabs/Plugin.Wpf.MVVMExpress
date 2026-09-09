# Plugin.Wpf.MVVMExpress.Validation

DataAnnotations validation for **MVVMExpress** (`IValidator`).

[![NuGet](https://img.shields.io/nuget/v/Plugin.Wpf.MVVMExpress.Validation.svg?label=NuGet)](https://www.nuget.org/packages/Plugin.Wpf.MVVMExpress.Validation)

```csharp
public sealed class Product
{
  [Required]
  public string Name { get; set; } = "";
}

var summary = DataAnnotationsValidator.Instance.Validate(product);
if (!summary.IsValid)
  await dialogs.AlertAsync("Invalid", summary.ToString());
```

FluentValidation stays an optional app-level adapter. Trim: the package ships `ILLink.Descriptors.xml` for `Required`, `MinLength`, `MaxLength`, `StringLength`, `Range`, `RegularExpression`, `EmailAddress`, `Compare`, and `MustMatch`. Custom attributes need an app-level descriptor.

## Install

```bash
dotnet add package Plugin.Wpf.MVVMExpress.Validation
```

Target framework: `net10.0`. Depends on [Core](https://www.nuget.org/packages/Plugin.Wpf.MVVMExpress.Core). Version `0.1.1-preview`.

## Related

For WPF bindings use `WpfFormViewModel` (`INotifyDataErrorInfo`) with `ValidatesOnNotifyDataErrors=True`. Alternatives: FluentValidation, CommunityToolkit.Mvvm `ObservableValidator`.

Product docs: [repository README](https://github.com/nuvyntralabs/Plugin.Wpf.MVVMExpress). License: MIT.
