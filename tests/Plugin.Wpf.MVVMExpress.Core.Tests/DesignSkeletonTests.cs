namespace Plugin.Wpf.MVVMExpress.Core.Tests;

public sealed class DesignSkeletonTests
{
    [Fact]
    public void Core_ExposesProductIdentity()
    {
        Assert.Equal("MVVMExpress", AssemblyMarker.Product);
        Assert.Equal("Plugin.Wpf.MVVMExpress", AssemblyMarker.PackagePrefix);
    }
}
