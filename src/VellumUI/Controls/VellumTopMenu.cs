using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace VellumUI.Controls
{
    public class VellumTopMenuItem : MenuItem
    {
        static VellumTopMenuItem()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VellumTopMenuItem), new FrameworkPropertyMetadata(typeof(VellumTopMenuItem)));
        }

        public static readonly DependencyProperty IconGeometryProperty =
            DependencyProperty.Register(nameof(IconGeometry), typeof(Geometry), typeof(VellumTopMenuItem), new PropertyMetadata(null));

        public Geometry? IconGeometry
        {
            get => (Geometry?)GetValue(IconGeometryProperty);
            set => SetValue(IconGeometryProperty, value);
        }

        public static readonly DependencyProperty BadgeProperty =
            DependencyProperty.Register(nameof(Badge), typeof(object), typeof(VellumTopMenuItem), new PropertyMetadata(null));

        public object? Badge
        {
            get => GetValue(BadgeProperty);
            set => SetValue(BadgeProperty, value);
        }

        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(VellumTopMenuItem), new PropertyMetadata(false));

        public bool IsActive
        {
            get => (bool)GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value);
        }
    }

    public class VellumTopMenu : Menu
    {
        static VellumTopMenu()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VellumTopMenu), new FrameworkPropertyMetadata(typeof(VellumTopMenu)));
        }

        public static readonly DependencyProperty BrandContentProperty =
            DependencyProperty.Register(nameof(BrandContent), typeof(object), typeof(VellumTopMenu), new PropertyMetadata(null));

        public object? BrandContent
        {
            get => GetValue(BrandContentProperty);
            set => SetValue(BrandContentProperty, value);
        }

        public static readonly DependencyProperty ActionsContentProperty =
            DependencyProperty.Register(nameof(ActionsContent), typeof(object), typeof(VellumTopMenu), new PropertyMetadata(null));

        public object? ActionsContent
        {
            get => GetValue(ActionsContentProperty);
            set => SetValue(ActionsContentProperty, value);
        }

        public static readonly DependencyProperty RightContentProperty =
            DependencyProperty.Register(nameof(RightContent), typeof(object), typeof(VellumTopMenu), new PropertyMetadata(null));

        public object? RightContent
        {
            get => GetValue(RightContentProperty);
            set => SetValue(RightContentProperty, value);
        }
    }
}
