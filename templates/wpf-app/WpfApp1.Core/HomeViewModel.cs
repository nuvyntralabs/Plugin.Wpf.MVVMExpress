using Plugin.Wpf.MVVMExpress.Collections;
using Plugin.Wpf.MVVMExpress.ComponentModel;
using Plugin.Wpf.MVVMExpress.Dialogs;
using Plugin.Wpf.MVVMExpress.Input;
using Plugin.Wpf.MVVMExpress.Navigation;
using Plugin.Wpf.MVVMExpress.Pagination;

namespace WpfApp1;

public sealed class HomeViewModel : PageViewModel
{
    private int _count;

    public HomeViewModel(INavigator navigator, IDialogs dialogs, INotifier notifier, IItemStore store)
        : base(navigator, dialogs)
    {
        ArgumentNullException.ThrowIfNull(store);
        IncrementCommand = new AsyncModelCommand(IncrementAsync);
        OpenDetailsCommand = new AsyncModelCommand(ct =>
            Navigator!.NavigateToAsync<DetailsViewModel, DetailsArgs>(new DetailsArgs("Latte"), ct));
        OpenEditCommand = new AsyncModelCommand(ct => Navigator!.NavigateToAsync<EditViewModel>(ct));
        ToastCommand = new AsyncModelCommand(ct => notifier.ToastAsync("Saved", cancellationToken: ct));
        Items = new SnapshotCollection<string>(store.ListAsync);
        RefreshCommand = new AsyncModelCommand(ct => Items.LoadAsync(false, ct));
    }

    public int Count
    {
        get => _count;
        private set => SetProperty(ref _count, value);
    }

    public SnapshotCollection<string> Items { get; }

    public ObservableRangeCollection<string> Catalog => Items.Items;

    public AsyncModelCommand IncrementCommand { get; }

    public AsyncModelCommand OpenDetailsCommand { get; }

    public AsyncModelCommand OpenEditCommand { get; }

    public AsyncModelCommand ToastCommand { get; }

    public AsyncModelCommand RefreshCommand { get; }

    public override Task InitializeAsync(CancellationToken cancellationToken = default)
        => Items.LoadAsync(false, cancellationToken);

    private async Task IncrementAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(40, cancellationToken).ConfigureAwait(true);
        Count++;
    }
}
