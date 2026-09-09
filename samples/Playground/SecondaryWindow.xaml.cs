using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Plugin.Wpf.MVVMExpress.Hosting;
using Plugin.Wpf.MVVMExpress.Navigation;
using Plugin.Wpf.MVVMExpress.Playground.Pages;
using Plugin.Wpf.MVVMExpress.Playground.ViewModels;
using Plugin.Wpf.MVVMExpress.Threading;

namespace Plugin.Wpf.MVVMExpress.Playground;

public partial class SecondaryWindow : Window
{
    public SecondaryWindow(IServiceProvider services, IWindowNavigatorRegistry registry, IMainThread mainThread)
    {
        InitializeComponent();
        var context = WpfWindowContext.For(this);
        var navigator = new WpfFrameNavigator(context, services, () => NavigationHost, mainThread)
            .Map<HomeViewModel, HomePage>("home")
            .Map<DetailsViewModel, DetailsPage>("details")
            .Map<EditViewModel, EditPage>("edit");
        registry.Register(context, navigator);
        Loaded += async (_, _) => await navigator.ResetAsync<HomeViewModel>().ConfigureAwait(true);
    }
}
