using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Plugin.Wpf.MVVMExpress.Hosting;
using Plugin.Wpf.MVVMExpress.Navigation;
using Plugin.Wpf.MVVMExpress.Threading;

namespace Plugin.Wpf.MVVMExpress.Dialogs;

/// <summary>Draws a toast on the window <see cref="AdornerLayer"/>. Never wraps or replaces <c>Window.Content</c>.</summary>
public sealed class WpfToastPresenter : IToastPresenter
{
    private readonly IWindowContext _window;
    private readonly IMainThread _main;

    /// <summary>Creates a presenter for <paramref name="window"/>.</summary>
    public WpfToastPresenter(IWindowContext? window = null, IMainThread? mainThread = null)
    {
        _window = window ?? WindowContext.Default;
        _main = mainThread ?? NotificationMarshaller.Current ?? ImmediateMainThread.Instance;
    }

    /// <inheritdoc />
    public Task ShowAsync(string message, TimeSpan duration, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        cancellationToken.ThrowIfCancellationRequested();
        return _main.InvokeAsync(() => ShowOnUi(message, duration, cancellationToken), cancellationToken);
    }

    private async Task ShowOnUi(string message, TimeSpan duration, CancellationToken cancellationToken)
    {
        var window = WpfWindowContext.TryGetWindow(_window);
        if (window?.Content is not FrameworkElement root)
        {
            return;
        }

        var layer = AdornerLayer.GetAdornerLayer(root);
        if (layer is null)
        {
            if (window.Content is not AdornerDecorator)
            {
                return;
            }

            layer = AdornerLayer.GetAdornerLayer((FrameworkElement)((AdornerDecorator)window.Content).Child);
            if (layer is null)
            {
                return;
            }
        }

        var adorner = new ToastAdorner(root, message);
        layer.Add(adorner);
        try
        {
            await Task.Delay(duration, cancellationToken).ConfigureAwait(true);
        }
        finally
        {
            layer.Remove(adorner);
        }
    }

    private sealed class ToastAdorner : Adorner
    {
        private readonly VisualCollection _children;
        private readonly Border _border;

        public ToastAdorner(UIElement adorned, string message)
            : base(adorned)
        {
            IsHitTestVisible = false;
            _border = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(220, 32, 32, 32)),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(16, 10, 16, 10),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 0, 24),
                Child = new TextBlock
                {
                    Text = message,
                    Foreground = Brushes.White,
                    FontSize = 14
                }
            };
            _children = new VisualCollection(this) { _border };
        }

        protected override int VisualChildrenCount => _children.Count;

        protected override Visual GetVisualChild(int index) => _children[index];

        protected override Size ArrangeOverride(Size finalSize)
        {
            _border.Measure(finalSize);
            var desired = _border.DesiredSize;
            var x = Math.Max(0, (finalSize.Width - desired.Width) / 2);
            var y = Math.Max(0, finalSize.Height - desired.Height - 24);
            _border.Arrange(new Rect(new Point(x, y), desired));
            return finalSize;
        }
    }
}
