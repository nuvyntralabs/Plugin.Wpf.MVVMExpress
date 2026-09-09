using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Plugin.Wpf.MVVMExpress.Auth;
using Plugin.Wpf.MVVMExpress.Dialogs;
using Plugin.Wpf.MVVMExpress.Hosting;
using Plugin.Wpf.MVVMExpress.Navigation;
using Plugin.Wpf.MVVMExpress.Playground.Pages;
using Plugin.Wpf.MVVMExpress.Playground.Services;
using Plugin.Wpf.MVVMExpress.Playground.ViewModels;

namespace Plugin.Wpf.MVVMExpress.Playground;

public partial class App : Application
{
    private IHost? _host;

    private async void OnStartup(object sender, StartupEventArgs e)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Services.AddSingleton<IAuthState, DemoAuthState>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<DetailsViewModel>();
        builder.Services.AddTransient<EditViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<DetailsPage>();
        builder.Services.AddTransient<EditPage>();
        builder.Services.AddSingleton<MainWindow>();
        builder.Services.AddTransient<SecondaryWindow>();
        builder.Services.UseWpfMvvmExpress(o => o
            .UseFrameNavigation((nav, _) => nav
                .Map<LoginViewModel, LoginPage>("login")
                .Map<HomeViewModel, HomePage>("home")
                .Map<DetailsViewModel, DetailsPage>("details")
                .Map<EditViewModel, EditPage>("edit"))
            .UseDialogs()
            .UseAuth<LoginViewModel>());

        _host = builder.Build();
        await _host.StartAsync().ConfigureAwait(true);

        var window = _host.Services.GetRequiredService<MainWindow>();
        window.Show();

        var navigator = _host.Services.GetRequiredService<INavigator>();
        await navigator.ResetAsync<LoginViewModel>().ConfigureAwait(true);
    }

    private async void OnExit(object sender, ExitEventArgs e)
    {
        if (_host is null)
        {
            return;
        }

        await _host.StopAsync().ConfigureAwait(true);
        _host.Dispose();
    }
}
