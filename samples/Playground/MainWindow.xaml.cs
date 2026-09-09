using System.Windows;
using Plugin.Wpf.MVVMExpress.Hosting;
using Plugin.Wpf.MVVMExpress.Navigation;

namespace Plugin.Wpf.MVVMExpress.Playground;

public partial class MainWindow : Window
{
    public MainWindow(INavigator navigator, IWindowNavigatorRegistry registry)
    {
        InitializeComponent();
        registry.Register(WpfWindowContext.For(this), navigator);
    }
}
