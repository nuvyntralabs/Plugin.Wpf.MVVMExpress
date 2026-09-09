using Plugin.Wpf.MVVMExpress.Connectivity;

namespace Plugin.Wpf.MVVMExpress.Testing;

/// <summary>Mutable <see cref="IConnectivityProbe"/> for ViewModel tests.</summary>
public sealed class FakeConnectivity : IConnectivityProbe
{
    /// <inheritdoc />
    public bool IsOnline { get; set; } = true;
}
