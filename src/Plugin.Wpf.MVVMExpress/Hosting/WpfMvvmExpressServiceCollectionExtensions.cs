using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
#if DEBUG
using Plugin.Wpf.MVVMExpress.Diagnostics;
#endif
using Plugin.Wpf.MVVMExpress.Generated;
using Plugin.Wpf.MVVMExpress.Navigation;
using Plugin.Wpf.MVVMExpress.Threading;

namespace Plugin.Wpf.MVVMExpress.Hosting;

/// <summary>WPF host entry point.</summary>
public static class WpfMvvmExpressServiceCollectionExtensions
{
    /// <summary>Registers Core services and the WPF dispatcher.</summary>
    /// <param name="services">Service collection.</param>
    /// <param name="configure">Optional options.</param>
    public static IServiceCollection AddWpfMvvmExpress(
        this IServiceCollection services,
        Action<MvvmExpressOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        var options = new MvvmExpressOptions();
        configure?.Invoke(options);
        return UseWpfMvvmExpress(services, options);
    }

    /// <summary>Registers Core services and the WPF dispatcher.</summary>
    /// <param name="builder">Generic host builder.</param>
    /// <param name="configure">Optional options.</param>
    public static IHostApplicationBuilder UseWpfMvvmExpress(
        this IHostApplicationBuilder builder,
        Action<MvvmExpressOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.AddWpfMvvmExpress(configure);
        return builder;
    }

    /// <summary>Registers Core services and the WPF dispatcher on <paramref name="services"/>.</summary>
    public static IServiceCollection UseWpfMvvmExpress(
        this IServiceCollection services,
        Action<MvvmExpressOptions>? configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        var options = new MvvmExpressOptions();
        configure?.Invoke(options);
        return UseWpfMvvmExpress(services, options);
    }

    private static IServiceCollection UseWpfMvvmExpress(IServiceCollection services, MvvmExpressOptions options)
    {
        services.AddSingleton(options);
        services.AddMvvmExpress();
        var main = new DispatcherMainThread();
        services.RemoveAll<IMainThread>();
        services.AddSingleton<IMainThread>(main);
        NotificationMarshaller.Current = main;
        NotificationMarshaller.MarshalNotifications = options.MarshalNotifications;
        services.RemoveAll<IWindowContext>();
        services.AddSingleton<IWindowContext>(_ => WpfWindowContext.Current);
#if DEBUG
        if (options.EnableDiagnostics)
        {
            var diagnostics = new CallbackDiagnostics(static (area, message) =>
                System.Diagnostics.Debug.WriteLine($"[MVVMExpress:{area}] {message}"));
            services.RemoveAll<IMvvmExpressDiagnostics>();
            services.AddSingleton<IMvvmExpressDiagnostics>(_ => diagnostics);
            NotificationMarshaller.Diagnostics = diagnostics;
        }
#endif
        options.ApplyRegistrations(services);
        if (options.ApplyGeneratedRegistrations)
        {
            GeneratedRegistrationHooks.Apply(services);
        }

        if (options.AuthChallengeViewModel is { } challenge)
        {
            services.AddAuth(challenge, options.ForwardNavigationFailures);
        }

        return services;
    }
}
