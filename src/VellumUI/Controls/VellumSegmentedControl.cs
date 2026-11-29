using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace VellumUI.Controls
{
    public class VellumSegmentedItem : RadioButton
    {
        static VellumSegmentedItem()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VellumSegmentedItem), new FrameworkPropertyMetadata(typeof(VellumSegmentedItem)));
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(VellumSegmentedItem), new PropertyMetadata(null));

        public Geometry Icon
        {
            get => (Geometry)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(VellumSegmentedItem),
                new FrameworkPropertyMetadata(new CornerRadius(2), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty BadgeTextProperty =
            DependencyProperty.Register(nameof(BadgeText), typeof(string), typeof(VellumSegmentedItem), new PropertyMetadata(null));

        public string BadgeText
        {
            get => (string)GetValue(BadgeTextProperty);
            set => SetValue(BadgeTextProperty, value);
        }
    }

    public class VellumSegmentedControl : ListBox
    {
        static VellumSegmentedControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VellumSegmentedControl), new FrameworkPropertyMetadata(typeof(VellumSegmentedControl)));
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(VellumSegmentedControl),
                new FrameworkPropertyMetadata(new CornerRadius(2), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        protected override bool IsItemItsOwnContainerOverride(object item)
        {
            return item is VellumSegmentedItem;
        }

        protected override DependencyObject GetContainerForItemOverride()
        {
            return new VellumSegmentedItem();
        }
    }
}
