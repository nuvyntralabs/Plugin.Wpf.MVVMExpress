using Plugin.Wpf.MVVMExpress.Auth;
using Plugin.Wpf.MVVMExpress.ComponentModel;
using Plugin.Wpf.MVVMExpress.Dialogs;
using Plugin.Wpf.MVVMExpress.Input;
using Plugin.Wpf.MVVMExpress.Navigation;

namespace WpfApp1;

public sealed class LoginViewModel : PageViewModel
{
    private readonly IAuthState _auth;
    private string _email = DemoAuthState.DemoEmail;
    private string _password = DemoAuthState.DemoPassword;

    public LoginViewModel(INavigator navigator, IDialogs dialogs, IAuthState auth)
        : base(navigator, dialogs)
    {
        ArgumentNullException.ThrowIfNull(auth);
        _auth = auth;
        SignInCommand = new AsyncModelCommand(SignInAsync, () => !string.IsNullOrWhiteSpace(Email));
    }

    public string Email
    {
        get => _email;
        set
        {
            if (SetProperty(ref _email, value))
            {
                SignInCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public AsyncModelCommand SignInCommand { get; }

    private async Task SignInAsync(CancellationToken cancellationToken)
    {
        var result = await _auth.SignInAsync(Email, Password, cancellationToken).ConfigureAwait(true);
        if (!result.IsSuccess)
        {
            await Dialogs!.ErrorAsync(result.Error!, cancellationToken).ConfigureAwait(true);
            return;
        }

        await Navigator!.ResetAsync<HomeViewModel>(cancellationToken).ConfigureAwait(true);
    }
}
