/*
 * application dark theme for Bulk Crap Uninstaller.
 * This file is maintained in the VizionG fork.
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Win32;
using BrightIdeasSoftware;
using SimpleTreeMap;
using BulkCrapUninstaller.Properties;

namespace BulkCrapUninstaller.Forms
{
    internal enum ThemeMode
    {
        System,
        Dark,
        Light
    }

    internal static class ApplicationTheme
    {
        internal static Color Window = Color.FromArgb(32, 33, 36);
        internal static Color Surface = Color.FromArgb(39, 42, 46);
        internal static Color Elevated = Color.FromArgb(48, 52, 57);
        internal static Color Border = Color.FromArgb(67, 72, 78);
        internal static Color Text = Color.FromArgb(238, 240, 243);
        internal static Color MutedText = Color.FromArgb(165, 171, 178);
        internal static Color Accent = Color.FromArgb(96, 156, 232);
        internal static Color Selection = Color.FromArgb(54, 83, 119);


        private static bool _isDarkTheme = true;
        private static ThemeMode _themeMode = ThemeMode.System;
        private static bool _systemEventsSubscribed;
        private static readonly List<WeakReference<Form>> ThemedForms = new List<WeakReference<Form>>();
        internal static bool IsDarkTheme => _isDarkTheme;
        internal static event EventHandler ThemeChanged;

        private static void RefreshSystemTheme()
        {
            if (_themeMode == ThemeMode.Dark)
            {
                ApplyDarkPalette();
                return;
            }
            if (_themeMode == ThemeMode.Light)
            {
                ApplyLightPalette();
                return;
            }

            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    var value = key?.GetValue("AppsUseLightTheme");
                    _isDarkTheme = value == null || Convert.ToInt32(value) == 0;
                }
            }
            catch { _isDarkTheme = true; }

            if (_isDarkTheme)
                ApplyDarkPalette();
            else
                ApplyLightPalette();
        }

        private static void ApplyConfiguredThemeMode()
        {
            var configuredMode = Settings.Default.WindowThemeMode;
            _themeMode = Enum.TryParse(configuredMode, true, out ThemeMode mode)
                ? mode
                : ThemeMode.System;
            RefreshSystemTheme();
        }

        private static void ApplyDarkPalette()
        {
            _isDarkTheme = true;
            Window = Color.FromArgb(32, 33, 36);
            Surface = Color.FromArgb(39, 42, 46);
            Elevated = Color.FromArgb(48, 52, 57);
            Border = Color.FromArgb(67, 72, 78);
            Text = Color.FromArgb(238, 240, 243);
            MutedText = Color.FromArgb(165, 171, 178);
            Accent = Color.FromArgb(96, 156, 232);
            Selection = Color.FromArgb(54, 83, 119);
        }

        private static void ApplyLightPalette()
        {
            _isDarkTheme = false;
            Window = Color.FromArgb(248, 249, 250);
            Surface = Color.White;
            Elevated = Color.FromArgb(242, 244, 247);
            Border = Color.FromArgb(218, 222, 227);
            Text = Color.FromArgb(32, 33, 36);
            MutedText = Color.FromArgb(96, 102, 110);
            Accent = Color.FromArgb(0, 103, 192);
            Selection = Color.FromArgb(204, 228, 247);
        }

        internal static void SetThemeMode(ThemeMode mode)
        {
            _themeMode = mode;
            RefreshSystemTheme();
            ThemeChanged?.Invoke(null, EventArgs.Empty);

            for (var i = ThemedForms.Count - 1; i >= 0; i--)
            {
                if (!ThemedForms[i].TryGetTarget(out var form) || form.IsDisposed)
                {
                    ThemedForms.RemoveAt(i);
                    continue;
                }

                try
                {
                    if (form.IsHandleCreated && form.InvokeRequired)
                        form.BeginInvoke(new Action(() => ApplyThemeToForm(form)));
                    else
                        ApplyThemeToForm(form);
                }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
            }
        }

        private static readonly ToolStripRenderer MenuRenderer =
            new ApplicationToolStripRenderer();

        internal static Color GetSemanticColor(Color source)
        {
            if (source.IsEmpty)
                return Surface;
            var sourceWeight = _isDarkTheme ? 0.24 : 0.28;
            var surfaceWeight = 1.0 - sourceWeight;
            return Color.FromArgb(255,
                (int)(source.R * sourceWeight + Surface.R * surfaceWeight),
                (int)(source.G * sourceWeight + Surface.G * surfaceWeight),
                (int)(source.B * sourceWeight + Surface.B * surfaceWeight));
        }

        internal static void Apply(Form form)
        {
            if (form == null)
                return;

            ApplyConfiguredThemeMode();
            SubscribeToSystemThemeChanges();
            TrackForm(form);
            ApplyThemeToForm(form);
        }

        private static void ApplyThemeToForm(Form form)
        {
            if (form == null || form.IsDisposed)
                return;

            form.BackColor = Window;
            form.ForeColor = Text;
            form.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            ToolStripManager.Renderer = MenuRenderer;
            Apply((Control)form);

            if (form is MainWindow)
                ApplyMainWindowChrome(form);

            ApplyDarkTitleBar(form);
            ApplyRoundedWindowCorners(form);
            ApplyAcrylicBackdrop(form);
        }

        private static void ApplyMainWindowChrome(Form form)
        {
            // Keep the existing BCU workflow and controls, but give the main
            // window a more deliberate application toolbar and status-bar rhythm.
            var menu = form.Controls.Find("menuStrip", true);
            foreach (var control in menu)
            {
                if (control is MenuStrip menuStrip)
                {
                    menuStrip.Padding = new Padding(8, 4, 8, 4);
                    menuStrip.GripStyle = ToolStripGripStyle.Hidden;
                }
            }

            var toolbars = form.Controls.Find("toolStrip", true);
            foreach (var control in toolbars)
            {
                if (control is ToolStrip toolbar)
                {
                    toolbar.GripStyle = ToolStripGripStyle.Hidden;
                    toolbar.ImageScalingSize = new Size(20, 20);
                    toolbar.Padding = new Padding(10, 6, 10, 6);

                    foreach (ToolStripItem item in toolbar.Items)
                    {
                        if (item is ToolStripButton button)
                        {
                            button.AutoSize = true;
                            button.Margin = new Padding(3, 2, 3, 2);
                            button.Padding = new Padding(7, 5, 7, 5);
                        }
                        else if (item is ToolStripSeparator separator)
                        {
                            separator.Margin = new Padding(5, 5, 5, 5);
                        }
                    }
                }
            }

            var statusBars = form.Controls.Find("statusStrip1", true);
            foreach (var control in statusBars)
            {
                if (control is StatusStrip statusStrip)
                {
                    statusStrip.SizingGrip = false;
                    statusStrip.Padding = new Padding(8, 3, 8, 3);
                }
            }

            var splitContainers = form.Controls.Find("splitContainer1", true)
                .Concat(form.Controls.Find("splitContainerListAndMap", true));
            foreach (var control in splitContainers)
            {
                if (control is SplitContainer splitContainer)
                {
                    splitContainer.BorderStyle = BorderStyle.None;
                    splitContainer.SplitterWidth = 6;
                    splitContainer.BackColor = Window;
                    splitContainer.Panel1.BackColor = Surface;
                    splitContainer.Panel2.BackColor = Window;
                }
            }

            var advancedFilterControls = form.Controls.Find("advancedFilters1", true);
            foreach (var control in advancedFilterControls)
            {
                control.BackColor = Surface;
                control.ForeColor = Text;
                if (control is Control filterControl)
                    filterControl.Padding = new Padding(4);
            }

            var filterToolbars = form.Controls.Find("toolStripUninstallerList", true);
            foreach (var control in filterToolbars)
            {
                if (control is ToolStrip toolbar)
                {
                    toolbar.GripStyle = ToolStripGripStyle.Hidden;
                    toolbar.ImageScalingSize = new Size(18, 18);
                    toolbar.Padding = new Padding(6, 4, 6, 4);
                    foreach (ToolStripItem item in toolbar.Items)
                    {
                        if (item is ToolStripButton button)
                        {
                            button.AutoSize = true;
                            button.Margin = new Padding(2);
                            button.Padding = new Padding(5, 4, 5, 4);
                        }
                    }
                }
            }

            var filterPanels = form.Controls.Find("settingsSidebarPanel", true);
            foreach (var control in filterPanels)
            {
                control.BackColor = Surface;
                control.Padding = new Padding(8);
            }

            var listPanels = form.Controls.Find("listViewPanel", true);
            foreach (var control in listPanels)
            {
                control.Margin = new Padding(8);
                control.Padding = new Padding(1);
                if (control is Panel panel)
                    panel.BorderStyle = BorderStyle.None;
            }

            var treeMaps = form.Controls.Find("treeMap1", true);
            foreach (var control in treeMaps)
            {
                if (control is TreeMap treeMap)
                {
                    treeMap.BackColor = Surface;
                    treeMap.ForeColor = Text;
                    treeMap.SelectedColor = Selection;
                    treeMap.SliceBorderColor = Border;
                    treeMap.HoverBorderColor = Accent;
                    treeMap.Padding = new Padding(6);
                }
            }

            var listViews = form.Controls.Find("uninstallerObjectListView", true);
            foreach (var control in listViews)
            {
                if (control is ObjectListView listView)
                {
                    listView.RowHeight = 32;
                    listView.CellPadding = new Rectangle(8, 4, 8, 4);
                }
            }
        }

        private static void SubscribeToSystemThemeChanges()
        {
            if (_systemEventsSubscribed)
                return;

            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;
            _systemEventsSubscribed = true;
        }

        private static void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category != UserPreferenceCategory.General && e.Category != UserPreferenceCategory.Color)
                return;

            RefreshSystemTheme();
            for (int i = ThemedForms.Count - 1; i >= 0; i--)
            {
                if (!ThemedForms[i].TryGetTarget(out var form) || form.IsDisposed)
                {
                    ThemedForms.RemoveAt(i);
                    continue;
                }

                try
                {
                    if (form.IsHandleCreated && form.InvokeRequired)
                        form.BeginInvoke(new Action(() => ApplyThemeToForm(form)));
                    else
                        ApplyThemeToForm(form);
                }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
            }
            ThemeChanged?.Invoke(null, EventArgs.Empty);
        }

        private static void TrackForm(Form form)
        {
            for (int i = ThemedForms.Count - 1; i >= 0; i--)
            {
                if (!ThemedForms[i].TryGetTarget(out var existing) || existing.IsDisposed)
                    ThemedForms.RemoveAt(i);
                else if (ReferenceEquals(existing, form))
                    return;
            }
            ThemedForms.Add(new WeakReference<Form>(form));
        }

        internal static void Apply(Control control)
        {
            if (control == null)
                return;

            ApplyToControl(control);
        }

        private static void ApplyToControl(Control control)
        {
            if (control == null)
                return;

            if (control is Form || control is TabPage)
            {
                control.BackColor = Window;
                control.ForeColor = Text;
            }
            else if (control is Panel || control is SplitContainer || control is GroupBox)
            {
                control.BackColor = Surface;
                control.ForeColor = Text;
            }
            else if (control is TextBoxBase || control is ComboBox || control is ListBox)
            {
                control.BackColor = Elevated;
                control.ForeColor = Text;
                if (control is ComboBox comboBox)
                    StyleComboBox(comboBox);
            }
            else if (control is NumericUpDown numericUpDown)
            {
                numericUpDown.BackColor = Elevated;
                numericUpDown.ForeColor = Text;
                numericUpDown.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is DomainUpDown domainUpDown)
            {
                domainUpDown.BackColor = Elevated;
                domainUpDown.ForeColor = Text;
                domainUpDown.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is DateTimePicker dateTimePicker)
            {
                dateTimePicker.CalendarMonthBackground = Elevated;
                dateTimePicker.CalendarForeColor = Text;
                dateTimePicker.CalendarTitleBackColor = Surface;
                dateTimePicker.CalendarTitleForeColor = Text;
                dateTimePicker.CalendarTrailingForeColor = MutedText;
            }
            else if (control is PropertyGrid propertyGrid)
            {
                propertyGrid.ViewBackColor = Surface;
                propertyGrid.ViewForeColor = Text;
                propertyGrid.CategoryForeColor = Text;
                propertyGrid.CategorySplitterColor = Border;
                propertyGrid.LineColor = Border;
                propertyGrid.HelpBackColor = Elevated;
                propertyGrid.HelpForeColor = Text;
                propertyGrid.HelpBorderColor = Border;
                propertyGrid.CommandsBackColor = Surface;
                propertyGrid.CommandsForeColor = Text;
                propertyGrid.CommandsBorderColor = Border;
            }
            else if (control is ObjectListView objectListView)
            {
                objectListView.BackColor = Surface;
                objectListView.ForeColor = Text;
                objectListView.BorderStyle = BorderStyle.None;
                objectListView.HideSelection = false;
                objectListView.FullRowSelect = true;
                objectListView.GridLines = false;
                objectListView.AlternateRowBackColor = _isDarkTheme ? Color.FromArgb(43, 46, 51) : Color.FromArgb(246, 247, 249);
                objectListView.SelectedBackColor = Selection;
                objectListView.UnfocusedSelectedBackColor = _isDarkTheme ? Color.FromArgb(53, 61, 70) : Color.FromArgb(230, 235, 241);
                objectListView.HeaderUsesThemes = false;
                objectListView.OwnerDrawnHeader = true;
                objectListView.UseHotItem = true;
                objectListView.UseTranslucentSelection = false;
                objectListView.CellPadding = new Rectangle(6, 3, 6, 3);
                objectListView.DrawColumnHeader -= DrawColumnHeader;
                objectListView.DrawColumnHeader += DrawColumnHeader;
                if (objectListView.IsHandleCreated && objectListView.Objects != null)
                    objectListView.BuildList(true);
            }
            else if (control is ListView listView)
            {
                listView.BackColor = Surface;
                listView.ForeColor = Text;
                listView.BorderStyle = BorderStyle.FixedSingle;
                listView.HideSelection = false;
            }
            else if (control is TreeView treeView)
            {
                treeView.BackColor = Surface;
                treeView.ForeColor = Text;
                treeView.BorderStyle = BorderStyle.FixedSingle;
                treeView.HideSelection = false;
            }
            else if (control is DataGridView grid)
            {
                grid.BackgroundColor = Surface;
                grid.GridColor = Border;
                grid.BorderStyle = BorderStyle.None;
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Elevated;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Text;
                grid.DefaultCellStyle.BackColor = Surface;
                grid.DefaultCellStyle.ForeColor = Text;
                grid.DefaultCellStyle.SelectionBackColor = Selection;
                grid.DefaultCellStyle.SelectionForeColor = Text;
                grid.AlternatingRowsDefaultCellStyle.BackColor = _isDarkTheme ? Color.FromArgb(43, 46, 51) : Color.FromArgb(246, 247, 249);
                grid.RowHeadersDefaultCellStyle.BackColor = Elevated;
                grid.RowHeadersDefaultCellStyle.ForeColor = Text;
                grid.RowHeadersDefaultCellStyle.SelectionBackColor = Selection;
                grid.RowHeadersDefaultCellStyle.SelectionForeColor = Text;
                grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                grid.RowTemplate.Height = 32;
                grid.ColumnHeadersHeight = 34;
                grid.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
                grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            }
            else if (control is Button button)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.UseVisualStyleBackColor = false;
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = Border;
                button.FlatAppearance.MouseOverBackColor = _isDarkTheme ? Color.FromArgb(58, 64, 71) : Color.FromArgb(230, 235, 241);
                button.FlatAppearance.MouseDownBackColor = Selection;
                button.BackColor = Elevated;
                button.ForeColor = Text;
            }
            else if (control is LinkLabel linkLabel)
            {
                linkLabel.ForeColor = Text;
                linkLabel.BackColor = Color.Transparent;
                linkLabel.LinkColor = Accent;
                linkLabel.ActiveLinkColor = Accent;
                linkLabel.VisitedLinkColor = MutedText;
            }
            else if (control is CheckBox checkBox)
            {
                checkBox.ForeColor = Text;
                checkBox.FlatStyle = FlatStyle.Flat;
                checkBox.UseVisualStyleBackColor = false;
                checkBox.FlatAppearance.BorderColor = Border;
                // Use an opaque parent-matching surface to suppress WinForms' native
                // hover/pressed wash over both the checkbox glyph and its label.
                var checkboxSurface = checkBox.Parent == null ? Surface : checkBox.Parent.BackColor;
                if (checkboxSurface == Color.Transparent || checkboxSurface == Color.Empty)
                    checkboxSurface = Surface;
                checkBox.BackColor = checkboxSurface;
                checkBox.FlatAppearance.MouseOverBackColor = checkboxSurface;
                checkBox.FlatAppearance.MouseDownBackColor = checkboxSurface;
                checkBox.Padding = new Padding(2, 1, 2, 1);
                // The native themed checkbox paints a square hover highlight; the custom
                // rounded glyph already handles its own hover state, so leave it unthemed.
                RoundedCheckBoxAdornment.Attach(checkBox);
            }
            else if (control is RadioButton radioButton)
            {
                radioButton.ForeColor = Text;
                radioButton.BackColor = Color.Transparent;
                radioButton.FlatStyle = FlatStyle.Flat;
                radioButton.Padding = new Padding(2, 1, 2, 1);
                ApplyDarkNativeControlTheme(radioButton);
            }
            else if (control is Label)
            {
                control.ForeColor = Text;
                control.BackColor = Color.Transparent;
            }
            else if (control is TabControl tabControl)
            {
                tabControl.BackColor = Surface;
                tabControl.ForeColor = Text;
                tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
                tabControl.DrawItem -= DrawDarkTab;
                tabControl.DrawItem += DrawDarkTab;
            }
            else
            {
                control.ForeColor = Text;
                if (control.BackColor == SystemColors.Control)
                    control.BackColor = Surface;
            }

            if (control is ToolStrip toolStrip)
                ApplyToToolStrip(toolStrip);

            ApplyDarkScrollBarTheme(control);

            foreach (Control child in control.Controls)
                ApplyToControl(child);

            if (control.ContextMenuStrip != null)
                ApplyToToolStrip(control.ContextMenuStrip);
        }


        private static void DrawDarkTab(object sender, DrawItemEventArgs e)
        {
            var tabs = sender as TabControl;
            if (tabs == null || e.Index < 0 || e.Index >= tabs.TabPages.Count)
                return;

            var selected = e.Index == tabs.SelectedIndex;
            var bounds = tabs.GetTabRect(e.Index);
            var backgroundColor = selected ? Elevated : Surface;

            using (var background = new SolidBrush(backgroundColor))
                e.Graphics.FillRectangle(background, bounds);

            using (var border = new Pen(Border))
                e.Graphics.DrawRectangle(border, bounds);

            var textColor = selected ? Text : MutedText;
            var textBounds = Rectangle.Inflate(bounds, -6, -2);
            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, tabs.Font,
                textBounds, textColor, TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);
        }

        private static void DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (var background = new SolidBrush(Elevated))
                e.Graphics.FillRectangle(background, e.Bounds);

            using (var separator = new Pen(Border))
                e.Graphics.DrawLine(separator, e.Bounds.Left, e.Bounds.Bottom - 1,
                    e.Bounds.Right - 1, e.Bounds.Bottom - 1);

            var textBounds = Rectangle.Inflate(e.Bounds, -9, 0);
            using (var font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point))
                TextRenderer.DrawText(e.Graphics, e.Header.Text, font, textBounds, Text,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                    TextFormatFlags.Left | TextFormatFlags.NoPrefix);
            e.DrawDefault = false;
        }

        private static void ApplyToToolStrip(ToolStrip strip)
        {
            if (strip == null)
                return;

            // Use the same custom renderer on every strip. ManagerRenderMode can
            // silently replace a per-strip renderer with the framework renderer,
            // which causes native square selection fills to appear over our Fluent
            // rounded hover backgrounds.
            strip.Renderer = MenuRenderer;
            strip.ForeColor = Text;
            strip.GripStyle = ToolStripGripStyle.Hidden;
            strip.ShowItemToolTips = true;

            bool isMenuBar = strip is MenuStrip;
            bool isPopup = strip is ToolStripDropDown;
            strip.BackColor = isPopup ? Elevated : (isMenuBar ? Window : Surface);

            if (isMenuBar)
            {
                strip.Padding = new Padding(10, 4, 10, 4);
                strip.Margin = Padding.Empty;
                strip.CanOverflow = false;
                strip.AutoSize = true;
                strip.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
                strip.ImageScalingSize = new Size(18, 18);
            }
            else if (isPopup)
            {
                strip.Padding = new Padding(2, 2, 2, 2);
                strip.Margin = Padding.Empty;
                strip.AutoSize = true;
                strip.LayoutStyle = ToolStripLayoutStyle.VerticalStackWithOverflow;
                if (strip is ToolStripDropDown popup)
                    popup.DropShadowEnabled = true;

                if (strip is ToolStripDropDownMenu dropDownMenu)
                {
                    // Community Edition populates some menu images after the form is themed.
                    // Keep the image column visible even when the first pass sees
                    // no images, otherwise later-loaded icons are clipped away.
                    dropDownMenu.ShowImageMargin = dropDownMenu.Items
                        .Cast<ToolStripItem>().Any(menuItem => menuItem.Image != null);
                    dropDownMenu.ShowCheckMargin = dropDownMenu.Items
                        .OfType<ToolStripMenuItem>()
                        .Any(menuItem => menuItem.CheckOnClick || menuItem.Checked ||
                            menuItem.CheckState != CheckState.Unchecked);
                    dropDownMenu.ImageScalingSize = new Size(14, 14);
                }

                strip.HandleCreated -= DropDown_HandleCreated;
                strip.HandleCreated += DropDown_HandleCreated;
                if (strip.IsHandleCreated)
                    ApplyRoundedDropDownCorners(strip);
            }
            else
            {
                strip.Padding = new Padding(10, 5, 10, 5);
                strip.Margin = Padding.Empty;
                strip.ImageScalingSize = new Size(20, 20);
            }

            foreach (ToolStripItem item in strip.Items)
            {
                item.ForeColor = Text;
                item.BackColor = strip.BackColor;
                item.Padding = Padding.Empty;
                item.ImageScaling = ToolStripItemImageScaling.SizeToFit;

                if (item is ToolStripMenuItem menuItem)
                {
                    bool isTopLevel = isMenuBar;
                    menuItem.BackColor = isPopup ? Elevated : Window;
                    menuItem.Padding = isTopLevel
                        ? new Padding(12, 6, 12, 6)
                        : new Padding(8, 4, 10, 4);
                    menuItem.Margin = isTopLevel
                        ? new Padding(2, 1, 2, 1)
                        : new Padding(1, 0, 1, 0);
                    menuItem.AutoSize = true;
                    menuItem.Font = new Font("Segoe UI", isTopLevel ? 9.25F : 9F,
                        isTopLevel ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
                    menuItem.ShortcutKeyDisplayString = menuItem.ShortcutKeyDisplayString ?? string.Empty;
                    menuItem.DropDownDirection = ToolStripDropDownDirection.Default;
                }
                else if (item is ToolStripButton button)
                {
                    button.BackColor = Surface;
                    button.Margin = new Padding(3, 2, 3, 2);
                    button.Padding = new Padding(8, 6, 8, 6);
                    button.AutoSize = true;
                }
                else if (item is ToolStripLabel label)
                {
                    label.BackColor = Surface;
                    label.ForeColor = MutedText;
                    label.Margin = new Padding(5, 2, 5, 2);
                }
                else if (item is ToolStripSeparator separator)
                {
                    separator.BackColor = strip.BackColor;
                    separator.Margin = isPopup
                        ? new Padding(4, 2, 4, 2)
                        : new Padding(4, 2, 4, 2);
                    separator.Padding = Padding.Empty;
                }

                if (item is ToolStripDropDownItem dropDown && dropDown.DropDown is ToolStrip dropDownStrip)
                {
                    dropDown.DropDownOpening -= MenuItem_DropDownOpening;
                    dropDown.DropDownOpening += MenuItem_DropDownOpening;
                    ApplyToToolStrip(dropDownStrip);
                }
            }
        }

        private static void DropDown_HandleCreated(object sender, EventArgs e)
        {
            if (sender is ToolStrip dropDown && !dropDown.IsDisposed)
            {
                dropDown.SizeChanged -= DropDown_SizeChanged;
                dropDown.SizeChanged += DropDown_SizeChanged;
                ApplyRoundedDropDownCorners(dropDown);
            }
        }

        private static void DropDown_SizeChanged(object sender, EventArgs e)
        {
            if (sender is ToolStrip dropDown && !dropDown.IsDisposed)
                ApplyRoundedDropDownCorners(dropDown);
        }

        private static void MenuItem_DropDownOpening(object sender, EventArgs e)
        {
            if (sender is ToolStripDropDownItem menuItem && menuItem.DropDown is ToolStrip dropDown)
                ApplyToToolStrip(dropDown);
        }

        private static void ApplyRoundedDropDownCorners(ToolStrip dropDown)
        {
            try
            {
                // DWMWA_WINDOW_CORNER_PREFERENCE is supported starting with
                // supported desktop versions. WinForms owns the popup HWND, so
                // apply the preference after its handle has been created.
                if (Environment.OSVersion.Version.Build < 22000 || !dropDown.IsHandleCreated)
                    return;

                int preference = 2; // DWMWCP_ROUND
                DwmSetWindowAttribute(dropDown.Handle, 33, ref preference, sizeof(int));

                // ToolStripDropDown can retain a rectangular WinForms window
                // region even when DWM accepts the hint. Clip the popup itself
                // to rounded geometry so every nested menu visibly gets corners.
                ApplyManagedRoundedRegion(dropDown);
            }
            catch (ExternalException) { }
            catch (EntryPointNotFoundException) { }
            catch (DllNotFoundException) { }
        }

        private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void ApplyManagedRoundedRegion(ToolStrip dropDown)
        {
            if (dropDown == null || dropDown.IsDisposed || dropDown.Width < 4 || dropDown.Height < 4)
                return;

            using (var path = CreateRoundedPath(
                new Rectangle(0, 0, dropDown.Width, dropDown.Height), 8))
            {
                // Control.Region retains the Region instance; do not dispose it
                // immediately after assignment. Dispose the previous region instead.
                var region = new Region(path);
                var previousRegion = dropDown.Region;
                dropDown.Region = region;
                if (previousRegion != null)
                    previousRegion.Dispose();
            }
        }

        private static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.DrawMode = DrawMode.OwnerDrawFixed;
            comboBox.ItemHeight = Math.Max(20, comboBox.Font.Height + 7);
            comboBox.IntegralHeight = false;
            comboBox.DrawItem -= DrawModernComboBoxItem;
            comboBox.DrawItem += DrawModernComboBoxItem;
            comboBox.Padding = new Padding(6, 2, 6, 2);
            ApplyDarkNativeControlTheme(comboBox);
        }

        private static void DrawModernComboBoxItem(object sender, DrawItemEventArgs e)
        {
            var comboBox = sender as ComboBox;
            if (comboBox == null || e.Index < 0)
                return;

            var selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var background = selected ? Selection : Elevated;
            using (var brush = new SolidBrush(background))
                e.Graphics.FillRectangle(brush, e.Bounds);

            var text = comboBox.GetItemText(comboBox.Items[e.Index]);
            var textBounds = Rectangle.Inflate(e.Bounds, -8, 0);
            TextRenderer.DrawText(e.Graphics, text, comboBox.Font, textBounds, Text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                TextFormatFlags.Left | TextFormatFlags.NoPrefix);
            e.DrawFocusRectangle();
        }

        private static void ApplyDarkNativeControlTheme(Control control)
        {
            control.HandleCreated -= NativeControl_HandleCreated;
            control.HandleCreated += NativeControl_HandleCreated;
            if (control.IsHandleCreated)
                SetWindowTheme(control.Handle, _isDarkTheme ? "DarkMode_Explorer" : "Explorer", null);
        }

        private static void NativeControl_HandleCreated(object sender, EventArgs e)
        {
            var control = sender as Control;
            if (control == null || control.IsDisposed)
                return;
            try
            {
                SetWindowTheme(control.Handle, _isDarkTheme ? "DarkMode_Explorer" : "Explorer", null);
            }
            catch (SystemException) { }
        }

        private static void ApplyRoundedWindowCorners(Form form)
        {
            try
            {
                // DWMWA_WINDOW_CORNER_PREFERENCE: 2 = round, 3 = round small.
                int preference = 2;
                DwmSetWindowAttribute(form.Handle, 33, ref preference, sizeof(int));
            }
            catch (ExternalException) { }
        }

        private static void ApplyDarkScrollBarTheme(Control control)
        {
            if (!(control is ListView || control is TreeView || control is TextBoxBase ||
                  control is DataGridView || control is SplitContainer || control is Panel ||
                  control is FlowLayoutPanel || control is TableLayoutPanel))
                return;

            control.HandleCreated -= ScrollableControl_HandleCreated;
            control.HandleCreated += ScrollableControl_HandleCreated;

            if (control.IsHandleCreated)
                SetWindowTheme(control.Handle, _isDarkTheme ? "DarkMode_Explorer" : "Explorer", null);
        }

        private static void ScrollableControl_HandleCreated(object sender, EventArgs e)
        {
            if (!(sender is Control control) || control.IsDisposed)
                return;

            try
            {
                SetWindowTheme(control.Handle, _isDarkTheme ? "DarkMode_Explorer" : "Explorer", null);
            }
            catch (SystemException) { }
        }

        private static void ApplyDarkTitleBar(Form form)
        {
            try
            {
                int dark = _isDarkTheme ? 1 : 0;
                DwmSetWindowAttribute(form.Handle, 20, ref dark, sizeof(int));
                DwmSetWindowAttribute(form.Handle, 19, ref dark, sizeof(int));
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
            catch (ExternalException) { }
        }


        // Acrylic can add noticeable composition overhead on Windows 10.
        // Keep Windows 10 on the solid Fluent palette for smoother window dragging.
        // Retain Acrylic where supported by the desktop compositor.
        private static void ApplyAcrylicBackdrop(Form form)
        {
            var osVersion = Environment.OSVersion.Version;
            if (osVersion.Major < 10 || (osVersion.Major == 10 && osVersion.Build < 22000))
                return;

            try
            {
                var policy = new AccentPolicy
                {
                    AccentState = 4,
                    AccentFlags = 2,
                    GradientColor = _isDarkTheme ? unchecked((int)0xCC202124) : unchecked((int)0xCCF8F9FA)
                };
                int size = Marshal.SizeOf(typeof(AccentPolicy));
                IntPtr memory = Marshal.AllocHGlobal(size);
                try
                {
                    Marshal.StructureToPtr(policy, memory, false);
                    var data = new WindowCompositionAttributeData
                    {
                        Attribute = 19,
                        Data = memory,
                        SizeOfData = size
                    };
                    SetWindowCompositionAttribute(form.Handle, ref data);
                }
                finally
                {
                    Marshal.FreeHGlobal(memory);
                }
            }
            catch (EntryPointNotFoundException) { }
            catch (DllNotFoundException) { }
            catch (ExternalException) { }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct AccentPolicy
        {
            public int AccentState;
            public int AccentFlags;
            public int GradientColor;
            public int AnimationId;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WindowCompositionAttributeData
        {
            public int Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int SetWindowCompositionAttribute(
            IntPtr hwnd, ref WindowCompositionAttributeData data);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd, int attribute, ref int attributeValue, int attributeSize);

        /// <summary>
        /// Replaces the legacy square WinForms checkbox glyph after native painting.
        /// Keeping the native control preserves accessibility, keyboard input and binding.
        /// </summary>
        private sealed class RoundedCheckBoxAdornment : NativeWindow
        {
            private const int WmPaint = 0x000F;
            private const int WmEnable = 0x000A;
            private static readonly ConditionalWeakTable<CheckBox, RoundedCheckBoxAdornment> Instances =
                new ConditionalWeakTable<CheckBox, RoundedCheckBoxAdornment>();

            private readonly CheckBox _checkBox;

            private RoundedCheckBoxAdornment(CheckBox checkBox)
            {
                _checkBox = checkBox;
                checkBox.HandleCreated += CheckBox_HandleCreated;
                checkBox.HandleDestroyed += CheckBox_HandleDestroyed;
                checkBox.CheckedChanged += CheckBox_StateChanged;
                checkBox.EnabledChanged += CheckBox_StateChanged;
                if (checkBox.IsHandleCreated)
                    AttachHandle();
            }

            internal static void Attach(CheckBox checkBox)
            {
                if (checkBox != null && !Instances.TryGetValue(checkBox, out _))
                    Instances.Add(checkBox, new RoundedCheckBoxAdornment(checkBox));
            }

            private void CheckBox_HandleCreated(object sender, EventArgs e)
            {
                if (_checkBox.IsHandleCreated)
                    AttachHandle();
            }

            private void AttachHandle()
            {
                AssignHandle(_checkBox.Handle);
                // Explicitly disable the Windows themed checkbox renderer. Otherwise
                // comctl32 paints its square hot-state before our rounded glyph is drawn.
                try
                {
                    SetWindowTheme(Handle, string.Empty, string.Empty);
                }
                catch (SystemException) { }
            }

            private void CheckBox_HandleDestroyed(object sender, EventArgs e)
            {
                if (Handle != IntPtr.Zero)
                    ReleaseHandle();
            }

            private void CheckBox_StateChanged(object sender, EventArgs e)
            {
                _checkBox.Invalidate();
            }

            protected override void WndProc(ref Message message)
            {
                // Let WinForms process every mouse and keyboard message so clicking,
                // dragging, accessibility and tooltips continue to work. We replace the
                // complete paint pass below, preventing its native hover fill from
                // appearing behind either the checkbox glyph or its caption.
                base.WndProc(ref message);
                if (message.Msg == WmPaint && !_checkBox.IsDisposed)
                    DrawCheckBox();
                else if (message.Msg == WmEnable)
                    _checkBox.Invalidate();
            }

            private void DrawCheckBox()
            {
                if (Handle == IntPtr.Zero || _checkBox.Width < 16 || _checkBox.Height < 14)
                    return;

                using (var graphics = Graphics.FromHwnd(Handle))
                {
                    var oldMode = graphics.SmoothingMode;
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    try
                    {
                        var background = _checkBox.BackColor;
                        using (var clear = new SolidBrush(background))
                            graphics.FillRectangle(clear, _checkBox.ClientRectangle);

                        const int size = 14;
                        bool rtl = _checkBox.RightToLeft == RightToLeft.Yes;
                        int x = rtl ? _checkBox.Width - size - 3 : 3;
                        int y = Math.Max(0, (_checkBox.Height - size) / 2);
                        var bounds = new Rectangle(x, y, size, size);
                        bool isChecked = _checkBox.Checked;
                        bool enabled = _checkBox.Enabled;
                        var fill = isChecked ? (enabled ? Accent : MutedText) : background;
                        var outline = isChecked ? Accent : (enabled ? Border : MutedText);

                        using (var path = RoundedPath(bounds, 4))
                        using (var brush = new SolidBrush(fill))
                        using (var pen = new Pen(outline, 1.2f))
                        {
                            graphics.FillPath(brush, path);
                            graphics.DrawPath(pen, path);
                        }

                        if (isChecked)
                        {
                            using (var pen = new Pen(Color.White, 1.8f))
                            {
                                pen.StartCap = LineCap.Round;
                                pen.EndCap = LineCap.Round;
                                graphics.DrawLines(pen, new[]
                                {
                                    new Point(x + 3, y + 7),
                                    new Point(x + 6, y + 10),
                                    new Point(x + 11, y + 4)
                                });
                            }
                        }

                        int textLeft = rtl ? 2 : x + size + 6;
                        int textRight = rtl ? x - 6 : _checkBox.Width - 2;
                        var textBounds = Rectangle.FromLTRB(textLeft, 0,
                            Math.Max(textLeft, textRight), _checkBox.Height);
                        var textFlags = TextFormatFlags.WordBreak |
                            TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter;
                        textFlags |= rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft
                            : TextFormatFlags.Left;
                        TextRenderer.DrawText(graphics, _checkBox.Text, _checkBox.Font,
                            textBounds, enabled ? _checkBox.ForeColor : MutedText, textFlags);

                        if (_checkBox.Focused && textBounds.Width > 0)
                            ControlPaint.DrawFocusRectangle(graphics, textBounds,
                                enabled ? _checkBox.ForeColor : MutedText, background);
                    }
                    finally
                    {
                        graphics.SmoothingMode = oldMode;
                    }
                }
            }

            private static GraphicsPath RoundedPath(Rectangle bounds, int radius)
            {
                var path = new GraphicsPath();
                int diameter = radius * 2;
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                return path;
            }
        }

        private sealed class ApplicationToolStripRenderer : ToolStripProfessionalRenderer
        {
            public ApplicationToolStripRenderer() : base(new DarkColorTable())
            {
                RoundedEdges = false;
            }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                var strip = e.ToolStrip;
                if (strip is ToolStripDropDown)
                {
                    // Paint the popup surface with the same rounded geometry requested
                    // from DWM. This also provides a clean fallback on Windows 10.
                    var bounds = new Rectangle(0, 0, Math.Max(1, strip.Width - 1),
                        Math.Max(1, strip.Height - 1));
                    DrawRoundedFill(e.Graphics, bounds, 8, Elevated);
                    return;
                }

                var background = strip is MenuStrip ? Window : Surface;
                using (var brush = new SolidBrush(background))
                    e.Graphics.FillRectangle(brush, e.AffectedBounds);

                if (strip is MenuStrip)
                {
                    using (var pen = new Pen(Border))
                        e.Graphics.DrawLine(pen, 0, strip.Height - 1, strip.Width, strip.Height - 1);
                }
                else if (strip is ToolStrip)
                {
                    using (var pen = new Pen(Border))
                        e.Graphics.DrawLine(pen, 0, 0, strip.Width, 0);
                }
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                if (e.ToolStrip is ToolStripDropDown)
                {
                    // Keep the popup outline rounded to match the DWM frame.
                    var bounds = new Rectangle(0, 0, Math.Max(1, e.ToolStrip.Width - 1),
                        Math.Max(1, e.ToolStrip.Height - 1));
                    var oldMode = e.Graphics.SmoothingMode;
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    try
                    {
                        using (var path = CreateRoundedPath(bounds, 8))
                        using (var pen = new Pen(Border))
                            e.Graphics.DrawPath(pen, path);
                    }
                    finally
                    {
                        e.Graphics.SmoothingMode = oldMode;
                    }
                }
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (e.Item == null || !e.Item.Enabled)
                    return;

                // Let ToolStripProfessionalRenderer handle its own item state.
                // Its internal hot-track state is more reliable across BCU's
                // nested menus, keyboard navigation and WinForms versions.
                // DarkColorTable supplies the visible Fluent hover/pressed colors.
                base.OnRenderMenuItemBackground(e);
            }

            protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
            {
                RenderInteractiveItemBackground(e);
            }

            protected override void OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs e)
            {
                RenderInteractiveItemBackground(e);
            }

            private static void RenderInteractiveItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (e.Item == null || !e.Item.Enabled)
                    return;

                if (e.Item.Selected || e.Item.Pressed ||
                    (e.Item is ToolStripButton button && button.Checked))
                {
                    var bounds = Rectangle.Inflate(e.Item.Bounds, -1, -1);
                    DrawRoundedFill(e.Graphics, bounds, Math.Min(6, bounds.Height / 2),
                        e.Item.Pressed ? Selection : HoverSurface);
                }
            }

            protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
            {
                if (e.Image == null)
                    return;

                if (!_isDarkTheme)
                {
                    base.OnRenderItemImage(e);
                    return;
                }

                // Recolour monochrome black glyphs for dark surfaces while preserving
                // transparency and leaving genuinely coloured artwork untouched.
                using (var source = new Bitmap(e.Image))
                using (var tinted = new Bitmap(source.Width, source.Height,
                    System.Drawing.Imaging.PixelFormat.Format32bppArgb))
                {
                    bool monochrome = true;
                    for (int y = 0; y < source.Height && monochrome; y++)
                    {
                        for (int x = 0; x < source.Width; x++)
                        {
                            var pixel = source.GetPixel(x, y);
                            if (pixel.A > 24 && Math.Max(pixel.R, Math.Max(pixel.G, pixel.B)) -
                                Math.Min(pixel.R, Math.Min(pixel.G, pixel.B)) > 28)
                            {
                                monochrome = false;
                                break;
                            }
                        }
                    }

                    if (!monochrome)
                    {
                        base.OnRenderItemImage(e);
                        return;
                    }

                    for (int y = 0; y < source.Height; y++)
                    for (int x = 0; x < source.Width; x++)
                    {
                        var pixel = source.GetPixel(x, y);
                        int luminance = (pixel.R * 30 + pixel.G * 59 + pixel.B * 11) / 100;
                        int alpha = pixel.A * (255 - luminance) / 255;
                        tinted.SetPixel(x, y, Color.FromArgb(alpha, 255, 255, 255));
                    }

                    e.Graphics.DrawImage(tinted, e.ImageRectangle);
                }
            }

            protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
            {
                using (var brush = new SolidBrush(Elevated))
                    e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                var color = e.Item.Enabled ? MutedText : DisabledText;
                var bounds = e.ArrowRectangle;
                using (var pen = new Pen(color, 1.7f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    int centerY = bounds.Top + bounds.Height / 2;
                    int centerX = bounds.Left + bounds.Width / 2;
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawLines(pen, new[]
                    {
                        new Point(centerX - 2, centerY - 4),
                        new Point(centerX + 2, centerY),
                        new Point(centerX - 2, centerY + 4)
                    });
                }
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                e.TextColor = !e.Item.Enabled ? DisabledText : Text;
                base.OnRenderItemText(e);
            }

            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
            {
                var bounds = e.ImageRectangle;
                if (bounds.Width < 8 || bounds.Height < 8)
                    return;

                int side = Math.Min(16, Math.Min(bounds.Width - 4, bounds.Height - 4));
                var box = new Rectangle(bounds.Left + (bounds.Width - side) / 2,
                    bounds.Top + (bounds.Height - side) / 2, side, side);
                DrawRoundedFill(e.Graphics, box, 4, Accent);
                using (var pen = new Pen(Color.White, 1.8f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawLines(pen, new[]
                    {
                        new Point(box.Left + 3, box.Top + side / 2),
                        new Point(box.Left + side / 2 - 1, box.Bottom - 4),
                        new Point(box.Right - 3, box.Top + 4)
                    });
                }
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                var bounds = e.Item.Bounds;
                using (var pen = new Pen(Border))
                {
                    if (e.Vertical)
                    {
                        int x = bounds.Left + bounds.Width / 2;
                        e.Graphics.DrawLine(pen, x, bounds.Top + 5, x, bounds.Bottom - 5);
                    }
                    else
                    {
                        int y = bounds.Top + bounds.Height / 2;
                        e.Graphics.DrawLine(pen, bounds.Left + 12, y, bounds.Right - 12, y);
                    }
                }
            }

            private static void DrawRoundedPanel(Graphics graphics, Rectangle bounds, int radius,
                Color fill, Color outline)
            {
                var oldMode = graphics.SmoothingMode;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                try
                {
                    using (var path = CreateRoundedPath(bounds, radius))
                    using (var brush = new SolidBrush(fill))
                    using (var pen = new Pen(outline))
                    {
                        graphics.FillPath(brush, path);
                        graphics.DrawPath(pen, path);
                    }
                }
                finally
                {
                    graphics.SmoothingMode = oldMode;
                }
            }

            private static void DrawRoundedFill(Graphics graphics, Rectangle bounds, int radius, Color fill)
            {
                if (bounds.Width < 2 || bounds.Height < 2)
                    return;

                var oldMode = graphics.SmoothingMode;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                try
                {
                    using (var path = CreateRoundedPath(bounds, radius))
                    using (var brush = new SolidBrush(fill))
                        graphics.FillPath(brush, path);
                }
                finally
                {
                    graphics.SmoothingMode = oldMode;
                }
            }

            private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
            {
                var path = new GraphicsPath();
                int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                return path;
            }
        }

        private static Color HoverSurface => _isDarkTheme
            ? Color.FromArgb(61, 66, 73)
            : Color.FromArgb(232, 239, 247);

        private static Color DisabledText => _isDarkTheme
            ? Color.FromArgb(112, 118, 126)
            : Color.FromArgb(160, 165, 171);

        private sealed class DarkColorTable : ProfessionalColorTable
        {
            public override Color ButtonSelectedHighlight => HoverSurface;
            public override Color ButtonSelectedHighlightBorder => Border;
            public override Color ButtonPressedHighlight => Selection;
            public override Color ButtonPressedHighlightBorder => Border;
            public override Color ButtonCheckedHighlight => Selection;
            public override Color ButtonCheckedHighlightBorder => Border;
            public override Color ButtonPressedBorder => Border;
            public override Color ButtonSelectedBorder => Border;
            public override Color GripDark => Border;
            public override Color GripLight => Surface;
            public override Color OverflowButtonGradientBegin => Elevated;
            public override Color OverflowButtonGradientMiddle => Elevated;
            public override Color OverflowButtonGradientEnd => Elevated;
            public override Color ToolStripPanelGradientBegin => Surface;
            public override Color ToolStripPanelGradientEnd => Surface;
            public override Color ToolStripDropDownBackground => Elevated;
            public override Color ImageMarginGradientBegin => Elevated;
            public override Color ImageMarginGradientMiddle => Elevated;
            public override Color ImageMarginGradientEnd => Elevated;
            public override Color MenuBorder => Border;
            public override Color MenuItemBorder => Border;
            public override Color MenuItemSelected => HoverSurface;
            public override Color MenuItemSelectedGradientBegin => HoverSurface;
            public override Color MenuItemSelectedGradientEnd => HoverSurface;
            public override Color MenuItemPressedGradientBegin => Selection;
            public override Color MenuItemPressedGradientMiddle => Selection;
            public override Color MenuItemPressedGradientEnd => Selection;
            public override Color SeparatorDark => Border;
            public override Color SeparatorLight => Border;
            public override Color ToolStripBorder => Border;
            public override Color ToolStripGradientBegin => Surface;
            public override Color ToolStripGradientMiddle => Surface;
            public override Color ToolStripGradientEnd => Surface;
            public override Color StatusStripGradientBegin => Surface;
            public override Color StatusStripGradientEnd => Surface;
        }
    }
}