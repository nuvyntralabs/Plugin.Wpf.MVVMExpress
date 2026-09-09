using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;

namespace NuvyntraLabs.WpfMVVMExpress.VisualStudio;

[PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
[InstalledProductRegistration("WPF MVVMExpress", "Create WPF MVVMExpress apps and pages from Plugin.Wpf.MVVMExpress.Templates.", "0.1.2-preview")]
[ProvideMenuResource("Menus.ctmenu", 1)]
[ProvideAutoLoad(UIContextGuids80.NoSolution, PackageAutoLoadFlags.BackgroundLoad)]
[ProvideAutoLoad(UIContextGuids80.SolutionExists, PackageAutoLoadFlags.BackgroundLoad)]
[Guid(WpfMvvmExpressPackage.PackageGuidString)]
public sealed class WpfMvvmExpressPackage : AsyncPackage
{
    public const string PackageGuidString = "a3c7e12f-8b4d-4e91-9c2a-6f0d8e1b7a44";

    protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
    {
        await JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
        await Commands.InitializeAsync(this).ConfigureAwait(true);
        try
        {
            await DotnetTemplates.EnsureInstalledAsync(cancellationToken).ConfigureAwait(true);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            ActivityLog.LogWarning("WPF MVVMExpress", ex.Message);
        }
    }
}
