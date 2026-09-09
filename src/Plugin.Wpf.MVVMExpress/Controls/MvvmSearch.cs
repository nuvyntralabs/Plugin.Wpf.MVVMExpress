using System.Windows.Controls;

namespace Plugin.Wpf.MVVMExpress.Controls;

/// <summary>
/// Text box intended for <c>SearchQuery.Text</c> two-way bindings.
/// Bind <c>Text="{Binding Query.Text, UpdateSourceTrigger=PropertyChanged}"</c> — do not use a SearchBox.
/// </summary>
public sealed class MvvmSearch : TextBox
{
}
