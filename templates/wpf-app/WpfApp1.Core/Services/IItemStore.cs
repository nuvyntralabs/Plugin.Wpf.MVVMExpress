namespace WpfApp1;

public interface IItemStore
{
    Task<IReadOnlyList<string>> ListAsync(CancellationToken cancellationToken = default);
}
