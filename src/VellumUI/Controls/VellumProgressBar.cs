using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace VellumUI.Controls
{
    public enum VellumProgressStyle
    {
        Slim,
        BarGraph
    }

    public class VellumProgressBar : ProgressBar
    {
        static VellumProgressBar()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VellumProgressBar), new FrameworkPropertyMetadata(typeof(VellumProgressBar)));
        }

        public static readonly DependencyProperty ProgressStyleProperty =
            DependencyProperty.Register(nameof(ProgressStyle), typeof(VellumProgressStyle), typeof(VellumProgressBar),
                new PropertyMetadata(VellumProgressStyle.Slim));

        public VellumProgressStyle ProgressStyle
        {
            get => (VellumProgressStyle)GetValue(ProgressStyleProperty);
            set => SetValue(ProgressStyleProperty, value);
        }

        public static readonly DependencyProperty SegmentCountProperty =
            DependencyProperty.Register(nameof(SegmentCount), typeof(int), typeof(VellumProgressBar),
                new PropertyMetadata(10));

        public int SegmentCount
        {
            get => (int)GetValue(SegmentCountProperty);
            set => SetValue(SegmentCountProperty, value);
        }

        public static readonly DependencyProperty SegmentSpacingProperty =
            DependencyProperty.Register(nameof(SegmentSpacing), typeof(double), typeof(VellumProgressBar),
                new PropertyMetadata(2.0));

        public double SegmentSpacing
        {
            get => (double)GetValue(SegmentSpacingProperty);
            set => SetValue(SegmentSpacingProperty, value);
        }
    }
}
