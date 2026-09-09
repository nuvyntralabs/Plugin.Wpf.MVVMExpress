using System.Windows;
using System.Windows.Controls;
using Plugin.Wpf.MVVMExpress.Navigation;

namespace Plugin.Wpf.MVVMExpress.Hosting;

/// <summary>Resolves the current <see cref="Frame"/> and content for a window.</summary>
public static class WpfVisualTree
{
    /// <summary>Finds a <see cref="Frame"/> named <c>NavigationHost</c>, or the first <see cref="Frame"/> in <paramref name="window"/>.</summary>
    public static Frame? CurrentFrame(IWindowContext? window = null)
    {
        var wpf = WpfWindowContext.TryGetWindow(window);
        if (wpf is null)
        {
            return null;
        }

        if (wpf.FindName("NavigationHost") is Frame named)
        {
            return named;
        }

        return FindFrame(wpf);
    }

    /// <summary>Current <see cref="FrameworkElement"/> shown in the navigation frame, or the window content.</summary>
    public static FrameworkElement? CurrentView(IWindowContext? window = null)
    {
        var frame = CurrentFrame(window);
        if (frame?.Content is FrameworkElement fromFrame)
        {
            return fromFrame;
        }

        return WpfWindowContext.TryGetWindow(window)?.Content as FrameworkElement;
    }

    private static Frame? FindFrame(DependencyObject root)
    {
        if (root is Frame frame)
        {
            return frame;
        }

        var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
            var found = FindFrame(child);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }
}
