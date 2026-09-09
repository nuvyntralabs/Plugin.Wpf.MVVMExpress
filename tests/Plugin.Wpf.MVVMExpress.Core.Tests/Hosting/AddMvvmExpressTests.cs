using Microsoft.Extensions.DependencyInjection;
using Plugin.Wpf.MVVMExpress.Caching;
using Plugin.Wpf.MVVMExpress.Composition;
using Plugin.Wpf.MVVMExpress.Connectivity;
using Plugin.Wpf.MVVMExpress.Dialogs;
using Plugin.Wpf.MVVMExpress.Files;
using Plugin.Wpf.MVVMExpress.Flags;
using Plugin.Wpf.MVVMExpress.Hosting;
using Plugin.Wpf.MVVMExpress.Media;
using Plugin.Wpf.MVVMExpress.Messaging;
using Plugin.Wpf.MVVMExpress.Navigation;
using Plugin.Wpf.MVVMExpress.Operations;
using Plugin.Wpf.MVVMExpress.Permissions;
using Plugin.Wpf.MVVMExpress.Threading;

namespace Plugin.Wpf.MVVMExpress.Core.Tests.Hosting;

public sealed class AddMvvmExpressTests
{
    [Fact]
    public void AddMvvmExpress_RegistersCoreSingletons()
    {
        using var provider = new ServiceCollection().AddMvvmExpress().BuildServiceProvider();
        Assert.IsType<MessageHub>(provider.GetRequiredService<IMessageHub>());
        Assert.IsType<MemoryCache>(provider.GetRequiredService<ICache>());
        Assert.IsType<InMemoryConnectivityProbe>(provider.GetRequiredService<IConnectivityProbe>());
        var navigator = Assert.IsType<InMemoryNavigator>(provider.GetRequiredService<INavigator>());
        Assert.Same(navigator, provider.GetRequiredService<IPageNavigator>());
        Assert.Same(ImmediateMainThread.Instance, provider.GetRequiredService<IMainThread>());
        Assert.IsType<NullDialogs>(provider.GetRequiredService<IDialogs>());
        Assert.Same(NullDialogs.Instance, provider.GetRequiredService<INotifier>());
        Assert.Equal("default", provider.GetRequiredService<IWindowContext>().WindowId);
        Assert.IsType<WindowNavigatorRegistry>(provider.GetRequiredService<IWindowNavigatorRegistry>());
        Assert.IsType<CachedFetcher>(provider.GetRequiredService<ICachedFetcher>());
        Assert.IsType<OperationExecutor>(provider.GetRequiredService<IOperationExecutor>());
        Assert.IsType<ServiceViewModelScopeFactory>(provider.GetRequiredService<IViewModelScopeFactory>());
        Assert.IsType<MemoryFeatureSwitch>(provider.GetRequiredService<IFeatureSwitch>());
        Assert.Same(AllowAllPermissionGate.Instance, provider.GetRequiredService<IPermissionGate>());
        Assert.IsType<MemoryFileStore>(provider.GetRequiredService<IFileStore>());
        Assert.Same(NullMediaPicker.Instance, provider.GetRequiredService<IMediaPicker>());
    }
}
