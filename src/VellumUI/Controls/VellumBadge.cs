using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace VellumUI.Controls
{
    public enum VellumBadgeVariant
    {
        Primary,
        Secondary,
        Success,
        Warning,
        Danger,
        Info,
        Muted,
        Outline
    }

    public class VellumBadge : ContentControl
    {
        static VellumBadge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VellumBadge), new FrameworkPropertyMetadata(typeof(VellumBadge)));
        }

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(nameof(Variant), typeof(VellumBadgeVariant), typeof(VellumBadge), new PropertyMetadata(VellumBadgeVariant.Primary));

        public VellumBadgeVariant Variant
        {
            get => (VellumBadgeVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(VellumBadge),
                new FrameworkPropertyMetadata(new CornerRadius(2), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }
    }
}
