using System.Windows;
using System.Windows.Controls;
using Plugin.Wpf.MVVMExpress.Composition;

namespace Plugin.Wpf.MVVMExpress.Controls;

/// <summary>Binds a <see cref="ContentControl"/> to <see cref="SectionHostViewModel.Current"/> for in-place tabs.</summary>
public sealed class SectionHostView : ContentControl
{
    static SectionHostView()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(SectionHostView), new FrameworkPropertyMetadata(typeof(SectionHostView)));
    }

    /// <summary>Creates a host that shows <c>Current</c> when the data context is <see cref="ISectionHost"/>.</summary>
    public SectionHostView()
    {
        DataContextChanged += (_, _) => SyncContent();
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        SyncContent();
    }

    private void SyncContent()
    {
        if (DataContext is ISectionHost host)
        {
            Content = host.Current;
        }
    }
}
