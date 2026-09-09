using Plugin.Wpf.MVVMExpress.Dialogs;
using Plugin.Wpf.MVVMExpress.Navigation;
using Plugin.Wpf.MVVMExpress.Threading;

namespace Plugin.Wpf.MVVMExpress.Dialogs.Tests;

public sealed class ToastPresenterTests
{
    [Fact]
    public async Task Toast_WithoutOwnerWindow_DoesNotThrow()
    {
        var presenter = new WpfToastPresenter(WindowContext.Default, ImmediateMainThread.Instance);
        await presenter.ShowAsync("Saved", TimeSpan.FromMilliseconds(1));
    }
}
