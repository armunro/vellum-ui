using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Xunit;
using VellumUI.Controls;
using VellumUI.Demo.Views;

namespace VellumUi.Tests
{
    public class ThemeAndControlsTests
    {
        private static readonly System.Windows.Threading.Dispatcher s_staDispatcher;

        static ThemeAndControlsTests()
        {
            var tcs = new System.Threading.Tasks.TaskCompletionSource<System.Windows.Threading.Dispatcher>();
            var thread = new Thread(() =>
            {
                if (Application.Current == null)
                {
                    var app = new Application
                    {
                        ShutdownMode = ShutdownMode.OnExplicitShutdown
                    };
                }

                if (Application.Current != null && !Application.Current.Resources.MergedDictionaries.Any(d => d.Source?.OriginalString.Contains("VellumTheme.xaml") == true))
                {
                    Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
                    {
                        Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                    });
                }

                tcs.SetResult(System.Windows.Threading.Dispatcher.CurrentDispatcher);
                System.Windows.Threading.Dispatcher.Run();
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = true;
            thread.Start();

            s_staDispatcher = tcs.Task.GetAwaiter().GetResult();
        }

        private void RunInSta(Action action)
        {
            s_staDispatcher.Invoke(action);
        }

        [Fact]
        public void Test_VellumTheme_LoadsResourceDictionariesAndColors()
        {
            RunInSta(() =>
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/Colors.xaml", UriKind.Absolute)
                };

                Assert.NotNull(dict);
                Assert.True(dict.Contains("Vellum.Color.Background.Canvas"));
                Assert.True(dict.Contains("Vellum.Color.Background.App"));
                Assert.True(dict.Contains("Vellum.Color.Background.Surface"));
                Assert.True(dict.Contains("Vellum.Color.Primary"));
                Assert.True(dict.Contains("Vellum.Color.Secondary"));
                Assert.True(dict.Contains("Vellum.Color.Foreground.Primary"));
                Assert.True(dict.Contains("Vellum.Color.Foreground.VibrantCyan"));

                // Verify Dark Gray palette
                var appBg = (Color)dict["Vellum.Color.Background.App"];
                Assert.Equal(0x18, appBg.R);
                Assert.Equal(0x18, appBg.G);
                Assert.Equal(0x1B, appBg.B);

                // Verify Primary Cyan palette
                var primary = (Color)dict["Vellum.Color.Primary"];
                Assert.Equal(0x0E, primary.R);
                Assert.Equal(0xA5, primary.G);
                Assert.Equal(0xE9, primary.B);

                // Verify Secondary Violet palette
                var secondary = (Color)dict["Vellum.Color.Secondary"];
                Assert.Equal(0x8B, secondary.R);
                Assert.Equal(0x5C, secondary.G);
                Assert.Equal(0xF6, secondary.B);

                // Verify Shared Colors and Aliases
                Assert.True(dict.Contains("BackgroundColor"));
                Assert.True(dict.Contains("SurfaceColor"));
                Assert.True(dict.Contains("PrimaryColor"));
                Assert.True(dict.Contains("ForegroundColor"));
                Assert.True(dict.Contains("SecondaryForegroundColor"));
                Assert.True(dict.Contains("BorderColor"));

                Assert.True(dict.Contains("BackgroundBrush"));
                Assert.True(dict.Contains("SurfaceBrush"));
                Assert.True(dict.Contains("PrimaryBrush"));
                Assert.True(dict.Contains("ForegroundBrush"));
                Assert.True(dict.Contains("SecondaryForegroundBrush"));
                Assert.True(dict.Contains("BorderBrush"));

                Assert.True(dict.Contains("Vellum.Brush.Text.Primary"));
                Assert.True(dict.Contains("Vellum.Brush.Text.Secondary"));
                Assert.True(dict.Contains("Vellum.Brush.Text.Muted"));
                Assert.True(dict.Contains("Vellum.Brush.Background.Card"));
            });
        }

        [Fact]
        public void Test_VellumTheme_SupplementaryIcons_Present()
        {
            RunInSta(() =>
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/Icons.xaml", UriKind.Absolute)
                };

                Assert.NotNull(dict);
                Assert.True(dict.Contains("Vellum.Icon.Geometry.Camera"));
                Assert.True(dict.Contains("Vellum.Icon.Geometry.Save"));
                Assert.True(dict.Contains("Vellum.Icon.Geometry.RotateCcw"));

                var cameraGeom = dict["Vellum.Icon.Geometry.Camera"] as Geometry;
                var saveGeom = dict["Vellum.Icon.Geometry.Save"] as Geometry;
                var rotateGeom = dict["Vellum.Icon.Geometry.RotateCcw"] as Geometry;

                Assert.NotNull(cameraGeom);
                Assert.NotNull(saveGeom);
                Assert.NotNull(rotateGeom);
            });
        }

        [Fact]
        public void Test_VellumTheme_MinimalMarginsAndBorderRadiuses()
        {
            RunInSta(() =>
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/Dimensions.xaml", UriKind.Absolute)
                };

                Assert.NotNull(dict);
                Assert.True(dict.Contains("Vellum.CornerRadius.Default"));
                Assert.True(dict.Contains("Vellum.Padding.Button"));
                Assert.True(dict.Contains("Vellum.Padding.Default"));

                var cornerRadius = (CornerRadius)dict["Vellum.CornerRadius.Default"];
                Assert.True(cornerRadius.TopLeft <= 2.0, "Border radius should be minimal (<= 2px)");
                Assert.Equal(2.0, cornerRadius.TopLeft);

                var btnPadding = (Thickness)dict["Vellum.Padding.Button"];
                Assert.True(btnPadding.Top <= 4.0, "Button vertical padding should be minimal for density");
            });
        }

        [Fact]
        public void Test_VellumBadge_TemplateApplication()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var badgeStyle = themeDict[typeof(VellumBadge)] as Style;
                Assert.NotNull(badgeStyle);

                foreach (var variant in Enum.GetValues<VellumBadgeVariant>())
                {
                    var badge = new VellumBadge
                    {
                        Content = $"Badge {variant}",
                        Variant = variant,
                        Style = badgeStyle
                    };
                    badge.Resources.MergedDictionaries.Add(themeDict);
                    badge.ApplyTemplate();
                    badge.Measure(new Size(100, 100));
                    badge.Arrange(new Rect(0, 0, 100, 100));
                    badge.UpdateLayout();
                    Assert.True(badge.DesiredSize.Width > 0);
                }
            });
        }

        [Fact]
        public void Test_VellumCard_PropertiesAndDefaults()
        {
            RunInSta(() =>
            {
                var card = new VellumCard
                {
                    Header = "SYSTEM STATUS",
                    Subtitle = "Cluster Alpha",
                    ShowTopAccent = true
                };

                Assert.Equal("SYSTEM STATUS", card.Header);
                Assert.Equal("Cluster Alpha", card.Subtitle);
                Assert.True(card.ShowTopAccent);
                Assert.Equal(new CornerRadius(2), card.CornerRadius);
            });
        }

        [Fact]
        public void Test_VellumToggleSwitch_StateTransitions()
        {
            RunInSta(() =>
            {
                var toggle = new VellumToggleSwitch();
                Assert.False(toggle.IsChecked);
                Assert.Equal("ON", toggle.OnContent);
                Assert.Equal("OFF", toggle.OffContent);

                toggle.IsChecked = true;
                Assert.True(toggle.IsChecked);
            });
        }

        [Fact]
        public void Test_VellumSearchBox_ClearCommand()
        {
            RunInSta(() =>
            {
                var search = new VellumSearchBox
                {
                    Text = "Sample Search Query"
                };

                Assert.Equal("Sample Search Query", search.Text);
                Assert.NotNull(search.ClearCommand);
                Assert.True(search.ClearCommand.CanExecute(null));

                search.ClearCommand.Execute(null);
                Assert.Equal(string.Empty, search.Text);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };
                search.Resources.MergedDictionaries.Add(themeDict);
                search.Style = (Style)themeDict[typeof(VellumSearchBox)];
                search.ApplyTemplate();
                search.Measure(new Size(200, 32));
                search.Arrange(new Rect(0, 0, 200, 32));
                search.UpdateLayout();
                Assert.True(search.DesiredSize.Width > 0);
            });
        }

        [Fact]
        public void Test_VellumLeftNav_ItemSelection()
        {
            RunInSta(() =>
            {
                var nav = new VellumLeftNav();
                var item1 = new VellumNavItem { Header = "Dashboard" };
                var item2 = new VellumNavItem { Header = "Settings" };
                nav.Items.Add(item1);
                nav.Items.Add(item2);

                Assert.False(nav.IsCompact);
                Assert.Equal(48.0, nav.CompactWidth);
                Assert.Equal(220.0, nav.ExpandedWidth);

                item1.IsSelected = true;
                Assert.True(item1.IsSelected);
            });
        }

        [Fact]
        public void Test_VellumTopMenu_Properties()
        {
            RunInSta(() =>
            {
                var topMenu = new VellumTopMenu();
                var topItem = new VellumTopMenuItem { Header = "File", IsActive = true };
                topMenu.Items.Add(topItem);

                Assert.Single(topMenu.Items);
                Assert.True(topItem.IsActive);
            });
        }

        [Fact]
        public void Test_VellumStatusIndicator_Defaults()
        {
            RunInSta(() =>
            {
                var indicator = new VellumStatusIndicator();
                Assert.Equal(VellumStatusType.Online, indicator.Status);
                Assert.Equal(8.0, indicator.Size);
                Assert.False(indicator.IsPulsing);

                indicator.Status = VellumStatusType.Busy;
                indicator.IsPulsing = true;
                Assert.Equal(VellumStatusType.Busy, indicator.Status);
                Assert.True(indicator.IsPulsing);
            });
        }

        [Fact]
        public void Test_DataGrid_InitializationWithVellumTheme()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var grid = new DataGrid();
                grid.Resources.MergedDictionaries.Add(themeDict);
                grid.Style = (Style)themeDict[typeof(DataGrid)];
                grid.BeginInit();
                grid.EndInit();

                Assert.NotNull(grid.AlternatingRowBackground);
                Assert.NotNull(grid.RowHeaderStyle);
                Assert.NotNull(grid.ColumnHeaderStyle);
                Assert.Equal(20.0, grid.RowHeaderWidth);

                Assert.NotNull(themeDict[typeof(DataGridRowHeader)]);
                Assert.NotNull(themeDict["Vellum.Style.DataGridRowHeader"]);

                var rowHeader = new DataGridRowHeader();
                rowHeader.Resources.MergedDictionaries.Add(themeDict);
                rowHeader.Style = (Style)themeDict[typeof(DataGridRowHeader)];
                rowHeader.ApplyTemplate();
                Assert.NotNull(rowHeader.Style);
            });
        }

        [Fact]
        public void Test_ProgressBar_SlimAndBarGraphStyles()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                // Standard / Slim ProgressBar
                Assert.NotNull(themeDict[typeof(ProgressBar)]);
                Assert.NotNull(themeDict["Vellum.Style.ProgressBar"]);
                Assert.NotNull(themeDict["Vellum.Style.ProgressBar.Slim"]);

                var slimProgress = new ProgressBar
                {
                    Value = 45,
                    Maximum = 100
                };
                slimProgress.Resources.MergedDictionaries.Add(themeDict);
                slimProgress.Style = (Style)themeDict["Vellum.Style.ProgressBar.Slim"];
                slimProgress.ApplyTemplate();
                slimProgress.Measure(new Size(200, 10));
                slimProgress.Arrange(new Rect(0, 0, 200, 10));
                slimProgress.UpdateLayout();
                Assert.NotNull(slimProgress.Style);

                // BarGraph / Segmented ProgressBar Style
                Assert.NotNull(themeDict["Vellum.Style.ProgressBar.BarGraph"]);
                Assert.NotNull(themeDict["Vellum.Style.ProgressBar.Segmented"]);

                var barGraphProgress = new ProgressBar
                {
                    Value = 75,
                    Maximum = 100,
                    Style = (Style)themeDict["Vellum.Style.ProgressBar.BarGraph"]
                };
                barGraphProgress.Resources.MergedDictionaries.Add(themeDict);
                barGraphProgress.ApplyTemplate();
                barGraphProgress.Measure(new Size(200, 16));
                barGraphProgress.Arrange(new Rect(0, 0, 200, 16));
                barGraphProgress.UpdateLayout();
                Assert.NotNull(barGraphProgress.Style);

                // VellumProgressBar Control
                Assert.NotNull(themeDict[typeof(VellumProgressBar)]);
                Assert.NotNull(themeDict["Vellum.Style.VellumProgressBar"]);

                var vellumBar = new VellumProgressBar
                {
                    Value = 60,
                    Maximum = 100,
                    ProgressStyle = VellumProgressStyle.BarGraph
                };
                vellumBar.Resources.MergedDictionaries.Add(themeDict);
                vellumBar.Style = (Style)themeDict[typeof(VellumProgressBar)];
                vellumBar.ApplyTemplate();
                vellumBar.Measure(new Size(200, 16));
                vellumBar.Arrange(new Rect(0, 0, 200, 16));
                vellumBar.UpdateLayout();
                Assert.Equal(VellumProgressStyle.BarGraph, vellumBar.ProgressStyle);

                // Indeterminate ProgressBar Testing
                var indeterminateProgress = new ProgressBar
                {
                    IsIndeterminate = true,
                    Style = (Style)themeDict["Vellum.Style.ProgressBar"]
                };
                indeterminateProgress.Resources.MergedDictionaries.Add(themeDict);
                indeterminateProgress.ApplyTemplate();
                indeterminateProgress.Measure(new Size(200, 6));
                indeterminateProgress.Arrange(new Rect(0, 0, 200, 6));
                indeterminateProgress.UpdateLayout();
                Assert.True(indeterminateProgress.IsIndeterminate);

                var indeterminateBarGraph = new ProgressBar
                {
                    IsIndeterminate = true,
                    Style = (Style)themeDict["Vellum.Style.ProgressBar.BarGraph"]
                };
                indeterminateBarGraph.Resources.MergedDictionaries.Add(themeDict);
                indeterminateBarGraph.ApplyTemplate();
                indeterminateBarGraph.Measure(new Size(200, 14));
                indeterminateBarGraph.Arrange(new Rect(0, 0, 200, 14));
                indeterminateBarGraph.UpdateLayout();
                Assert.True(indeterminateBarGraph.IsIndeterminate);
            });
        }

        [Fact]
        public void Test_Slider_StyleAndCustomForegroundTrack()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                Assert.NotNull(themeDict[typeof(Slider)]);
                Assert.NotNull(themeDict["Vellum.Style.Slider"]);
                Assert.NotNull(themeDict["Vellum.Brush.Secondary"]);

                var violetBrush = (Brush)themeDict["Vellum.Brush.Secondary"];

                var slider = new Slider
                {
                    Value = 85,
                    Minimum = 0,
                    Maximum = 100,
                    Foreground = violetBrush
                };
                slider.Resources.MergedDictionaries.Add(themeDict);
                slider.Style = (Style)themeDict["Vellum.Style.Slider"];
                slider.ApplyTemplate();
                slider.Measure(new Size(200, 24));
                slider.Arrange(new Rect(0, 0, 200, 24));
                slider.UpdateLayout();

                Assert.Equal(violetBrush, slider.Foreground);
                Assert.True(slider.DesiredSize.Height > 0);
            });
        }

        [Fact]
        public void Test_Typography_TextBlockStyles()
        {
            RunInSta(() =>
            {
                var typoDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/Typography.xaml", UriKind.Absolute)
                };

                Assert.NotNull(typoDict);
                Assert.NotNull(typoDict["Vellum.Style.TextBlock.Body"]);
                Assert.NotNull(typoDict["Vellum.Style.TextBlock.Secondary"]);
                Assert.NotNull(typoDict["Vellum.Style.TextBlock.Heading"]);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                Assert.NotNull(themeDict[typeof(TextBlock)]);

                var textBlock = new TextBlock
                {
                    Style = (Style)typoDict["Vellum.Style.TextBlock.Body"],
                    Text = "Test Body Text"
                };

                Assert.NotNull(textBlock.Style);
            });
        }

        [Fact]
        public void Test_DemoViews_InitializationWithVellumTheme()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var views = new (string Name, Func<FrameworkElement> Factory)[]
                {
                    ("Dashboard", () => new DashboardView()),
                    ("Buttons", () => new ButtonsView()),
                    ("Inputs", () => new InputsView()),
                    ("DataTables", () => new DataTablesView()),
                    ("Navigation", () => new NavigationDemoView()),
                    ("Cards", () => new CardsContainersView()),
                    ("DesignSystem", () => new DesignSystemView()),
                    ("EmailClient", () => new EmailClientView()),
                    ("DeveloperTools", () => new DeveloperToolsView()),
                    ("MainWindow", () => new VellumUI.Demo.MainWindow())
                };

                foreach (var (name, factory) in views)
                {
                    var view = factory();
                    Assert.NotNull(view);
                    view.Resources.MergedDictionaries.Add(themeDict);
                    view.Measure(new Size(1200, 800));
                    view.Arrange(new Rect(0, 0, 1200, 800));
                    view.UpdateLayout();
                }

                // Dispatch pending layout and render operations
                var frame = new System.Windows.Threading.DispatcherFrame();
                System.Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvoke(
                    System.Windows.Threading.DispatcherPriority.Background,
                    new Action(() => frame.Continue = false));
                System.Windows.Threading.Dispatcher.PushFrame(frame);
            });
        }

        [Fact]
        public void Test_MainWindow_InitialViewState()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var window = new VellumUI.Demo.MainWindow();
                window.Resources.MergedDictionaries.Add(themeDict);
                window.Show();
                window.Measure(new Size(1180, 740));
                window.Arrange(new Rect(0, 0, 1180, 740));
                window.UpdateLayout();

                System.Console.WriteLine($"[DEBUG_LOG] window.Content: {window.Content?.GetType().FullName ?? "null"}");
                System.Console.WriteLine($"[DEBUG_LOG] VisualChildrenCount: {VisualTreeHelper.GetChildrenCount(window)}");
                DumpVisualTree(window, 0);

                var vm = window.DataContext as VellumUI.Demo.ViewModels.MainViewModel;
                Assert.NotNull(vm);
                Assert.Equal("Dashboard", vm.SelectedSection);

                var sections = new[] { "Dashboard", "Buttons", "Inputs", "DataTables", "NavigationDemo", "CardsContainers", "DesignSystem", "EmailClient" };
                foreach (var sectionName in sections)
                {
                    vm.SelectedSection = sectionName;
                    window.Measure(new Size(1180, 740));
                    window.Arrange(new Rect(0, 0, 1180, 740));
                    window.UpdateLayout();
                }
                vm.SelectedSection = "Dashboard";
                window.UpdateLayout();

                // Find DashboardView in visual tree
                var dashboard = FindVisualChild<DashboardView>(window);
                Assert.NotNull(dashboard);
                Assert.Equal(Visibility.Visible, dashboard.Visibility);

                // Navigate to EmailClient section and verify EmailClientView is Visible and Dashboard is Collapsed
                vm.NavigateCommand.Execute("EmailClient");
                window.UpdateLayout();
                var emailView = FindVisualChild<EmailClientView>(window);
                Assert.NotNull(emailView);
                Assert.Equal(Visibility.Visible, emailView.Visibility);
                Assert.Equal(Visibility.Collapsed, dashboard.Visibility);

                // Switch back to Dashboard
                vm.NavigateCommand.Execute("Dashboard");
                window.UpdateLayout();
                Assert.Equal(Visibility.Visible, dashboard.Visibility);
                Assert.Equal(Visibility.Collapsed, emailView.Visibility);

                // Test Window Maximized and Restore transitions
                window.WindowState = WindowState.Maximized;
                Assert.Equal(WindowState.Maximized, window.WindowState);
                var windowRoot = window.Template.FindName("PART_WindowRoot", window) as Border;
                Assert.NotNull(windowRoot);
                Assert.True(windowRoot.Margin.Left > 0);
                Assert.True(windowRoot.Margin.Top > 0);
                Assert.Equal(new Thickness(0), windowRoot.BorderThickness);

                window.WindowState = WindowState.Normal;
                Assert.Equal(WindowState.Normal, window.WindowState);
                Assert.Equal(new Thickness(0), windowRoot.Margin);
                Assert.Equal(window.BorderThickness, windowRoot.BorderThickness);

                window.Close();
            });
        }

        [Fact]
        public void Test_VellumNav_VisualHierarchyAndSections()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var nav = new VellumLeftNav();
                nav.Resources.MergedDictionaries.Add(themeDict);

                var section = new VellumNavSection { Header = "TEST SECTION" };
                section.Resources.MergedDictionaries.Add(themeDict);

                var item1 = new VellumNavItem { Header = "Item 1", IsSelected = true };
                var item2 = new VellumNavItem { Header = "Item 2" };
                item1.Resources.MergedDictionaries.Add(themeDict);
                item2.Resources.MergedDictionaries.Add(themeDict);

                nav.Items.Add(section);
                nav.Items.Add(item1);
                nav.Items.Add(item2);

                nav.ApplyTemplate();
                nav.Measure(new Size(200, 400));
                nav.Arrange(new Rect(0, 0, 200, 400));
                nav.UpdateLayout();

                Assert.True(item1.IsSelected);
                Assert.False(item2.IsSelected);
                Assert.Equal("TEST SECTION", section.Header);

                // Test compact mode
                nav.IsCompact = true;
                nav.Measure(new Size(48, 400));
                nav.Arrange(new Rect(0, 0, 48, 400));
                nav.UpdateLayout();
                Assert.True(nav.IsCompact);
            });
        }

        [Fact]
        public void Test_VellumNavSection_And_NavItem_CompactProperties()
        {
            RunInSta(() =>
            {
                var section = new VellumNavSection { Header = "GROUP 1", IsCompact = true };
                Assert.True(section.IsCompact);
                Assert.Equal("GROUP 1", section.Header);

                var item = new VellumNavItem { Header = "Home", IsCompact = true };
                Assert.True(item.IsCompact);
                Assert.Equal("Home", item.Header);
            });
        }

        [Fact]
        public void Test_VellumTag_PropertiesAndEvents()
        {
            RunInSta(() =>
            {
                var tag = new VellumTag
                {
                    Content = "Kubernetes",
                    IsSelectable = true,
                    IsRemovable = true,
                    IsSelected = false
                };

                Assert.Equal("Kubernetes", tag.Content);
                Assert.True(tag.IsSelectable);
                Assert.True(tag.IsRemovable);
                Assert.False(tag.IsSelected);

                bool closedEventFired = false;
                tag.Closed += (s, e) => closedEventFired = true;

                tag.Close();
                Assert.True(closedEventFired);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };
                tag.Resources.MergedDictionaries.Add(themeDict);
                tag.Style = (Style)themeDict[typeof(VellumTag)];
                tag.ApplyTemplate();
                tag.Measure(new Size(120, 24));
                tag.Arrange(new Rect(0, 0, 120, 24));
                tag.UpdateLayout();
                Assert.True(tag.DesiredSize.Width > 0);
            });
        }

        [Fact]
        public void Test_VellumSegmentedControl_ItemsAndSelection()
        {
            RunInSta(() =>
            {
                var control = new VellumSegmentedControl();
                var item1 = new VellumSegmentedItem { Content = "Day", IsChecked = true };
                var item2 = new VellumSegmentedItem { Content = "Week", BadgeText = "7" };
                var item3 = new VellumSegmentedItem { Content = "Month" };

                control.Items.Add(item1);
                control.Items.Add(item2);
                control.Items.Add(item3);

                Assert.Equal(3, control.Items.Count);
                Assert.True(item1.IsChecked);
                Assert.Equal("7", item2.BadgeText);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };
                control.Resources.MergedDictionaries.Add(themeDict);
                item1.Resources.MergedDictionaries.Add(themeDict);
                item2.Resources.MergedDictionaries.Add(themeDict);
                item3.Resources.MergedDictionaries.Add(themeDict);

                control.ApplyTemplate();
                control.Measure(new Size(200, 32));
                control.Arrange(new Rect(0, 0, 200, 32));
                control.UpdateLayout();
                Assert.True(control.DesiredSize.Width > 0);
            });
        }

        [Fact]
        public void Test_VellumStatCard_PropertiesAndLayout()
        {
            RunInSta(() =>
            {
                var stat = new VellumStatCard
                {
                    Title = "CPU LOAD",
                    Value = "42.5",
                    Unit = "%",
                    TrendText = "+3.1%",
                    TrendDirection = VellumTrendDirection.Up,
                    Description = "peak workload",
                    ShowTopAccent = true
                };

                Assert.Equal("CPU LOAD", stat.Title);
                Assert.Equal("42.5", stat.Value);
                Assert.Equal("%", stat.Unit);
                Assert.Equal("+3.1%", stat.TrendText);
                Assert.Equal(VellumTrendDirection.Up, stat.TrendDirection);
                Assert.True(stat.ShowTopAccent);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };
                stat.Resources.MergedDictionaries.Add(themeDict);
                stat.Style = (Style)themeDict[typeof(VellumStatCard)];
                stat.ApplyTemplate();
                stat.Measure(new Size(200, 100));
                stat.Arrange(new Rect(0, 0, 200, 100));
                stat.UpdateLayout();
                Assert.True(stat.DesiredSize.Height > 0);
            });
        }

        [Fact]
        public void Test_VellumCallout_PropertiesAndDismiss()
        {
            RunInSta(() =>
            {
                var callout = new VellumCallout
                {
                    Title = "Maintenance Notice",
                    Content = "Cluster updates in progress",
                    Severity = VellumCalloutSeverity.Warning,
                    IsDismissible = true
                };

                Assert.Equal("Maintenance Notice", callout.Title);
                Assert.Equal("Cluster updates in progress", callout.Content);
                Assert.Equal(VellumCalloutSeverity.Warning, callout.Severity);
                Assert.True(callout.IsDismissible);
                Assert.Equal(Visibility.Visible, callout.Visibility);

                bool dismissedEventFired = false;
                callout.Dismissed += (s, e) => dismissedEventFired = true;

                callout.Dismiss();
                Assert.True(dismissedEventFired);
                Assert.Equal(Visibility.Collapsed, callout.Visibility);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };
                callout.Resources.MergedDictionaries.Add(themeDict);
                callout.Style = (Style)themeDict[typeof(VellumCallout)];
                callout.ApplyTemplate();
                callout.Measure(new Size(300, 60));
                callout.Arrange(new Rect(0, 0, 300, 60));
                callout.UpdateLayout();
            });
        }

        [Fact]
        public void Test_Controls_CornerRadius_And_TemplateInstantiation()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                // VellumCard
                var card = new VellumCard { Header = "Card Header", Content = "Card Content" };
                card.Resources.MergedDictionaries.Add(themeDict);
                card.Style = (Style)themeDict[typeof(VellumCard)];
                card.ApplyTemplate();
                card.Measure(new Size(200, 100));
                card.Arrange(new Rect(0, 0, 200, 100));
                card.UpdateLayout();
                Assert.Equal(new CornerRadius(2), card.CornerRadius);

                // VellumBadge
                var badge = new VellumBadge { Content = "TEST" };
                badge.Resources.MergedDictionaries.Add(themeDict);
                badge.Style = (Style)themeDict[typeof(VellumBadge)];
                badge.ApplyTemplate();
                badge.Measure(new Size(100, 30));
                badge.Arrange(new Rect(0, 0, 100, 30));
                badge.UpdateLayout();
                Assert.Equal(new CornerRadius(2), badge.CornerRadius);

                // VellumTag
                var tag = new VellumTag { Content = "Tag Content" };
                tag.Resources.MergedDictionaries.Add(themeDict);
                tag.Style = (Style)themeDict[typeof(VellumTag)];
                tag.ApplyTemplate();
                tag.Measure(new Size(100, 30));
                tag.Arrange(new Rect(0, 0, 100, 30));
                tag.UpdateLayout();
                Assert.Equal(new CornerRadius(2), tag.CornerRadius);

                // VellumSegmentedControl & VellumSegmentedItem
                var segCtrl = new VellumSegmentedControl();
                var segItem = new VellumSegmentedItem { Content = "Item 1" };
                segCtrl.Items.Add(segItem);
                segCtrl.Resources.MergedDictionaries.Add(themeDict);
                segItem.Resources.MergedDictionaries.Add(themeDict);
                segCtrl.Style = (Style)themeDict[typeof(VellumSegmentedControl)];
                segItem.Style = (Style)themeDict[typeof(VellumSegmentedItem)];
                segCtrl.ApplyTemplate();
                segItem.ApplyTemplate();
                segCtrl.Measure(new Size(200, 40));
                segCtrl.Arrange(new Rect(0, 0, 200, 40));
                segCtrl.UpdateLayout();
                Assert.Equal(new CornerRadius(2), segCtrl.CornerRadius);
                Assert.Equal(new CornerRadius(2), segItem.CornerRadius);

                // VellumStatCard
                var statCard = new VellumStatCard { Title = "STAT", Value = "100" };
                statCard.Resources.MergedDictionaries.Add(themeDict);
                statCard.Style = (Style)themeDict[typeof(VellumStatCard)];
                statCard.ApplyTemplate();
                statCard.Measure(new Size(200, 100));
                statCard.Arrange(new Rect(0, 0, 200, 100));
                statCard.UpdateLayout();
                Assert.Equal(new CornerRadius(2), statCard.CornerRadius);

                // VellumCallout
                var callout = new VellumCallout { Title = "Callout Title" };
                callout.Resources.MergedDictionaries.Add(themeDict);
                callout.Style = (Style)themeDict[typeof(VellumCallout)];
                callout.ApplyTemplate();
                callout.Measure(new Size(300, 60));
                callout.Arrange(new Rect(0, 0, 300, 60));
                callout.UpdateLayout();
                Assert.Equal(new CornerRadius(2), callout.CornerRadius);

                // VellumTabControl & VellumTabPage
                var tabCtrl = new VellumTabControl();
                var tabPage = new VellumTabPage { Header = "Page 1", Content = "Page Content", Icon = Geometry.Parse("M0,0 L10,10"), BadgeText = "NEW", IsClosable = true };
                tabCtrl.Items.Add(tabPage);
                tabCtrl.Resources.MergedDictionaries.Add(themeDict);
                tabPage.Resources.MergedDictionaries.Add(themeDict);
                tabCtrl.Style = (Style)themeDict[typeof(VellumTabControl)];
                tabPage.Style = (Style)themeDict[typeof(VellumTabPage)];
                tabCtrl.ApplyTemplate();
                tabPage.ApplyTemplate();
                tabCtrl.Measure(new Size(400, 200));
                tabCtrl.Arrange(new Rect(0, 0, 400, 200));
                tabCtrl.UpdateLayout();
                Assert.Equal(new CornerRadius(2), tabCtrl.CornerRadius);
                Assert.Equal(new CornerRadius(2), tabPage.CornerRadius);

                // VellumButtonGroup
                var btnGroup = new VellumButtonGroup();
                var btn1 = new Button { Content = "Btn 1" };
                var btn2 = new Button { Content = "Btn 2" };
                btnGroup.Items.Add(btn1);
                btnGroup.Items.Add(btn2);
                btnGroup.Resources.MergedDictionaries.Add(themeDict);
                btnGroup.Style = (Style)themeDict[typeof(VellumButtonGroup)];
                btnGroup.ApplyTemplate();
                btnGroup.Measure(new Size(200, 40));
                btnGroup.Arrange(new Rect(0, 0, 200, 40));
                btnGroup.UpdateLayout();
                Assert.Equal(new CornerRadius(2), btnGroup.CornerRadius);
            });
        }

        [Fact]
        public void Test_VellumTabControl_PropertiesAndStyles()
        {
            RunInSta(() =>
            {
                var tabControl = new VellumTabControl
                {
                    TabStyle = VellumTabStyle.Pill,
                    ShowAddButton = true,
                    AddTabToolTip = "Add New Workspace"
                };

                Assert.Equal(VellumTabStyle.Pill, tabControl.TabStyle);
                Assert.True(tabControl.ShowAddButton);
                Assert.Equal("Add New Workspace", tabControl.AddTabToolTip);
                Assert.Equal(new CornerRadius(2), tabControl.CornerRadius);

                var page1 = new VellumTabPage
                {
                    Header = "Overview",
                    BadgeText = "Active",
                    IsClosable = false
                };

                var page2 = new VellumTabItem
                {
                    Header = "Logs",
                    BadgeText = "12",
                    IsClosable = true
                };

                tabControl.Items.Add(page1);
                tabControl.Items.Add(page2);

                Assert.Equal(2, tabControl.Items.Count);
                Assert.False(page1.IsClosable);
                Assert.True(page2.IsClosable);
                Assert.Equal("Active", page1.BadgeText);
                Assert.Equal("12", page2.BadgeText);
            });
        }

        [Fact]
        public void Test_VellumTabPage_CloseCommandAndEvent()
        {
            RunInSta(() =>
            {
                var tabControl = new VellumTabControl();
                bool customCommandExecuted = false;
                bool closedEventRaised = false;

                var customCloseCommand = new RelayCommandTest(_ => customCommandExecuted = true);

                var page = new VellumTabPage
                {
                    Header = "Terminal",
                    IsClosable = true,
                    CloseCommand = customCloseCommand
                };

                page.Closed += (s, e) => closedEventRaised = true;

                tabControl.Items.Add(page);
                Assert.Single(tabControl.Items);

                page.Close();

                Assert.True(customCommandExecuted);
                Assert.True(closedEventRaised);
                Assert.Empty(tabControl.Items);
            });
        }

        [Fact]
        public void Test_VellumTabPage_CloseRequested_Cancellation()
        {
            RunInSta(() =>
            {
                var tabControl = new VellumTabControl();
                bool closedEventRaised = false;

                var page = new VellumTabPage
                {
                    Header = "Unsaved Document",
                    IsClosable = true
                };

                page.CloseRequested += (s, e) =>
                {
                    e.Cancel = true; // cancel closing
                };

                page.Closed += (s, e) => closedEventRaised = true;

                tabControl.Items.Add(page);
                page.Close();

                Assert.False(closedEventRaised);
                Assert.Single(tabControl.Items);
            });
        }

        [Fact]
        public void Test_VellumDatePicker_PropertiesAndTemplate()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var datePicker = new VellumDatePicker
                {
                    Placeholder = "Pick date...",
                    CornerRadius = new CornerRadius(3),
                    SelectedDate = new DateTime(2026, 11, 12)
                };
                datePicker.Resources.MergedDictionaries.Add(themeDict);
                datePicker.Style = (Style)themeDict[typeof(VellumDatePicker)];

                Assert.Equal("Pick date...", datePicker.Placeholder);
                Assert.Equal(new CornerRadius(3), datePicker.CornerRadius);
                Assert.Equal(new DateTime(2026, 11, 12), datePicker.SelectedDate);

                datePicker.ApplyTemplate();
                datePicker.Measure(new Size(200, 32));
                datePicker.Arrange(new Rect(0, 0, 200, 32));
                datePicker.UpdateLayout();

                Assert.True(datePicker.DesiredSize.Width > 0);
                Assert.True(datePicker.DesiredSize.Height > 0);
            });
        }

        [Fact]
        public void Test_Calendar_StylingAndSelection()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var calendar = new Calendar
                {
                    SelectedDate = new DateTime(2026, 11, 12)
                };
                calendar.Resources.MergedDictionaries.Add(themeDict);
                calendar.Style = (Style)themeDict[typeof(Calendar)];

                Assert.Equal(new DateTime(2026, 11, 12), calendar.SelectedDate);

                calendar.ApplyTemplate();
                calendar.Measure(new Size(220, 220));
                calendar.Arrange(new Rect(0, 0, 220, 220));
                calendar.UpdateLayout();

                Assert.True(calendar.DesiredSize.Width > 0);
            });
        }

        [Fact]
        public void Test_VellumColorPicker_RgbAndHexSync()
        {
            RunInSta(() =>
            {
                var colorPicker = new VellumColorPicker();

                // Initial default check (Cyan #0EA5E9)
                Assert.Equal(Color.FromRgb(14, 165, 233), colorPicker.SelectedColor);
                Assert.Equal("#0EA5E9", colorPicker.HexCode);
                Assert.Equal(14, colorPicker.R);
                Assert.Equal(165, colorPicker.G);
                Assert.Equal(233, colorPicker.B);
                Assert.Equal(255, colorPicker.A);

                // Change via SelectedColor
                colorPicker.SelectedColor = Color.FromArgb(255, 244, 63, 94); // Rose
                Assert.Equal("#F43F5E", colorPicker.HexCode);
                Assert.Equal(244, colorPicker.R);
                Assert.Equal(63, colorPicker.G);
                Assert.Equal(94, colorPicker.B);

                // Change via HexCode
                colorPicker.HexCode = "#10B981"; // Emerald
                Assert.Equal(Color.FromRgb(16, 185, 129), colorPicker.SelectedColor);
                Assert.Equal(16, colorPicker.R);
                Assert.Equal(185, colorPicker.G);
                Assert.Equal(129, colorPicker.B);

                // Change via RGB
                colorPicker.R = 139;
                colorPicker.G = 92;
                colorPicker.B = 246; // Violet
                Assert.Equal(Color.FromRgb(139, 92, 246), colorPicker.SelectedColor);
                Assert.Equal("#8B5CF6", colorPicker.HexCode);
            });
        }

        [Fact]
        public void Test_VellumColorPicker_PaletteSelectionAndModes()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var colorPicker = new VellumColorPicker
                {
                    DisplayMode = VellumColorPickerMode.Inline
                };
                colorPicker.Resources.MergedDictionaries.Add(themeDict);
                colorPicker.Style = (Style)themeDict[typeof(VellumColorPicker)];

                Assert.NotNull(colorPicker.PaletteColors);
                Assert.NotEmpty(colorPicker.PaletteColors);

                // Select from Palette via Command
                var targetColor = Color.FromRgb(245, 158, 11); // Amber
                Assert.True(colorPicker.SelectColorCommand.CanExecute(targetColor));
                colorPicker.SelectColorCommand.Execute(targetColor);

                Assert.Equal(targetColor, colorPicker.SelectedColor);
                Assert.Equal("#F59E0B", colorPicker.HexCode);

                colorPicker.ApplyTemplate();
                colorPicker.Measure(new Size(280, 400));
                colorPicker.Arrange(new Rect(0, 0, 280, 400));
                colorPicker.UpdateLayout();

                Assert.True(colorPicker.DesiredSize.Width > 0);
            });
        }

        [Fact]
        public void Test_EmailClient_ViewModel_And_View_Functionality()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                // 1. Test ViewModel logic
                var vm = new VellumUI.Demo.ViewModels.EmailClientViewModel();
                Assert.NotEmpty(vm.Folders);
                Assert.NotEmpty(vm.AllEmails);
                Assert.NotEmpty(vm.FilteredEmails);
                Assert.NotNull(vm.SelectedEmail);
                Assert.True(vm.HasSelectedEmail);

                // Filter by unread
                vm.SelectedFilter = "Unread";
                Assert.All(vm.FilteredEmails, e => Assert.True(e.IsUnread));

                // Filter by search query
                vm.SelectedFilter = "All";
                vm.SearchQuery = "Sarah";
                Assert.Single(vm.FilteredEmails);
                Assert.Contains("Sarah Jenkins", vm.FilteredEmails[0].SenderName);

                // Star toggle
                var targetEmail = vm.FilteredEmails[0];
                bool initialStar = targetEmail.IsStarred;
                vm.ToggleStarCommand.Execute(targetEmail);
                Assert.Equal(!initialStar, targetEmail.IsStarred);

                // Send reply
                vm.SelectedEmail = targetEmail;
                vm.ReplyText = "Thanks Sarah! The architecture proposal looks great.";
                int countBefore = vm.AllEmails.Count;
                vm.SendReplyCommand.Execute(null);
                Assert.Equal(countBefore + 1, vm.AllEmails.Count);
                Assert.Empty(vm.ReplyText);
                Assert.True(vm.IsStatusBannerVisible);

                // Folder selection (Drafts)
                vm.SearchQuery = string.Empty;
                vm.SelectFolderCommand.Execute("Drafts");
                Assert.Equal("Drafts", vm.SelectedFolder?.Name);
                Assert.NotEmpty(vm.FilteredEmails);
                Assert.All(vm.FilteredEmails, e => Assert.Equal("Drafts", e.Folder));

                // Folder selection (Sent)
                vm.SelectFolderCommand.Execute("Sent");
                Assert.Equal("Sent", vm.SelectedFolder?.Name);
                Assert.NotEmpty(vm.FilteredEmails);

                // Mark all read
                vm.SelectFolderCommand.Execute("Inbox");
                vm.MarkAllReadCommand.Execute(null);
                Assert.All(vm.FilteredEmails, e => Assert.False(e.IsUnread));

                // Archive email
                var emailToArchive = vm.FilteredEmails.First();
                vm.ArchiveCommand.Execute(emailToArchive);
                Assert.Equal("Archive", emailToArchive.Folder);

                // Delete email to trash
                var emailToDelete = vm.FilteredEmails.First();
                vm.DeleteCommand.Execute(emailToDelete);
                Assert.Equal("Trash", emailToDelete.Folder);

                // 2. Test View layout and tree
                var view = new EmailClientView
                {
                    DataContext = vm
                };
                view.Resources.MergedDictionaries.Add(themeDict);
                view.Measure(new Size(1200, 800));
                view.Arrange(new Rect(0, 0, 1200, 800));
                view.UpdateLayout();

                Assert.True(view.DesiredSize.Width > 0);
                Assert.True(view.DesiredSize.Height > 0);

                var searchBox = FindVisualChild<VellumSearchBox>(view);
                Assert.NotNull(searchBox);

                var cards = new List<VellumCard>();
                void CollectCards(DependencyObject parent)
                {
                    int count = VisualTreeHelper.GetChildrenCount(parent);
                    for (int i = 0; i < count; i++)
                    {
                        var child = VisualTreeHelper.GetChild(parent, i);
                        if (child is VellumCard c) cards.Add(c);
                        CollectCards(child);
                    }
                }
                CollectCards(view);
                Assert.NotEmpty(cards);
            });
        }

        [Fact]
        public void Test_VellumButtonGroup_Defaults_And_CustomProperties()
        {
            RunInSta(() =>
            {
                var group = new VellumButtonGroup();
                Assert.Equal(Orientation.Horizontal, group.Orientation);
                Assert.Equal(new CornerRadius(2), group.CornerRadius);
                Assert.Equal(VellumButtonGroupSize.Default, group.Size);

                group.Orientation = Orientation.Vertical;
                group.CornerRadius = new CornerRadius(4);
                group.Size = VellumButtonGroupSize.Large;

                Assert.Equal(Orientation.Vertical, group.Orientation);
                Assert.Equal(new CornerRadius(4), group.CornerRadius);
                Assert.Equal(VellumButtonGroupSize.Large, group.Size);

                var dummyButton = new Button();
                VellumButtonGroup.SetCornerRadius(dummyButton, new CornerRadius(3));
                VellumButtonGroup.SetPosition(dummyButton, VellumButtonGroupPosition.First);
                VellumButtonGroup.SetSize(dummyButton, VellumButtonGroupSize.Small);

                Assert.Equal(new CornerRadius(3), VellumButtonGroup.GetCornerRadius(dummyButton));
                Assert.Equal(VellumButtonGroupPosition.First, VellumButtonGroup.GetPosition(dummyButton));
                Assert.Equal(VellumButtonGroupSize.Small, VellumButtonGroup.GetSize(dummyButton));
            });
        }

        [Fact]
        public void Test_VellumButtonGroup_Horizontal_PositionAndCornerRadiusAndMargins()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var group = new VellumButtonGroup
                {
                    Orientation = Orientation.Horizontal,
                    CornerRadius = new CornerRadius(4)
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(VellumButtonGroup)];

                var btn1 = new Button { Content = "First" };
                var btn2 = new Button { Content = "Middle" };
                var btn3 = new Button { Content = "Last" };

                group.Items.Add(btn1);
                group.Items.Add(btn2);
                group.Items.Add(btn3);

                group.ApplyTemplate();
                group.Measure(new Size(500, 100));
                group.Arrange(new Rect(0, 0, 500, 100));
                group.UpdateLayout();

                // Button 1 (First)
                Assert.Equal(VellumButtonGroupPosition.First, VellumButtonGroup.GetPosition(btn1));
                Assert.Equal(new CornerRadius(4, 0, 0, 4), VellumButtonGroup.GetCornerRadius(btn1));
                Assert.Equal(new Thickness(0), btn1.Margin);

                // Button 2 (Middle)
                Assert.Equal(VellumButtonGroupPosition.Middle, VellumButtonGroup.GetPosition(btn2));
                Assert.Equal(new CornerRadius(0), VellumButtonGroup.GetCornerRadius(btn2));
                Assert.Equal(new Thickness(-1, 0, 0, 0), btn2.Margin);

                // Button 3 (Last)
                Assert.Equal(VellumButtonGroupPosition.Last, VellumButtonGroup.GetPosition(btn3));
                Assert.Equal(new CornerRadius(0, 4, 4, 0), VellumButtonGroup.GetCornerRadius(btn3));
                Assert.Equal(new Thickness(-1, 0, 0, 0), btn3.Margin);
            });
        }

        [Fact]
        public void Test_VellumButtonGroup_Vertical_PositionAndCornerRadiusAndMargins()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var group = new VellumButtonGroup
                {
                    Orientation = Orientation.Vertical,
                    CornerRadius = new CornerRadius(4)
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(VellumButtonGroup)];

                var btn1 = new Button { Content = "Top" };
                var btn2 = new Button { Content = "Center" };
                var btn3 = new Button { Content = "Bottom" };

                group.Items.Add(btn1);
                group.Items.Add(btn2);
                group.Items.Add(btn3);

                group.ApplyTemplate();
                group.Measure(new Size(200, 300));
                group.Arrange(new Rect(0, 0, 200, 300));
                group.UpdateLayout();

                // Button 1 (First/Top)
                Assert.Equal(VellumButtonGroupPosition.First, VellumButtonGroup.GetPosition(btn1));
                Assert.Equal(new CornerRadius(4, 4, 0, 0), VellumButtonGroup.GetCornerRadius(btn1));
                Assert.Equal(new Thickness(0), btn1.Margin);

                // Button 2 (Middle/Center)
                Assert.Equal(VellumButtonGroupPosition.Middle, VellumButtonGroup.GetPosition(btn2));
                Assert.Equal(new CornerRadius(0), VellumButtonGroup.GetCornerRadius(btn2));
                Assert.Equal(new Thickness(0, -1, 0, 0), btn2.Margin);

                // Button 3 (Last/Bottom)
                Assert.Equal(VellumButtonGroupPosition.Last, VellumButtonGroup.GetPosition(btn3));
                Assert.Equal(new CornerRadius(0, 0, 4, 4), VellumButtonGroup.GetCornerRadius(btn3));
                Assert.Equal(new Thickness(0, -1, 0, 0), btn3.Margin);
            });
        }

        [Fact]
        public void Test_VellumButtonGroup_Single_Item()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var group = new VellumButtonGroup
                {
                    CornerRadius = new CornerRadius(3)
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(VellumButtonGroup)];

                var btn = new Button { Content = "Solo" };
                group.Items.Add(btn);

                group.ApplyTemplate();
                group.Measure(new Size(200, 50));
                group.Arrange(new Rect(0, 0, 200, 50));
                group.UpdateLayout();

                Assert.Equal(VellumButtonGroupPosition.Single, VellumButtonGroup.GetPosition(btn));
                Assert.Equal(new CornerRadius(3, 3, 3, 3), VellumButtonGroup.GetCornerRadius(btn));
                Assert.Equal(new Thickness(0), btn.Margin);
            });
        }

        [Fact]
        public void Test_VellumButtonGroup_Sizing_Variants()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                // Small
                var groupSmall = new VellumButtonGroup { Size = VellumButtonGroupSize.Small };
                groupSmall.Resources.MergedDictionaries.Add(themeDict);
                groupSmall.Style = (Style)themeDict[typeof(VellumButtonGroup)];
                var btnSmall = new Button { Content = "Small" };
                groupSmall.Items.Add(btnSmall);
                groupSmall.ApplyTemplate();
                groupSmall.Measure(new Size(200, 50));
                groupSmall.Arrange(new Rect(0, 0, 200, 50));
                groupSmall.UpdateLayout();
                Assert.Equal(24.0, btnSmall.Height);

                // Large
                var groupLarge = new VellumButtonGroup { Size = VellumButtonGroupSize.Large };
                groupLarge.Resources.MergedDictionaries.Add(themeDict);
                groupLarge.Style = (Style)themeDict[typeof(VellumButtonGroup)];
                var btnLarge = new Button { Content = "Large" };
                groupLarge.Items.Add(btnLarge);
                groupLarge.ApplyTemplate();
                groupLarge.Measure(new Size(200, 50));
                groupLarge.Arrange(new Rect(0, 0, 200, 50));
                groupLarge.UpdateLayout();
                Assert.Equal(36.0, btnLarge.Height);
            });
        }

        [Fact]
        public void Test_VellumButtonGroup_ToggleAndRadioButtonStyles()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var group = new VellumButtonGroup();
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(VellumButtonGroup)];

                var toggle = new ToggleButton
                {
                    Content = "Bold",
                    IsChecked = true,
                    Style = (Style)themeDict["Vellum.Style.ToggleButton.Button"]
                };
                var radio = new RadioButton
                {
                    Content = "Option 1",
                    IsChecked = false,
                    Style = (Style)themeDict["Vellum.Style.RadioButton.Button"]
                };

                group.Items.Add(toggle);
                group.Items.Add(radio);

                group.ApplyTemplate();
                group.Measure(new Size(300, 50));
                group.Arrange(new Rect(0, 0, 300, 50));
                group.UpdateLayout();

                Assert.Equal(VellumButtonGroupPosition.First, VellumButtonGroup.GetPosition(toggle));
                Assert.Equal(VellumButtonGroupPosition.Last, VellumButtonGroup.GetPosition(radio));
                Assert.True(toggle.IsChecked);
                Assert.False(radio.IsChecked);
            });
        }

        [Fact]
        public void Test_VellumButtonGroup_ItemsSource_Support()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var group = new VellumButtonGroup
                {
                    ItemsSource = new[] { "Action 1", "Action 2", "Action 3" }
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(VellumButtonGroup)];

                group.ApplyTemplate();
                group.Measure(new Size(400, 50));
                group.Arrange(new Rect(0, 0, 400, 50));
                group.UpdateLayout();

                Assert.Equal(3, group.Items.Count);
            });
        }

        [Fact]
        public void Test_VellumButtonGroup_With_TextBoxes_Horizontal_PositionCornerRadiusAndMargins()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var group = new VellumButtonGroup
                {
                    Orientation = Orientation.Horizontal,
                    CornerRadius = new CornerRadius(4)
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(VellumButtonGroup)];

                var btnPrepend = new Button { Content = "-" };
                btnPrepend.Style = (Style)themeDict[typeof(Button)];
                var txtInput = new TextBox { Text = "100", Width = 80 };
                txtInput.Style = (Style)themeDict[typeof(TextBox)];
                var btnAppend = new Button { Content = "+" };
                btnAppend.Style = (Style)themeDict[typeof(Button)];

                group.Items.Add(btnPrepend);
                group.Items.Add(txtInput);
                group.Items.Add(btnAppend);

                group.ApplyTemplate();
                group.Measure(new Size(500, 100));
                group.Arrange(new Rect(0, 0, 500, 100));
                group.UpdateLayout();

                // Button Prepend (First)
                Assert.Equal(VellumButtonGroupPosition.First, VellumButtonGroup.GetPosition(btnPrepend));
                Assert.Equal(new CornerRadius(4, 0, 0, 4), VellumButtonGroup.GetCornerRadius(btnPrepend));
                Assert.Equal(new Thickness(0), btnPrepend.Margin);

                // TextBox (Middle)
                Assert.Equal(VellumButtonGroupPosition.Middle, VellumButtonGroup.GetPosition(txtInput));
                Assert.Equal(new CornerRadius(0), VellumButtonGroup.GetCornerRadius(txtInput));
                Assert.Equal(new Thickness(-1, 0, 0, 0), txtInput.Margin);

                // Button Append (Last)
                Assert.Equal(VellumButtonGroupPosition.Last, VellumButtonGroup.GetPosition(btnAppend));
                Assert.Equal(new CornerRadius(0, 4, 4, 0), VellumButtonGroup.GetCornerRadius(btnAppend));
                Assert.Equal(new Thickness(-1, 0, 0, 0), btnAppend.Margin);

                // Check internal Border CornerRadius of TextBox template
                txtInput.ApplyTemplate();
                var border = FindVisualChild<Border>(txtInput);
                Assert.NotNull(border);
                Assert.Equal(new CornerRadius(0), border.CornerRadius);
            });
        }

        [Fact]
        public void Test_VellumButtonGroup_With_TextBoxes_SizingVariants()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                // Small
                var groupSmall = new VellumButtonGroup { Size = VellumButtonGroupSize.Small };
                groupSmall.Resources.MergedDictionaries.Add(themeDict);
                groupSmall.Style = (Style)themeDict[typeof(VellumButtonGroup)];
                var txtSmall = new TextBox { Text = "Small" };
                txtSmall.Style = (Style)themeDict[typeof(TextBox)];
                groupSmall.Items.Add(txtSmall);
                groupSmall.ApplyTemplate();
                groupSmall.Measure(new Size(200, 50));
                groupSmall.Arrange(new Rect(0, 0, 200, 50));
                groupSmall.UpdateLayout();

                Assert.Equal(24.0, txtSmall.Height);
                Assert.Equal(new Thickness(5, 1, 5, 1), txtSmall.Padding);

                // Large
                var groupLarge = new VellumButtonGroup { Size = VellumButtonGroupSize.Large };
                groupLarge.Resources.MergedDictionaries.Add(themeDict);
                groupLarge.Style = (Style)themeDict[typeof(VellumButtonGroup)];
                var txtLarge = new TextBox { Text = "Large" };
                txtLarge.Style = (Style)themeDict[typeof(TextBox)];
                groupLarge.Items.Add(txtLarge);
                groupLarge.ApplyTemplate();
                groupLarge.Measure(new Size(200, 50));
                groupLarge.Arrange(new Rect(0, 0, 200, 50));
                groupLarge.UpdateLayout();

                Assert.Equal(36.0, txtLarge.Height);
                Assert.Equal(new Thickness(8, 5, 8, 5), txtLarge.Padding);
            });
        }

        [Fact]
        public void Test_VellumButtonGroup_With_SearchBox_And_PasswordBox()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml", UriKind.Absolute)
                };

                var group = new VellumButtonGroup
                {
                    CornerRadius = new CornerRadius(3)
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(VellumButtonGroup)];

                var searchBox = new VellumSearchBox { Placeholder = "Search..." };
                searchBox.Style = (Style)themeDict[typeof(VellumSearchBox)];
                var btn = new Button { Content = "Go" };
                btn.Style = (Style)themeDict[typeof(Button)];

                group.Items.Add(searchBox);
                group.Items.Add(btn);

                group.ApplyTemplate();
                group.Measure(new Size(400, 50));
                group.Arrange(new Rect(0, 0, 400, 50));
                group.UpdateLayout();

                Assert.Equal(VellumButtonGroupPosition.First, VellumButtonGroup.GetPosition(searchBox));
                Assert.Equal(new CornerRadius(3, 0, 0, 3), VellumButtonGroup.GetCornerRadius(searchBox));

                searchBox.ApplyTemplate();
                var searchBorder = FindVisualChild<Border>(searchBox);
                Assert.NotNull(searchBorder);
                Assert.Equal(new CornerRadius(3, 0, 0, 3), searchBorder.CornerRadius);

                Assert.Equal(VellumButtonGroupPosition.Last, VellumButtonGroup.GetPosition(btn));
                Assert.Equal(new CornerRadius(0, 3, 3, 0), VellumButtonGroup.GetCornerRadius(btn));
            });
        }

        [Fact]
        public void Test_VellumNumericUpDown_Properties_And_Commands()
        {
            RunInSta(() =>
            {
                var num = new VellumNumericUpDown
                {
                    Minimum = 0,
                    Maximum = 100,
                    SmallChange = 5,
                    DecimalPlaces = 2,
                    Unit = "px",
                    Value = 50
                };

                num.ApplyTemplate();
                num.Measure(new Size(120, 30));
                num.Arrange(new Rect(0, 0, 120, 30));
                num.UpdateLayout();

                Assert.Equal(50.0, num.Value);
                Assert.Equal(0.0, num.Minimum);
                Assert.Equal(100.0, num.Maximum);
                Assert.Equal("px", num.Unit);
                Assert.Equal(2, num.DecimalPlaces);

                // Step up
                Assert.True(num.CanStepUp());
                num.StepUp();
                Assert.Equal(55.0, num.Value);

                // Step down
                Assert.True(num.CanStepDown());
                num.StepDown();
                Assert.Equal(50.0, num.Value);

                // Minimum and Maximum clamping
                num.Value = 150;
                Assert.Equal(100.0, num.Value);
                Assert.False(num.CanStepUp());

                num.Value = -20;
                Assert.Equal(0.0, num.Value);
                Assert.False(num.CanStepDown());

                // Value changed event
                double eventNewVal = 0;
                num.ValueChanged += (s, e) => { eventNewVal = e.NewValue; };
                num.Value = 25;
                Assert.Equal(25.0, eventNewVal);

                // Commands
                Assert.NotNull(num.UpCommand);
                Assert.NotNull(num.DownCommand);
                Assert.True(num.UpCommand.CanExecute(null));
                num.UpCommand.Execute(null);
                Assert.Equal(30.0, num.Value);
            });
        }

        [Fact]
        public void Test_VellumLogViewer_Functionality_And_Filtering()
        {
            RunInSta(() =>
            {
                var viewer = new VellumLogViewer();
                viewer.ApplyTemplate();

                // Add logs
                viewer.AddLog("System initialized", VellumLogLevel.Info, "Core");
                viewer.AddLog("Connecting to database...", VellumLogLevel.Debug, "Database");
                viewer.AddLog("Disk space low", VellumLogLevel.Warning, "Storage");
                viewer.AddLog("Failed to fetch node", VellumLogLevel.Error, "Network", "Connection timed out");

                Assert.NotNull(viewer.FilteredItemsSource);
                var items = viewer.FilteredItemsSource.Cast<VellumLogEntry>().ToList();
                Assert.Equal(4, items.Count);

                // Test min level filter
                viewer.MinLevel = VellumLogLevel.Warning;
                items = viewer.FilteredItemsSource.Cast<VellumLogEntry>().ToList();
                Assert.Equal(2, items.Count);

                // Test text filter
                viewer.MinLevel = VellumLogLevel.Trace;
                viewer.FilterText = "Database";
                items = viewer.FilteredItemsSource.Cast<VellumLogEntry>().ToList();
                Assert.Single(items);
                Assert.Equal("Connecting to database...", items[0].Message);

                // Test clear
                viewer.FilterText = string.Empty;
                viewer.Clear();
                items = viewer.FilteredItemsSource.Cast<VellumLogEntry>().ToList();
                Assert.Empty(items);
            });
        }

        [Fact]
        public void Test_VellumSparkline_Rendering_And_Properties()
        {
            RunInSta(() =>
            {
                var data = new List<double> { 10, 25, 18, 40, 32, 55, 48, 70 };
                var sparkline = new VellumSparkline
                {
                    Values = data,
                    Type = SparklineType.Line,
                    StrokeThickness = 2.0,
                    ShowDots = true,
                    HighlightLastPoint = true
                };

                sparkline.Measure(new Size(100, 30));
                sparkline.Arrange(new Rect(0, 0, 100, 30));
                sparkline.UpdateLayout();

                Assert.Equal(SparklineType.Line, sparkline.Type);
                Assert.Equal(8, sparkline.Values.Count());

                // Area sparkline
                sparkline.Type = SparklineType.Area;
                sparkline.Measure(new Size(100, 30));
                sparkline.Arrange(new Rect(0, 0, 100, 30));
                sparkline.UpdateLayout();
                Assert.Equal(SparklineType.Area, sparkline.Type);

                // Bar sparkline
                sparkline.Type = SparklineType.Bar;
                sparkline.Measure(new Size(100, 30));
                sparkline.Arrange(new Rect(0, 0, 100, 30));
                sparkline.UpdateLayout();
                Assert.Equal(SparklineType.Bar, sparkline.Type);
            });
        }

        [Fact]
        public void Test_VellumCommandPalette_Filtering_And_Execution()
        {
            RunInSta(() =>
            {
                var palette = new VellumCommandPalette();
                palette.ApplyTemplate();

                bool executedAction = false;
                palette.AddCommand("Open Dashboard", () => { executedAction = true; }, "Navigation", "Ctrl+D");
                palette.AddCommand("Run Diagnostics", () => { }, "Tools", "F5");
                palette.AddCommand("Export Metrics", () => { }, "File", "Ctrl+E");

                Assert.NotNull(palette.FilteredItems);
                var items = palette.FilteredItems.Cast<VellumCommandItem>().ToList();
                Assert.Equal(3, items.Count);

                // Filter by title / shortcut
                palette.SearchText = "Dashboard";
                items = palette.FilteredItems.Cast<VellumCommandItem>().ToList();
                Assert.Single(items);
                Assert.Equal("Open Dashboard", items[0].Title);

                // Open palette and execute item
                palette.Show();
                Assert.True(palette.IsOpen);

                palette.ExecuteItem(items[0]);
                Assert.True(executedAction);
                Assert.False(palette.IsOpen); // Closed on execute
            });
        }

        private class RelayCommandTest : System.Windows.Input.ICommand
        {
            private readonly Action<object?> _execute;
            public RelayCommandTest(Action<object?> execute) => _execute = execute;
            public bool CanExecute(object? parameter) => true;
            public void Execute(object? parameter) => _execute(parameter);
            public event EventHandler? CanExecuteChanged { add { } remove { } }
        }

        private static void DumpVisualTree(DependencyObject parent, int indent)
        {
            if (parent == null) return;
            string pad = new string(' ', indent * 2);
            System.Console.WriteLine($"[DEBUG_LOG] {pad}{parent.GetType().Name}");
            int count = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < count; i++)
            {
                DumpVisualTree(VisualTreeHelper.GetChild(parent, i), indent + 1);
            }
        }

        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;
            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childrenCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typedChild)
                    return typedChild;

                var result = FindVisualChild<T>(child);
                if (result != null)
                    return result;
            }
            return null;
        }
    }
}
