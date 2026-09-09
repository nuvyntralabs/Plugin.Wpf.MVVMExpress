using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages;

public partial class LoginPage : Page
{
    public LoginPage() => InitializeComponent();

    private void OnSignIn(object sender, RoutedEventArgs e)
    {
        if (DataContext is global::WpfApp1.LoginViewModel viewModel)
        {
            viewModel.Password = PasswordBox.Password;
        }
    }
}
