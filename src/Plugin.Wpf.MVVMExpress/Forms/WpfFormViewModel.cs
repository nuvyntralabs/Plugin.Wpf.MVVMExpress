using System.Collections;
using System.ComponentModel;
using Plugin.Wpf.MVVMExpress.Busy;
using Plugin.Wpf.MVVMExpress.Dialogs;
using Plugin.Wpf.MVVMExpress.Errors;
using Plugin.Wpf.MVVMExpress.Navigation;
using Plugin.Wpf.MVVMExpress.Outcome;
using Plugin.Wpf.MVVMExpress.Threading;

namespace Plugin.Wpf.MVVMExpress.Forms;

/// <summary>
/// <see cref="FormViewModel"/> that implements <see cref="INotifyDataErrorInfo"/> for
/// <c>ValidatesOnNotifyDataErrors=True</c> WPF bindings. Override <see cref="CollectErrorsAsync"/>
/// (typically by calling <c>IValidator</c> from the Validation package).
/// </summary>
public abstract class WpfFormViewModel : FormViewModel, INotifyDataErrorInfo
{
    private IReadOnlyList<ValidationMessage> _errors = [];

    /// <summary>Creates a validating form ViewModel.</summary>
    protected WpfFormViewModel(
        INavigator? navigator = null,
        IDialogs? dialogs = null,
        IErrorSink? errors = null,
        IBusyGate? busy = null,
        IMainThread? mainThread = null)
        : base(navigator, dialogs, errors, busy, mainThread)
    {
    }

    /// <inheritdoc />
    public bool HasErrors => _errors.Count > 0;

    /// <inheritdoc />
    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    /// <inheritdoc />
    public IEnumerable GetErrors(string? propertyName)
    {
        if (string.IsNullOrEmpty(propertyName))
        {
            return _errors.Select(static m => m.Message);
        }

        return _errors
            .Where(m => string.Equals(m.PropertyName, propertyName, StringComparison.Ordinal))
            .Select(static m => m.Message);
    }

    /// <summary>Re-runs <see cref="CollectErrorsAsync"/> and raises <see cref="ErrorsChanged"/>.</summary>
    protected async Task ValidateFormAsync(CancellationToken cancellationToken = default)
    {
        _errors = await CollectErrorsAsync(cancellationToken).ConfigureAwait(true);
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(null));
    }

    /// <summary>Returns field errors. Default is empty. Apps typically call <c>IValidator.ValidateAsync</c>.</summary>
    protected virtual Task<IReadOnlyList<ValidationMessage>> CollectErrorsAsync(CancellationToken cancellationToken)
        => Task.FromResult<IReadOnlyList<ValidationMessage>>([]);
}
