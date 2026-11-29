using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace VellumUI.Controls
{
    public enum VellumStatusType
    {
        Online,
        Offline,
        Busy,
        Away,
        Warning,
        Custom
    }

    public class VellumStatusIndicator : Control
    {
        static VellumStatusIndicator()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VellumStatusIndicator), new FrameworkPropertyMetadata(typeof(VellumStatusIndicator)));
        }

        public static readonly DependencyProperty StatusProperty =
            DependencyProperty.Register(nameof(Status), typeof(VellumStatusType), typeof(VellumStatusIndicator), new PropertyMetadata(VellumStatusType.Online));

        public VellumStatusType Status
        {
            get => (VellumStatusType)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(nameof(Size), typeof(double), typeof(VellumStatusIndicator), new PropertyMetadata(8.0));

        public double Size
        {
            get => (double)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty IsPulsingProperty =
            DependencyProperty.Register(nameof(IsPulsing), typeof(bool), typeof(VellumStatusIndicator), new PropertyMetadata(false));

        public bool IsPulsing
        {
            get => (bool)GetValue(IsPulsingProperty);
            set => SetValue(IsPulsingProperty, value);
        }

        public static readonly DependencyProperty CustomBrushProperty =
            DependencyProperty.Register(nameof(CustomBrush), typeof(Brush), typeof(VellumStatusIndicator), new PropertyMetadata(null));

        public Brush? CustomBrush
        {
            get => (Brush?)GetValue(CustomBrushProperty);
            set => SetValue(CustomBrushProperty, value);
        }
    }
}
