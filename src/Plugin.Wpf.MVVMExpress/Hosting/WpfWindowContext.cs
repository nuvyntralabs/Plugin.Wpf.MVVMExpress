using System.Runtime.CompilerServices;
using System.Windows;
using Plugin.Wpf.MVVMExpress.Navigation;

namespace Plugin.Wpf.MVVMExpress.Hosting;

/// <summary>Maps a WPF <see cref="Window"/> to an <see cref="IWindowContext"/>.</summary>
public static class WpfWindowContext
{
    private static readonly ConditionalWeakTable<Window, WindowContext> Map = [];
    private static int _next;

    /// <summary>Returns a stable context for <paramref name="window"/>.</summary>
    public static IWindowContext For(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);
        return Map.GetValue(window, static _ => new WindowContext($"window-{Interlocked.Increment(ref _next)}"));
    }

    /// <summary>Context for <see cref="Application.Current"/>.<see cref="Application.MainWindow"/>, or <see cref="WindowContext.Default"/>.</summary>
    public static IWindowContext Current
    {
        get
        {
            var window = Application.Current?.MainWindow;
            return window is null ? WindowContext.Default : For(window);
        }
    }

    /// <summary>Resolves the WPF window for <paramref name="context"/> when it was created by <see cref="For"/>.</summary>
    public static Window? TryGetWindow(IWindowContext? context)
    {
        if (context is null)
        {
            return Application.Current?.MainWindow;
        }

        if (Application.Current is { } app)
        {
            foreach (Window window in app.Windows)
            {
                if (Map.TryGetValue(window, out var mapped) &&
                    string.Equals(mapped.WindowId, context.WindowId, StringComparison.Ordinal))
                {
                    return window;
                }
            }
        }

        return Application.Current?.MainWindow;
    }
}
