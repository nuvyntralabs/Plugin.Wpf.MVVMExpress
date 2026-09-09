using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using Plugin.Wpf.MVVMExpress.ComponentModel;

namespace Plugin.Wpf.MVVMExpress.Lifecycle;

/// <summary>Draws a busy adorner over a <see cref="FrameworkElement"/> when the ViewModel is busy. Never replaces <c>Content</c>.</summary>
public static class BusyOverlay
{
    /// <summary>When <see langword="true"/>, show a dim overlay while <see cref="IViewModel.IsBusy"/> is true.</summary>
    public static readonly DependencyProperty EnableProperty = DependencyProperty.RegisterAttached(
        "Enable",
        typeof(bool),
        typeof(BusyOverlay),
        new PropertyMetadata(false, OnEnableChanged));

    /// <summary>Gets the overlay flag.</summary>
    public static bool GetEnable(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (bool)element.GetValue(EnableProperty);
    }

    /// <summary>Sets the overlay flag.</summary>
    public static void SetEnable(DependencyObject element, bool value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(EnableProperty, value);
    }

    private static void OnEnableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not FrameworkElement element)
        {
            return;
        }

        element.DataContextChanged -= OnDataContextChanged;
        element.Loaded -= OnLoaded;
        if (e.NewValue is true)
        {
            element.DataContextChanged += OnDataContextChanged;
            element.Loaded += OnLoaded;
            Sync(element);
        }
        else
        {
            BusyAdorner.Remove(element);
        }
    }

    private static void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element)
        {
            Sync(element);
        }
    }

    private static void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is FrameworkElement element)
        {
            Sync(element);
        }
    }

    private static void Sync(FrameworkElement element)
    {
        if (element.DataContext is IViewModel { IsBusy: true })
        {
            BusyAdorner.Show(element);
        }
        else
        {
            BusyAdorner.Remove(element);
        }
    }

    private sealed class BusyAdorner : Adorner
    {
        private static readonly DependencyProperty CurrentProperty = DependencyProperty.RegisterAttached(
            "Current",
            typeof(BusyAdorner),
            typeof(BusyAdorner));

        private BusyAdorner(UIElement adorned)
            : base(adorned)
        {
            IsHitTestVisible = true;
        }

        public static void Show(FrameworkElement element)
        {
            var layer = AdornerLayer.GetAdornerLayer(element);
            if (layer is null)
            {
                return;
            }

            if (element.GetValue(CurrentProperty) is BusyAdorner)
            {
                return;
            }

            var adorner = new BusyAdorner(element);
            element.SetValue(CurrentProperty, adorner);
            layer.Add(adorner);
        }

        public static void Remove(FrameworkElement element)
        {
            if (element.GetValue(CurrentProperty) is not BusyAdorner adorner)
            {
                return;
            }

            AdornerLayer.GetAdornerLayer(element)?.Remove(adorner);
            element.ClearValue(CurrentProperty);
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            var rect = new Rect(new Point(0, 0), AdornedElement.RenderSize);
            drawingContext.DrawRectangle(new SolidColorBrush(Color.FromArgb(80, 0, 0, 0)), null, rect);
        }
    }
}
