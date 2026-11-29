using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace VellumUI.Controls
{
    public enum VellumCalloutSeverity
    {
        Info,
        Success,
        Warning,
        Error
    }

    public class VellumCallout : ContentControl
    {
        static VellumCallout()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VellumCallout), new FrameworkPropertyMetadata(typeof(VellumCallout)));
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(VellumCallout), new PropertyMetadata(string.Empty));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty SeverityProperty =
            DependencyProperty.Register(nameof(Severity), typeof(VellumCalloutSeverity), typeof(VellumCallout), new PropertyMetadata(VellumCalloutSeverity.Info));

        public VellumCalloutSeverity Severity
        {
            get => (VellumCalloutSeverity)GetValue(SeverityProperty);
            set => SetValue(SeverityProperty, value);
        }

        public static readonly DependencyProperty IsDismissibleProperty =
            DependencyProperty.Register(nameof(IsDismissible), typeof(bool), typeof(VellumCallout), new PropertyMetadata(false));

        public bool IsDismissible
        {
            get => (bool)GetValue(IsDismissibleProperty);
            set => SetValue(IsDismissibleProperty, value);
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(VellumCallout), new PropertyMetadata(null));

        public Geometry Icon
        {
            get => (Geometry)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(VellumCallout),
                new FrameworkPropertyMetadata(new CornerRadius(2), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty DismissCommandProperty =
            DependencyProperty.Register(nameof(DismissCommand), typeof(ICommand), typeof(VellumCallout), new PropertyMetadata(null));

        public ICommand DismissCommand
        {
            get => (ICommand)GetValue(DismissCommandProperty);
            set => SetValue(DismissCommandProperty, value);
        }

        public static readonly DependencyProperty ActionButtonContentProperty =
            DependencyProperty.Register(nameof(ActionButtonContent), typeof(object), typeof(VellumCallout), new PropertyMetadata(null));

        public object ActionButtonContent
        {
            get => GetValue(ActionButtonContentProperty);
            set => SetValue(ActionButtonContentProperty, value);
        }

        public static readonly DependencyProperty ActionCommandProperty =
            DependencyProperty.Register(nameof(ActionCommand), typeof(ICommand), typeof(VellumCallout), new PropertyMetadata(null));

        public ICommand ActionCommand
        {
            get => (ICommand)GetValue(ActionCommandProperty);
            set => SetValue(ActionCommandProperty, value);
        }

        public static readonly RoutedEvent DismissedEvent =
            EventManager.RegisterRoutedEvent(nameof(Dismissed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(VellumCallout));

        public event RoutedEventHandler Dismissed
        {
            add => AddHandler(DismissedEvent, value);
            remove => RemoveHandler(DismissedEvent, value);
        }

        public void Dismiss()
        {
            Visibility = Visibility.Collapsed;

            if (DismissCommand?.CanExecute(this) == true)
            {
                DismissCommand.Execute(this);
            }

            RaiseEvent(new RoutedEventArgs(DismissedEvent, this));
        }
    }
}
