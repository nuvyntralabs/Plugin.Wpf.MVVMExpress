using System.Windows;
using System.Windows.Controls;
using Plugin.Wpf.MVVMExpress.Playground.ViewModels;

namespace Plugin.Wpf.MVVMExpress.Playground.Pages;

public partial class LoginPage : Page
{
    public LoginPage() => InitializeComponent();

    private void OnSignIn(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
        {
            vm.Password = PasswordBox.Password;
        }
    }
}
