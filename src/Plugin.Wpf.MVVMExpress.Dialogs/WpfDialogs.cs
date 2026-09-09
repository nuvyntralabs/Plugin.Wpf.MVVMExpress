using System.Windows;
using Plugin.Wpf.MVVMExpress.Hosting;
using Plugin.Wpf.MVVMExpress.Navigation;
using Plugin.Wpf.MVVMExpress.Outcome;
using Plugin.Wpf.MVVMExpress.Threading;

namespace Plugin.Wpf.MVVMExpress.Dialogs;

/// <summary>WPF <see cref="MessageBox"/> adapter. Resolves the owner window and hops to <see cref="IMainThread"/>.</summary>
public sealed class WpfDialogs : IDialogs
{
    private readonly IWindowContext _window;
    private readonly IMainThread _main;

    /// <summary>Creates dialogs for <paramref name="window"/>.</summary>
    public WpfDialogs(IWindowContext? window = null, IMainThread? mainThread = null)
    {
        _window = window ?? WindowContext.Default;
        _main = mainThread ?? NotificationMarshaller.Current ?? ImmediateMainThread.Instance;
    }

    /// <inheritdoc />
    public Task AlertAsync(string title, string message, string cancel = "OK", CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _main.InvokeAsync(() => Show(title, message, MessageBoxButton.OK), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ConfirmAsync(string title, string message, string accept = "OK", string cancel = "Cancel", CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var accepted = false;
        await _main.InvokeAsync(
            () => accepted = Show(title, message, MessageBoxButton.OKCancel) == MessageBoxResult.OK,
            cancellationToken).ConfigureAwait(false);
        return accepted;
    }

    /// <inheritdoc />
    public Task ErrorAsync(ErrorInfo error, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(error);
        return AlertAsync("Error", error.Message, cancellationToken: cancellationToken);
    }

    private MessageBoxResult Show(string title, string message, MessageBoxButton buttons)
    {
        var owner = WpfWindowContext.TryGetWindow(_window);
        return owner is null
            ? MessageBox.Show(message, title, buttons)
            : MessageBox.Show(owner, message, title, buttons);
    }
}
