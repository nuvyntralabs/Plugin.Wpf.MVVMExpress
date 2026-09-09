using Plugin.Wpf.MVVMExpress.Navigation;

namespace Plugin.Wpf.MVVMExpress.Dialogs;

/// <summary>WPF <see cref="INotifier"/> that shows an AdornerLayer toast.</summary>
public sealed class WpfNotifier : INotifier
{
    private readonly IToastPresenter _presenter;

    /// <summary>Creates a notifier. Tests inject <paramref name="presenter"/>.</summary>
    public WpfNotifier(IToastPresenter? presenter = null, IWindowContext? window = null)
        => _presenter = presenter ?? new WpfToastPresenter(window);

    /// <inheritdoc />
    public Task ToastAsync(string message, TimeSpan? duration = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        cancellationToken.ThrowIfCancellationRequested();
        return _presenter.ShowAsync(message, duration ?? TimeSpan.FromSeconds(2), cancellationToken);
    }
}
