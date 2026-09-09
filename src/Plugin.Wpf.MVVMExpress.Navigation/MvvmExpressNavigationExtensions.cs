using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Plugin.Wpf.MVVMExpress.Diagnostics;
using Plugin.Wpf.MVVMExpress.Generated;
using Plugin.Wpf.MVVMExpress.Hosting;
using Plugin.Wpf.MVVMExpress.Threading;

namespace Plugin.Wpf.MVVMExpress.Navigation;

/// <summary>Host options to install <see cref="WpfFrameNavigator"/>.</summary>
public static class MvvmExpressNavigationExtensions
{
    /// <summary>
    /// Registers <see cref="WpfFrameNavigator"/> as <see cref="INavigator"/> / <see cref="IPageNavigator"/>.
    /// Use this for login → replace-root → push. There is no Shell host on WPF.
    /// </summary>
    /// <param name="options">Host options.</param>
    /// <param name="configure">Optional mapping callback.</param>
    public static MvvmExpressOptions UseFrameNavigation(
        this MvvmExpressOptions options,
        Action<WpfFrameNavigator, IServiceProvider>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        return options.AddRegistration(services =>
        {
            services.RemoveAll<INavigator>();
            services.RemoveAll<IPageNavigator>();
            services.AddSingleton<WpfFrameNavigator>(sp =>
            {
                var window = sp.GetService<IWindowContext>();
                var navigator = new WpfFrameNavigator(
                    window,
                    sp,
                    () => WpfVisualTree.CurrentFrame(window),
                    sp.GetService<IMainThread>(),
                    sp.GetService<IMvvmExpressDiagnostics>(),
                    sp.GetService<MvvmExpressOptions>());
                GeneratedRegistrationHooks.ApplyPageMaps((vm, view, route) => navigator.Map(vm, view, route));
                configure?.Invoke(navigator, sp);
                return navigator;
            });
            services.AddSingleton<IPageNavigator>(sp => sp.GetRequiredService<WpfFrameNavigator>());
            services.AddSingleton<INavigator>(sp => sp.GetRequiredService<WpfFrameNavigator>());
        });
    }
}
