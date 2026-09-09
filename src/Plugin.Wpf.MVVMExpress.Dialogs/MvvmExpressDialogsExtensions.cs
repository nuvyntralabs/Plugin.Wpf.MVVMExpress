using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Plugin.Wpf.MVVMExpress.Hosting;

namespace Plugin.Wpf.MVVMExpress.Dialogs;

/// <summary>Host option to install <see cref="WpfDialogs"/> and <see cref="WpfNotifier"/>.</summary>
public static class MvvmExpressDialogsExtensions
{
    /// <summary>Replaces <see cref="IDialogs"/> / <see cref="INotifier"/> with WPF adapters.</summary>
    public static MvvmExpressOptions UseDialogs(this MvvmExpressOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        return options.AddRegistration(static services =>
        {
            services.RemoveAll<IDialogs>();
            services.RemoveAll<INotifier>();
            services.AddSingleton<IDialogs, WpfDialogs>();
            services.AddSingleton<INotifier, WpfNotifier>();
        });
    }
}
