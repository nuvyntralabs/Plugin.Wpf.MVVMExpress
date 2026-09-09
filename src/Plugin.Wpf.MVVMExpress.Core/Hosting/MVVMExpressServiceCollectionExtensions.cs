using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Plugin.Wpf.MVVMExpress.Busy;
using Plugin.Wpf.MVVMExpress.Caching;
using Plugin.Wpf.MVVMExpress.Composition;
using Plugin.Wpf.MVVMExpress.Connectivity;
using Plugin.Wpf.MVVMExpress.Dialogs;
using Plugin.Wpf.MVVMExpress.Errors;
using Plugin.Wpf.MVVMExpress.Files;
using Plugin.Wpf.MVVMExpress.Flags;
using Plugin.Wpf.MVVMExpress.Media;
using Plugin.Wpf.MVVMExpress.Messaging;
using Plugin.Wpf.MVVMExpress.Navigation;
using Plugin.Wpf.MVVMExpress.Operations;
using Plugin.Wpf.MVVMExpress.Permissions;
using Plugin.Wpf.MVVMExpress.Diagnostics;
using Plugin.Wpf.MVVMExpress.State;
using Plugin.Wpf.MVVMExpress.Threading;

namespace Plugin.Wpf.MVVMExpress.Hosting;

/// <summary>Registers Core services for tests, samples, and <c>UseMvvmExpress</c>.</summary>
public static class MVVMExpressServiceCollectionExtensions
{
    /// <summary>Adds Core singletons used by ViewModels.</summary>
    /// <param name="services">Service collection.</param>
    public static IServiceCollection AddMvvmExpress(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddSingleton<IMessageHub, MessageHub>();
        services.TryAddSingleton<IBusyGate, BusyGate>();
        services.TryAddSingleton<IErrorSink, NullErrorSink>();
        services.TryAddSingleton<ICache, MemoryCache>();
        services.TryAddSingleton<IConnectivityProbe, InMemoryConnectivityProbe>();
        services.TryAddSingleton<IWindowContext>(_ => WindowContext.Default);
        services.TryAddSingleton<IWindowNavigatorRegistry, WindowNavigatorRegistry>();
        services.TryAddSingleton<InMemoryNavigator>();
        services.TryAddSingleton<INavigator>(sp => sp.GetRequiredService<InMemoryNavigator>());
        services.TryAddSingleton<IPageNavigator>(sp => sp.GetRequiredService<InMemoryNavigator>());
        services.TryAddSingleton<IMainThread>(_ => ImmediateMainThread.Instance);
        services.TryAddSingleton<IDialogs, NullDialogs>();
        services.TryAddSingleton<INotifier>(_ => NullDialogs.Instance);
        services.TryAddSingleton<ICachedFetcher>(sp =>
            new CachedFetcher(sp.GetRequiredService<ICache>(), sp.GetService<IConnectivityProbe>()));
        services.TryAddSingleton<IOperationExecutor>(sp =>
            new OperationExecutor(sp.GetService<IBusyGate>(), sp.GetService<IErrorSink>()));
        services.TryAddSingleton<IViewModelScopeFactory>(sp => new ServiceViewModelScopeFactory(sp));
        services.TryAddSingleton<IFeatureSwitch, MemoryFeatureSwitch>();
        services.TryAddSingleton<IPermissionGate>(_ => AllowAllPermissionGate.Instance);
        services.TryAddSingleton<IFileStore, MemoryFileStore>();
        services.TryAddSingleton<IMediaPicker>(_ => NullMediaPicker.Instance);
        services.TryAddSingleton<IStateStore, MemoryStateStore>();
        services.TryAddSingleton<IMvvmExpressDiagnostics>(_ => NullDiagnostics.Instance);
        return services;
    }
}
