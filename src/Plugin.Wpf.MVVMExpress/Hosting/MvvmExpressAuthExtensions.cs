using Plugin.Wpf.MVVMExpress.ComponentModel;

namespace Plugin.Wpf.MVVMExpress.Hosting;

/// <summary>Host option to install <c>GuardedNavigator</c> without reconstructing it in app code.</summary>
public static class MvvmExpressAuthExtensions
{
    /// <summary>
    /// Wraps the registered <see cref="Plugin.Wpf.MVVMExpress.Navigation.INavigator"/> with <c>GuardedNavigator</c>.
    /// Call after <c>UseFrameNavigation</c>. Do not wrap or <c>RemoveAll</c> the navigator yourself.
    /// </summary>
    /// <typeparam name="TChallenge">Login ViewModel opened when a <c>[RequiresAuth]</c> route is blocked.</typeparam>
    /// <param name="options">Host options.</param>
    public static MvvmExpressOptions UseAuth<TChallenge>(this MvvmExpressOptions options)
        where TChallenge : class, IViewModel
    {
        ArgumentNullException.ThrowIfNull(options);
        options.AuthChallengeViewModel = typeof(TChallenge);
        return options;
    }
}
