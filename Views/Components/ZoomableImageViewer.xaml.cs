using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MyNewApp.Views.Components
{
    public partial class ZoomableImageViewer : UserControl
    {      
        public ZoomableImageViewer()
        {
            InitializeComponent();
                       
        }

        public static readonly DependencyProperty StretchProperty =
            DependencyProperty.Register(
                nameof(Stretch),
                typeof(Stretch),
                typeof(ZoomableImageViewer),
                new PropertyMetadata(Stretch.UniformToFill));

        public Stretch Stretch
        {
            get => (Stretch)GetValue(StretchProperty);
            set => SetValue(StretchProperty, value);
        }

        public static readonly DependencyProperty SourceProperty =
            DependencyProperty.Register(
                nameof(Source),
                typeof(ImageSource),
                typeof(ZoomableImageViewer),
                new PropertyMetadata(null));

        public ImageSource Source
        {
            get => (ImageSource)GetValue(SourceProperty);
            set => SetValue(SourceProperty, value);
        }

        private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (ZoomableImageViewer)d;
            control.ThumbnailImage.Source = (ImageSource)e.NewValue;
        }

        private void ThumbnailImage_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (ThumbnailImage.Source == null) return;

            var zoomWindow = new Window
            {
                Title = "Image Zoom",
                Width = 900,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Window.GetWindow(this),
                Background = Brushes.Black
            };

            var scaleTransform = new ScaleTransform(1.0, 1.0);
            var translateTransform = new TranslateTransform(0, 0);

            var transformGroup = new TransformGroup();
            transformGroup.Children.Add(scaleTransform);
            transformGroup.Children.Add(translateTransform);

            var bigImage = new Image
            {
                Source = ThumbnailImage.Source,
                Stretch = Stretch.Uniform,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = transformGroup,
                Cursor = Cursors.Hand
            };

            var border = new Border
            {
                Background = Brushes.Black,
                Child = bigImage,
                ClipToBounds = true
            };

            Point? lastDragPoint = null;

            bigImage.MouseLeftButtonDown += (s, ev) =>
            {
                bigImage.CaptureMouse();
                lastDragPoint = ev.GetPosition(border);
                bigImage.Cursor = Cursors.SizeAll;
            };

            bigImage.MouseLeftButtonUp += (s, ev) =>
            {
                bigImage.ReleaseMouseCapture();
                lastDragPoint = null;
                bigImage.Cursor = Cursors.Hand;
            };

            bigImage.MouseMove += (s, ev) =>
            {
                if (lastDragPoint.HasValue)
                {
                    Point currentPoint = ev.GetPosition(border);
                    Vector delta = currentPoint - lastDragPoint.Value;
                    lastDragPoint = currentPoint;

                    translateTransform.X += delta.X;
                    translateTransform.Y += delta.Y;
                }
            };

            bigImage.MouseWheel += (s, ev) =>
            {
                double zoom = ev.Delta > 0 ? 1.2 : (1.0 / 1.2);
                Point mousePos = ev.GetPosition(bigImage);

                double currentScale = scaleTransform.ScaleX;
                double newScale = currentScale * zoom;

                if (newScale < 0.1 || newScale > 10) return;

                scaleTransform.ScaleX = newScale;
                scaleTransform.ScaleY = newScale;

                translateTransform.X -= (mousePos.X) * (newScale - currentScale);
                translateTransform.Y -= (mousePos.Y) * (newScale - currentScale);

                ev.Handled = true;
            };

            var zoomInButton = new Button { Content = "Zoom In", Margin = new Thickness(5) };
            var zoomOutButton = new Button { Content = "Zoom Out", Margin = new Thickness(5) };
            var resetButton = new Button { Content = "Reset", Margin = new Thickness(5) };

            zoomInButton.Click += (s, ev) =>
            {
                scaleTransform.ScaleX *= 1.2;
                scaleTransform.ScaleY *= 1.2;
            };

            zoomOutButton.Click += (s, ev) =>
            {
                scaleTransform.ScaleX /= 1.2;
                scaleTransform.ScaleY /= 1.2;
            };

            resetButton.Click += (s, ev) =>
            {
                scaleTransform.ScaleX = 1.0;
                scaleTransform.ScaleY = 1.0;
                translateTransform.X = 0;
                translateTransform.Y = 0;
            };

            var controlsPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Children = { zoomInButton, zoomOutButton, resetButton }
            };

            var layout = new DockPanel();
            DockPanel.SetDock(controlsPanel, Dock.Top);
            layout.Children.Add(controlsPanel);
            layout.Children.Add(border);

            zoomWindow.Content = layout;
            zoomWindow.ShowDialog();
        }
    }
}
