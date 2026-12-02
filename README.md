# Vellum UI

Vellum UI (VellumUI) is a modern, high-density WPF UI framework designed for technical applications, developer tools, telemetry dashboards, and data-intensive interfaces.

---

## Key Design Principles & Specifications

- **Minimal Margins & Padding**: Maximizes usable screen real estate (up to 40% higher data density).
- **Minimal / Zero Border Radiuses**: Clean, sharp 0–1px engineering aesthetic.
- **Dark Blue / Slate Palette**: Deep slate background `#0F172A` with layered `#1E293B` surfaces and `#090D16` canvas.
- **Primary & Secondary Colors**:
  - **Primary**: Electric Cyan / Sky (`#0EA5E9` / `#38BDF8`)
  - **Secondary**: Electric Violet (`#8B5CF6` / `#A78BFA`)
  - **Status Accents**: Success Emerald (`#10B981`), Warning Amber (`#F59E0B`), Danger Rose (`#F43F5E`), Info Cyan (`#06B6D4`).
- **Bright & Vibrant Foregrounds**: Ultra-crisp `#F8FAFC` primary typography paired with high-contrast vibrant text helpers (`#38BDF8`, `#4ADE80`, `#C084FC`, `#FDE047`, `#FB7185`).
- **Top Menus & Left Menus**: Dedicated controls for both horizontal header navigation (`VellumTopMenu`, `VellumTopMenuItem`) and collapsible vertical navigation drawers (`VellumLeftNav`, `VellumNavItem`, `VellumNavSection`).
- **Demonstration Showcase Application**: Built-in interactive showcase app (`VellumUI.Demo`) demonstrating all controls, tables, inputs, navigation, containers, and theme resources.

---

## Quick Start Guide

### 1. Reference Vellum UI in your WPF Project

Add a reference to `ARmunro.VellumUI` via NuGet package:

```powershell
dotnet add package ARmunro.VellumUI
```

Or reference `VellumUI.csproj` directly in your project.

### 2. Include Theme Resources in `App.xaml`

```xml
<Application x:Class="MyProject.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             StartupUri="MainWindow.xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceDictionary Source="pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml" />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

### 3. Use VellumWindow with Custom TitleBar and Top Navigation

```xml
<controls:VellumWindow x:Class="MyProject.MainWindow"
                       xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                       xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                       xmlns:controls="clr-namespace:VellumUI.Controls;assembly=VellumUI"
                       Title="My High Density App"
                       WindowIcon="{StaticResource Vellum.Icon.Geometry.Layers}"
                       Width="1100" Height="700">
    <controls:VellumWindow.TitleBarContent>
        <controls:VellumTopMenu>
            <controls:VellumTopMenuItem Header="File">
                <MenuItem Header="New" />
                <MenuItem Header="Open" />
                <MenuItem Header="Save" />
            </controls:VellumTopMenuItem>
            <controls:VellumTopMenuItem Header="View" />
            <controls:VellumTopMenuItem Header="Tools" />
        </controls:VellumTopMenu>
    </controls:VellumWindow.TitleBarContent>

    <Grid>
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="Auto" />
            <ColumnDefinition Width="*" />
        </Grid.ColumnDefinitions>

        <!-- Left Navigation Sidebar -->
        <controls:VellumLeftNav Grid.Column="0">
            <controls:VellumNavSection Header="WORKSPACE" />
            <controls:VellumNavItem Header="Dashboard" Icon="{StaticResource Vellum.Icon.Geometry.Dashboard}" IsSelected="True" />
            <controls:VellumNavItem Header="Data Tables" Icon="{StaticResource Vellum.Icon.Geometry.Table}" />
            <controls:VellumNavItem Header="Settings" Icon="{StaticResource Vellum.Icon.Geometry.Settings}" />
        </controls:VellumLeftNav>

        <!-- Main Content -->
        <Border Grid.Column="1" Padding="8">
            <controls:VellumCard Header="OVERVIEW" ShowTopAccent="True" HighlightBrush="{StaticResource Vellum.Brush.Primary}">
                <Button Content="Primary Action" Style="{StaticResource Vellum.Style.Button.Primary}" />
            </controls:VellumCard>
        </Border>
    </Grid>
</controls:VellumWindow>
```

---

## Included Controls & Styles

| Category | Elements |
|---|---|
| **Window & Layout** | `VellumWindow`, `VellumCard`, `VellumStatCard`, `VellumCallout`, `GroupBox`, `Border` |
| **Navigation & Workspace** | `VellumTopMenu`, `VellumTopMenuItem`, `VellumLeftNav`, `VellumNavItem`, `VellumNavSection`, `VellumCommandPalette`, `Menu`, `MenuItem`, `TabControl`, `TabItem` |
| **Buttons** | `Vellum.Style.Button.Primary`, `Vellum.Style.Button.Secondary`, `Vellum.Style.Button.Surface`, `Vellum.Style.Button.Outline`, `Vellum.Style.Button.Ghost`, `Vellum.Style.Button.Success`, `Vellum.Style.Button.Danger`, `Vellum.Style.Button.Icon`, `VellumButtonGroup` |
| **Form Inputs** | `TextBox`, `PasswordBox`, `VellumSearchBox`, `VellumNumericUpDown`, `VellumDatePicker`, `VellumColorPicker`, `ComboBox`, `ComboBoxItem` |
| **Toggles & Selection** | `CheckBox`, `RadioButton`, `VellumToggleSwitch`, `VellumSegmentedControl`, `Slider` |
| **Data & Tables** | `DataGrid`, `DataGridColumnHeader`, `DataGridCell`, `DataGridRow`, `ListView`, `ListBox`, `TreeView`, `VellumProgressBar`, `VellumSparkline` |
| **Developer & Telemetry** | `VellumLogViewer`, `VellumLogEntry`, `VellumLogLevel` |
| **Indicators & Badges** | `VellumBadge` (Primary, Secondary, Success, Warning, Danger, Info, Muted, Outline), `VellumTag`, `VellumStatusIndicator`, `ToolTip`, `ContextMenu`, `Expander` |

---

## AI Agents & Assistant Guidelines

To make building and designing interfaces with Vellum UI fast and token-efficient when using AI coding assistants, pre-configured guideline templates are available in the [`samples/agents/`](samples/agents/) folder.

Copy the appropriate file to your consuming application repository:

| AI Assistant / Tool | Template File | Target Location in Your App |
| :--- | :--- | :--- |
| **JetBrains Junie** | [`samples/agents/junie/guidelines.md`](samples/agents/junie/guidelines.md) | `.junie/guidelines.md` |
| **GitHub Copilot** | [`samples/agents/copilot/copilot-instructions.md`](samples/agents/copilot/copilot-instructions.md) | `.github/copilot-instructions.md` |
| **Cursor** | [`samples/agents/cursor/.cursorrules`](samples/agents/cursor/.cursorrules) or [`samples/agents/cursor/vellum-ui.mdc`](samples/agents/cursor/vellum-ui.mdc) | `.cursorrules` or `.cursor/rules/vellum-ui.mdc` |
| **Claude Code** | [`samples/agents/claude/CLAUDE.md`](samples/agents/claude/CLAUDE.md) | `CLAUDE.md` (root directory) |
| **Generic / Aider / Codex** | [`samples/agents/generic/AGENTS.md`](samples/agents/generic/AGENTS.md) | `AGENTS.md` (root directory) |

---

## Running the Demonstration App

```powershell
dotnet run --project src/VellumUI.Demo/VellumUI.Demo.csproj
```
