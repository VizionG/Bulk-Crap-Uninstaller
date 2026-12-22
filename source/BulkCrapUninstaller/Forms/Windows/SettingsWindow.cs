/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using BulkCrapUninstaller.Functions;
using BulkCrapUninstaller.Properties;
using Klocman;
using Klocman.Binding.Settings;
using Klocman.Forms.Tools;
using Klocman.Localising;

namespace BulkCrapUninstaller.Forms
{
    public partial class SettingsWindow : Form
    {
        private sealed class BorderlessSettingsTabControl : TabControl
        {
            protected override CreateParams CreateParams
            {
                get
                {
                    var createParams = base.CreateParams;
                    createParams.ExStyle &= ~(0x00000200 | 0x00000100 | 0x00000001 | 0x00000002);
                    createParams.Style &= ~(0x00800000 | 0x00400000 | 0x00040000);
                    return createParams;
                }
            }

            protected override void WndProc(ref Message m)
            {
                // TCM_ADJUSTRECT: use the full client area for the page (hides native border and tabs)
                if (m.Msg == 0x1328 && !DesignMode)
                {
                    m.Result = (IntPtr)1;
                    return;
                }
                base.WndProc(ref m);
            }
        }

        private sealed class BorderlessSettingsPanel : Panel
        {
        }

        private sealed class ThemeMenuPopup : Form
        {
            [DllImport("dwmapi.dll")]
            private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

            public ThemeMenuPopup(Action<string> onSelected)
            {
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                BackColor = ApplicationTheme.Elevated;
                ForeColor = ApplicationTheme.Text;
                Width = 150;
                Height = 78;
                Padding = Padding.Empty;

                foreach (var mode in new[] { "System", "Dark", "Light" })
                {
                    var button = new Button
                    {
                        Text = mode,
                        Dock = DockStyle.Top,
                        Height = 26,
                        FlatStyle = FlatStyle.Flat,
                        BackColor = ApplicationTheme.Elevated,
                        ForeColor = ApplicationTheme.Text,
                        TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                        Padding = new Padding(8, 0, 0, 0),
                        UseVisualStyleBackColor = false
                    };
                    button.FlatAppearance.BorderSize = 0;
                    button.Click += (sender, args) =>
                    {
                        onSelected(mode);
                        Close();
                    };
                    Controls.Add(button);
                }

                HandleCreated += (sender, args) =>
                {
                    try
                    {
                        var preference = 1;
                        DwmSetWindowAttribute(Handle, 33, ref preference, sizeof(int));
                    }
                    catch (DllNotFoundException) { }
                };
                Deactivate += (sender, args) => Close();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                using (var pen = new Pen(ApplicationTheme.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }
        }

        private readonly SettingBinder<Settings> _settings = Settings.Default.SettingBinder;
        private bool _restartNeeded;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int OpenedTab
        {
            get { return tabControl.SelectedIndex; }
            set { tabControl.SelectedIndex = value; }
        }

        public SettingsWindow()
        {
            InitializeComponent();
            ApplicationTheme.ThemeChanged += SettingsThemeChanged;
            Disposed += (sender, args) => ApplicationTheme.ThemeChanged -= SettingsThemeChanged;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode)
                return;

            Icon = Resources.Icon_Logo;
            ApplyStoredThemeMode();
            ApplicationTheme.Apply(this);
            BuildSettingsShell();
            BindSettings();
            _restartNeeded = false;
        }

        private void BuildSettingsShell()
        {
            Text = "Bulk Crap Uninstaller Settings";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimumSize = new System.Drawing.Size(760, 560);
            BackColor = ApplicationTheme.Window;
            ForeColor = ApplicationTheme.Text;

            var oldTab = tabControl;
            Controls.Remove(oldTab);
            Controls.Remove(panel4);

            var shell = new TableLayoutPanel
            {
                Name = "settingsShell",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = ApplicationTheme.Window,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var navigation = new Panel
            {
                Name = "settingsNavigation",
                Dock = DockStyle.Fill,
                BackColor = ApplicationTheme.Surface,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            var title = new Label
            {
                Text = "SETTINGS",
                Dock = DockStyle.Top,
                Height = 54,
                TextAlign = System.Drawing.ContentAlignment.BottomLeft,
                Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold),
                Padding = new Padding(14, 0, 8, 10)
            };
            var navButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(8, 12, 8, 8),
                BackColor = ApplicationTheme.Surface
            };
            navigation.Controls.Add(navButtons);
            navigation.Controls.Add(title);

            var content = new TableLayoutPanel
            {
                Name = "settingsContent",
                Dock = DockStyle.Fill,
                Padding = Padding.Empty,
                BackColor = ApplicationTheme.Window,
                Margin = Padding.Empty,
                ColumnCount = 1,
                RowCount = 3
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            var themeHeader = new Panel
            {
                Name = "settingsThemeHeader",
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(18, 8, 18, 8),
                BackColor = ApplicationTheme.Window
            };
            var themeLabel = new Label
            {
                Text = "Theme",
                Dock = DockStyle.Left,
                Width = 58,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            };
            var themeSelector = new Panel
            {
                Name = "settingsThemeSelector",
                Dock = DockStyle.Left,
                Width = 150,
                Height = 30,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(1),
                BackColor = ApplicationTheme.Border
            };
            var themeValue = new Label
            {
                Name = "settingsThemeSelectorValue",
                Dock = DockStyle.Fill,
                Text = NormalizeThemeMode(Settings.Default.WindowThemeMode),
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new Padding(7, 0, 2, 0),
                BackColor = ApplicationTheme.Elevated,
                ForeColor = ApplicationTheme.Text
            };
            var themeArrow = new Button
            {
                Name = "settingsThemeSelectorArrow",
                Dock = DockStyle.Right,
                Width = 28,
                Text = "\u25BE",
                FlatStyle = FlatStyle.Flat,
                BackColor = ApplicationTheme.Elevated,
                ForeColor = ApplicationTheme.Text,
                UseVisualStyleBackColor = false
            };
            themeArrow.FlatAppearance.BorderSize = 0;
            ThemeMenuPopup themeMenu = null;
            Action showThemeMenu = () =>
            {
                if (themeMenu != null && !themeMenu.IsDisposed)
                    themeMenu.Close();
                themeMenu = new ThemeMenuPopup(mode =>
                {
                    themeValue.Text = mode;
                    SettingsThemeSelectorChanged(mode);
                });
                var screenPoint = themeSelector.PointToScreen(new System.Drawing.Point(
                    themeSelector.Width - themeMenu.Width, themeSelector.Height));
                themeMenu.Location = screenPoint;
                themeMenu.Show(themeHeader);
            };
            themeArrow.Click += (sender, args) => showThemeMenu();
            themeValue.Click += (sender, args) => showThemeMenu();
            themeSelector.Controls.Add(themeValue);
            themeSelector.Controls.Add(themeArrow);
            themeHeader.Controls.Add(themeSelector);
            themeHeader.Controls.Add(themeLabel);

            oldTab.Appearance = TabAppearance.FlatButtons;
            oldTab.ItemSize = new System.Drawing.Size(1, 1);
            oldTab.SizeMode = TabSizeMode.Fixed;
            oldTab.Dock = DockStyle.Fill;
            oldTab.Multiline = false;
            oldTab.Margin = Padding.Empty;
            oldTab.Padding = new Point(0, 0);
            oldTab.BackColor = ApplicationTheme.Window;
            foreach (TabPage page in oldTab.TabPages)
            {
                page.AutoScroll = true;
                page.BackColor = ApplicationTheme.Window;
                page.BorderStyle = BorderStyle.None;
                page.Margin = Padding.Empty;
                page.Padding = Padding.Empty;
                CenterSettingsPage(page);
                page.SizeChanged += (sender, args) => RecenterSections((TabPage)sender);
            }

            content.Controls.Add(themeHeader, 0, 0);
            content.Controls.Add(oldTab, 0, 1);

            for (var i = 0; i < oldTab.TabPages.Count; i++)
            {
                var pageIndex = i;
                var button = new Button
                {
                    Name = "settingsNav" + i,
                    Text = oldTab.TabPages[i].Text,
                    Width = 166,
                    Height = 38,
                    Margin = new Padding(0, 2, 0, 2),
                    TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                    FlatStyle = FlatStyle.Flat,
                    UseVisualStyleBackColor = false
                };
                button.FlatAppearance.BorderSize = 0;
                button.Click += (sender, args) => oldTab.SelectedIndex = pageIndex;
                navButtons.Controls.Add(button);
            }

            oldTab.SelectedIndexChanged += (sender, args) =>
            {
                for (var i = 0; i < navButtons.Controls.Count; i++)
                {
                    var button = (Button)navButtons.Controls[i];
                    button.BackColor = i == oldTab.SelectedIndex
                        ? ApplicationTheme.Selection
                        : ApplicationTheme.Surface;
                    button.ForeColor = ApplicationTheme.Text;
                }
            };
            oldTab.SelectedIndex = 0;

            panel4.Dock = DockStyle.Fill;
            panel4.BackColor = ApplicationTheme.Surface;
            panel4.BorderStyle = BorderStyle.None;
            panel4.Margin = Padding.Empty;
            panel4.Padding = Padding.Empty;
            button2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;

            shell.Controls.Add(navigation, 0, 0);
            shell.Controls.Add(content, 1, 0);
            content.Controls.Add(panel4, 0, 2);
            Controls.Add(shell);
            shell.BringToFront();
            ApplySettingsTheme();
        }

        private static void RecenterSections(TabPage page)
        {
            foreach (Control section in page.Controls)
            {
                if (section.Width < page.ClientSize.Width)
                    section.Left = Math.Max(12, (page.ClientSize.Width - section.Width) / 2)
                        + page.AutoScrollPosition.X;
            }
        }

        private static void CenterSettingsPage(TabPage page)
        {
            if (page.Controls.Count == 0)
                return;

            page.SuspendLayout();
            foreach (Control section in page.Controls)
            {
                section.Visible = true;
                if (section is Controls.PropertiesSidebar propertiesSidebar)
                {
                    var hostWidth = Math.Max(480, page.ClientSize.Width - 24);
                    propertiesSidebar.ConfigureForSettingsLayout(hostWidth);
                }

                if (section.Width < page.ClientSize.Width)
                    section.Left = Math.Max(12, (page.ClientSize.Width - section.Width) / 2);
            }
            page.AutoScroll = true;
            page.AutoScrollMargin = new System.Drawing.Size(12, 12);
            page.ResumeLayout(true);
        }

        private void SettingsThemeSelectorChanged(object sender, EventArgs e)
        {
            if (!(sender is ComboBox selector) || selector.SelectedItem == null)
                return;

            var modeName = selector.SelectedItem.ToString();
            ApplyThemeMode(modeName);
        }

        private void SettingsThemeSelectorChanged(string modeName)
        {
            ApplyThemeMode(modeName);
        }

        private void ApplyThemeMode(string modeName)
        {
            Settings.Default.WindowThemeMode = modeName;
            Settings.Default.Save();

            if (Enum.TryParse(modeName, true, out ThemeMode mode))
                ApplicationTheme.SetThemeMode(mode);

            QueueSettingsTheme();
        }

        private void QueueSettingsTheme()
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try { BeginInvoke(new Action(ApplySettingsTheme)); }
            catch (InvalidOperationException) { }
        }

        private static string NormalizeThemeMode(string value)
        {
            return value != null && Enum.TryParse(value, true, out ThemeMode _)
                ? char.ToUpper(value[0]) + value.Substring(1).ToLowerInvariant()
                : "System";
        }

        private void ApplyStoredThemeMode()
        {
            var modeName = NormalizeThemeMode(Settings.Default.WindowThemeMode);
            if (Enum.TryParse(modeName, true, out ThemeMode mode))
                ApplicationTheme.SetThemeMode(mode);
        }

        private void SettingsThemeChanged(object sender, EventArgs e)
        {
            QueueSettingsTheme();
        }

        private void ApplySettingsTheme()
        {
            BackColor = ApplicationTheme.Surface;
            ForeColor = ApplicationTheme.Text;
            ApplySettingsTheme(this);
        }

        private static void ApplySettingsTheme(Control root)
        {
            foreach (Control control in root.Controls)
            {
                // One background everywhere; only inputs are raised
                control.ForeColor = ApplicationTheme.Text;

                if (control is GroupBox groupBox)
                {
                    groupBox.BackColor = ApplicationTheme.Surface;
                    groupBox.Region = new Region(Rectangle.FromLTRB(
                        1, 1, Math.Max(2, groupBox.Width - 1), Math.Max(2, groupBox.Height - 1)));
                    groupBox.Paint -= PaintFlatSettingsGroupBox;
                    groupBox.Paint += PaintFlatSettingsGroupBox;
                }
                else if (control is ComboBox comboBox)
                {
                    StyleComboBox(comboBox);
                }
                else if (control is TextBoxBase)
                {
                    control.BackColor = ApplicationTheme.Elevated;
                    ApplyNativeTheme(control, "CFD");
                }
                else if (control is Button button)
                {
                    var navButton = button.Name.StartsWith("settingsNav", StringComparison.Ordinal);
                    var selected = navButton
                        && root.TopLevelControl is SettingsWindow window
                        && button.Name == "settingsNav" + window.tabControl.SelectedIndex;
                    button.UseVisualStyleBackColor = false;
                    button.FlatStyle = FlatStyle.Flat;
                    button.BackColor = navButton
                        ? selected ? ApplicationTheme.Selection : ApplicationTheme.Surface
                        : ApplicationTheme.Elevated;
                    button.FlatAppearance.BorderSize =
                        navButton || button.Name == "settingsThemeSelectorArrow" ? 0 : 1;
                    button.FlatAppearance.BorderColor = ApplicationTheme.Border;
                    button.FlatAppearance.MouseOverBackColor = Color.Empty;
                    button.FlatAppearance.MouseDownBackColor = Color.Empty;
                }
                else if (control is CheckBox || control is RadioButton)
                {
                    var toggle = (ButtonBase)control;
                    toggle.BackColor = ApplicationTheme.Surface;
                    toggle.Paint -= PaintToggle;
                    toggle.Paint += PaintToggle;
                    toggle.ParentChanged -= FitToggle;
                    toggle.ParentChanged += FitToggle;
                    FitToggle(toggle, EventArgs.Empty);
                    toggle.Invalidate();
                }
                else if (control.Name == "settingsThemeSelector")
                    control.BackColor = ApplicationTheme.Border;
                else if (control.Name == "settingsThemeSelectorValue")
                    control.BackColor = ApplicationTheme.Elevated;
                else
                {
                    control.BackColor = ApplicationTheme.Surface;
                    if (control is TabPage)
                        ApplyNativeTheme(control, "Explorer");
                }

                if (control.HasChildren)
                    ApplySettingsTheme(control);
            }
        }

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        private static void ApplyNativeTheme(Control control, string theme)
        {
            if (control.IsHandleCreated)
                SetWindowTheme(control.Handle, ApplicationTheme.IsDarkTheme ? "DarkMode_" + theme : theme, null);
            else
            {
                EventHandler handler = null;
                handler = (sender, args) =>
                {
                    control.HandleCreated -= handler;
                    ApplyNativeTheme(control, theme);
                };
                control.HandleCreated += handler;
            }
        }

        private static readonly ConditionalWeakTable<ComboBox, ComboPainter> ComboPainters =
            new ConditionalWeakTable<ComboBox, ComboPainter>();

        private static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.BackColor = ApplicationTheme.Elevated;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.DrawMode = DrawMode.OwnerDrawFixed;
            comboBox.ItemHeight = Math.Max(22, comboBox.Font.Height + 8);
            comboBox.DrawItem -= DrawSettingsComboBoxItem;
            comboBox.DrawItem += DrawSettingsComboBoxItem;
            ComboPainters.GetValue(comboBox, x => new ComboPainter(x));
            ApplyNativeTheme(comboBox, "CFD");
            comboBox.Invalidate();
        }

        // Paints over the native closed combo box, including its white arrow button and border
        private sealed class ComboPainter : NativeWindow
        {
            private readonly ComboBox _box;

            public ComboPainter(ComboBox box)
            {
                _box = box;
                box.HandleCreated += (s, e) => AssignHandle(box.Handle);
                box.HandleDestroyed += (s, e) => ReleaseHandle();
                box.SelectedIndexChanged += (s, e) => box.Invalidate();
                box.GotFocus += (s, e) => box.Invalidate();
                box.LostFocus += (s, e) => box.Invalidate();
                if (box.IsHandleCreated)
                    AssignHandle(box.Handle);
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg != 0x000F) // WM_PAINT
                    return;

                using (var g = Graphics.FromHwnd(Handle))
                using (var back = new SolidBrush(ApplicationTheme.Elevated))
                using (var border = new Pen(_box.Focused ? Accent : ApplicationTheme.Border))
                using (var arrow = new Pen(_box.Enabled ? ApplicationTheme.Text : Color.Gray, 1.4f))
                {
                    var r = _box.ClientRectangle;
                    g.FillRectangle(back, r);
                    g.DrawRectangle(border, 0, 0, r.Width - 1, r.Height - 1);
                    TextRenderer.DrawText(g, _box.Text, _box.Font,
                        new Rectangle(8, 0, Math.Max(0, r.Width - 32), r.Height),
                        _box.Enabled ? ApplicationTheme.Text : Color.Gray,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    int x = r.Width - 14, y = r.Height / 2;
                    g.DrawLines(arrow, new[] { new Point(x - 4, y - 2), new Point(x, y + 2), new Point(x + 4, y - 2) });
                }
            }
        }

        private static Color Accent => ApplicationTheme.IsDarkTheme
            ? Color.FromArgb(96, 160, 235)
            : Color.FromArgb(0, 103, 192);

        // Grows a check box or radio button so long labels wrap instead of being cut off
        private static void FitToggle(object sender, EventArgs e)
        {
            var toggle = (ButtonBase)sender;
            if (toggle.Parent == null)
                return;

            var available = toggle.Parent.ClientSize.Width - toggle.Parent.Padding.Horizontal - toggle.Margin.Horizontal;
            var width = Math.Max(toggle.Width, available);
            var text = TextRenderer.MeasureText(toggle.Text, toggle.Font,
                new Size(Math.Max(1, width - 26), int.MaxValue), TextFormatFlags.WordBreak);
            toggle.AutoSize = false;
            toggle.Size = new Size(width, Math.Max(24, text.Height + 8));
        }

        private static void PaintToggle(object sender, PaintEventArgs e)
        {
            var toggle = (ButtonBase)sender;
            var radio = toggle as RadioButton;
            var isChecked = radio != null ? radio.Checked : ((CheckBox)toggle).CheckState != CheckState.Unchecked;
            var g = e.Graphics;
            g.Clear(toggle.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var box = new Rectangle(2, (toggle.Height - 15) / 2, 15, 15);
            var fill = !toggle.Enabled ? Color.Gray : Accent;
            using (var back = new SolidBrush(isChecked && radio == null ? fill : ApplicationTheme.Elevated))
            using (var border = new Pen(isChecked || toggle.Focused ? fill : Color.Gray, toggle.Focused ? 2f : 1f))
            {
                if (radio != null)
                {
                    g.FillEllipse(back, box);
                    g.DrawEllipse(border, box);
                    if (isChecked)
                        using (var dot = new SolidBrush(fill))
                            g.FillEllipse(dot, Rectangle.Inflate(box, -4, -4));
                }
                else
                {
                    g.FillRectangle(back, box);
                    g.DrawRectangle(border, box);
                    if (isChecked)
                        using (var tick = new Pen(Color.White, 2f))
                            g.DrawLines(tick, new[]
                            {
                                new Point(box.X + 3, box.Y + 8),
                                new Point(box.X + 6, box.Y + 11),
                                new Point(box.X + 12, box.Y + 4)
                            });
                }
            }

            TextRenderer.DrawText(g, toggle.Text, toggle.Font,
                new Rectangle(24, 0, Math.Max(0, toggle.Width - 26), toggle.Height),
                toggle.Enabled ? ApplicationTheme.Text : Color.Gray,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        private static void PaintFlatSettingsGroupBox(object sender, PaintEventArgs e)
        {
            if (!(sender is GroupBox groupBox))
                return;

            using (var background = new SolidBrush(ApplicationTheme.Surface))
                e.Graphics.FillRectangle(background, groupBox.ClientRectangle);
            if (!string.IsNullOrEmpty(groupBox.Text))
            {
                var headerBounds = new Rectangle(8, 0, groupBox.Width - 16, 18);
                TextRenderer.DrawText(e.Graphics, groupBox.Text, groupBox.Font,
                    headerBounds, ApplicationTheme.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }

        private static void DrawSettingsComboBoxItem(object sender, DrawItemEventArgs e)
        {
            if (!(sender is ComboBox comboBox))
                return;

            var bounds = e.Bounds;
            using (var background = new SolidBrush(ApplicationTheme.Elevated))
                e.Graphics.FillRectangle(background, bounds);

            if (e.Index >= 0)
            {
                var selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
                if (selected)
                {
                    using (var selection = new SolidBrush(ApplicationTheme.Selection))
                        e.Graphics.FillRectangle(selection, bounds);
                }

                TextRenderer.DrawText(e.Graphics, comboBox.GetItemText(comboBox.Items[e.Index]),
                    comboBox.Font, Rectangle.Inflate(bounds, -8, 0), ApplicationTheme.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            else
            {
                var text = comboBox.SelectedItem == null ? string.Empty : comboBox.GetItemText(comboBox.SelectedItem);
                TextRenderer.DrawText(e.Graphics, text, comboBox.Font,
                    Rectangle.FromLTRB(bounds.Left + 6, bounds.Top, Math.Max(bounds.Left + 6, bounds.Right - 22), bounds.Bottom),
                    ApplicationTheme.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                var arrow = new Point(bounds.Right - 14, bounds.Top + bounds.Height / 2);
                using (var arrowPen = new Pen(ApplicationTheme.Text, 1.2f))
                {
                    e.Graphics.DrawLines(arrowPen, new[]
                    {
                        new Point(arrow.X - 4, arrow.Y - 2),
                        new Point(arrow.X, arrow.Y + 2),
                        new Point(arrow.X + 4, arrow.Y - 2)
                    });
                }
            }

        }

        private void BindSettings()
        {
            _settings.BindControl(checkBoxLoud, x => x.MessagesAskRemoveLoudItems, this);
            _settings.BindControl(checkBoxShowAllBadJunk, x => x.MessagesShowAllBadJunk, this);
            _settings.BindControl(checkBoxNeverFeedback, x => x.MiscFeedbackNagNeverShow, this);
            _settings.BindControl(checkBoxUpdateSearch, x => x.MiscCheckForUpdates, this);
            _settings.BindControl(checkBoxSendStats, x => x.MiscSendStatistics, this);
            _settings.BindControl(checkBoxAutoLoad, x => x.MiscAutoLoadDefaultList, this);
            _settings.BindControl(checkBoxRatings, x => x.MiscUserRatings, this);
            _settings.BindControl(checkBoxColorblind, x => x.MiscColorblind, this);
            _settings.BindControl(checkBoxDpiaware, x => x.WindowDpiAware, this);

            _settings.BindControl(checkBoxEnableExternal, x => x.ExternalEnable, this);
            _settings.BindControl(textBoxPreUninstall, x => x.ExternalPreCommands, this);
            _settings.BindControl(textBoxPostUninstall, x => x.ExternalPostCommands, this);

            _settings.BindControl(textBoxProgramFolders, x => x.FoldersCustomProgramDirs, this);
            _settings.BindControl(checkBoxAutoInstallFolderDetect, x => x.FoldersAutoDetect, this);
            _settings.BindControl(checkBoxRemovable, x => x.FoldersScanRemovable, this);
            _settings.Subscribe((x, y) => checkBoxRemovable.Enabled = y.NewValue, x => x.FoldersAutoDetect, this);

            _settings.BindControl(checkBoxChoco, x => x.ScanChocolatey, this);
            _settings.BindControl(checkBoxScoop, x => x.ScanScoop, this);
            _settings.BindControl(checkBoxScanSteam, x => x.ScanSteam, this);
            _settings.BindControl(checkBoxScanStoreApps, x => x.ScanStoreApps, this);
            _settings.BindControl(checkBoxOculus, x => x.ScanOculus, this);
            _settings.BindControl(checkBoxScanWinFeatures, x => x.ScanWinFeatures, this);
            _settings.BindControl(checkBoxScanWinUpdates, x => x.ScanWinUpdates, this);

            _settings.BindControl(checkBoxScanDrives, x => x.ScanDrives, this);
            _settings.BindControl(checkBoxScanRegistry, x => x.ScanRegistry, this);
            _settings.BindControl(checkBoxPreDefined, x => x.ScanPreDefined, this);

            foreach (YesNoAsk value in Enum.GetValues(typeof(YesNoAsk)))
            {
                comboBoxJunk.Items.Add(new LocalisedEnumWrapper(value));
                comboBoxRestore.Items.Add(new LocalisedEnumWrapper(value));
            }
            _settings.Subscribe(JunkSettingChanged, x => x.MessagesRemoveJunk, this);
            _settings.Subscribe(RestoreSettingChanged, x => x.MessagesRestorePoints, this);

            foreach (UninstallerListDoubleClickAction value in Enum.GetValues(typeof(UninstallerListDoubleClickAction)))
                comboBoxDoubleClick.Items.Add(new LocalisedEnumWrapper(value));
            _settings.Subscribe(DoubleClickSettingChanged, x => x.UninstallerListDoubleClickAction, this);

            comboBoxLanguage.Items.Add(Localisable.DefaultLanguage);
            foreach (var languageCode in CultureConfigurator.SupportedLanguages.OrderBy(x => x.DisplayName))
                comboBoxLanguage.Items.Add(new ComboBoxWrapper<CultureInfo>(languageCode, x => x.DisplayName));
            _settings.Subscribe(LanguageSettingChanged, x => x.Language, this);

            _settings.Subscribe(BackupSettingChanged, x => x.BackupLeftovers, this);
            _settings.BindProperty(directorySelectBoxBackup,
                box => box.DirectoryPath, nameof(directorySelectBoxBackup.DirectoryPathChanged),
                settings => settings.BackupLeftoversDirectory, this);

            _settings.SendUpdates(this);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
            if (_restartNeeded && MessageBoxes.RestartNeededForSettingChangeQuestion())
                EntryPoint.Restart();
        }

        private void checkBoxEnableExternal_CheckedChanged(object sender, EventArgs e)
        {
            splitContainer1.Enabled = checkBoxEnableExternal.Checked;
        }

        private void comboBoxJunk_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxJunk.SelectedItem is LocalisedEnumWrapper wrapper)
                _settings.Settings.MessagesRemoveJunk = (YesNoAsk)wrapper.TargetEnum;
        }

        private void comboBoxLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxLanguage.SelectedItem is ComboBoxWrapper<CultureInfo> wrapper)
            {
                _settings.Settings.Language = wrapper.WrappedObject.Name;
                _restartNeeded = true;
            }
            else if (comboBoxLanguage.SelectedItem is string)
            {
                _settings.Settings.Language = string.Empty;
                _restartNeeded = true;
            }
        }

        private void comboBoxRestore_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxRestore.SelectedItem is LocalisedEnumWrapper wrapper)
                _settings.Settings.MessagesRestorePoints = (YesNoAsk)wrapper.TargetEnum;
        }

        private void JunkSettingChanged(object sender, SettingChangedEventArgs<YesNoAsk> args)
        {
            SelectEnum(comboBoxJunk, args.NewValue);
        }

        private void LanguageSettingChanged(object sender, SettingChangedEventArgs<string> args)
        {
            if (!string.IsNullOrEmpty(args.NewValue))
            {
                var item = comboBoxLanguage.Items.OfType<ComboBoxWrapper<CultureInfo>>()
                    .FirstOrDefault(x => x.WrappedObject.Name.Equals(args.NewValue));
                if (item != null)
                {
                    comboBoxLanguage.SelectedItem = item;
                    return;
                }
            }
            comboBoxLanguage.SelectedIndex = 0;
        }

        private void RestoreSettingChanged(object sender, SettingChangedEventArgs<YesNoAsk> args)
        {
            SelectEnum(comboBoxRestore, args.NewValue);
        }

        private static void SelectEnum(ComboBox comboBox, Enum value)
        {
            var item = comboBox.Items.Cast<LocalisedEnumWrapper>()
                .FirstOrDefault(x => x.TargetEnum.Equals(value));
            if (item != null)
                comboBox.SelectedItem = item;
        }

        private void SettingsWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            _settings.RemoveHandlers(this);
        }

        private void radioButtonBackup_CheckedChanged(object sender, EventArgs e)
        {
            directorySelectBoxBackup.Enabled = false;
            if (radioButtonBackupAsk.Checked)
                _settings.Settings.BackupLeftovers = YesNoAsk.Ask;
            else if (radioButtonBackupAuto.Checked)
            {
                _settings.Settings.BackupLeftovers = YesNoAsk.Yes;
                directorySelectBoxBackup.Enabled = true;
            }
            else if (radioButtonBackupNever.Checked)
                _settings.Settings.BackupLeftovers = YesNoAsk.No;
        }

        private void BackupSettingChanged(object sender, SettingChangedEventArgs<YesNoAsk> args)
        {
            switch (args.NewValue)
            {
                case YesNoAsk.Ask:
                    radioButtonBackupAsk.Checked = true;
                    break;
                case YesNoAsk.Yes:
                    radioButtonBackupAuto.Checked = true;
                    break;
                case YesNoAsk.No:
                    radioButtonBackupNever.Checked = true;
                    break;
            }
        }

        private void comboBoxDoubleClick_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxDoubleClick.SelectedItem is LocalisedEnumWrapper wrapper)
                _settings.Settings.UninstallerListDoubleClickAction = (UninstallerListDoubleClickAction)wrapper.TargetEnum;
        }

        private void DoubleClickSettingChanged(object sender, SettingChangedEventArgs<UninstallerListDoubleClickAction> args)
        {
            var item = comboBoxDoubleClick.Items.Cast<LocalisedEnumWrapper>()
                .FirstOrDefault(x => x.TargetEnum.Equals(args.NewValue));
            if (item != null)
                comboBoxDoubleClick.SelectedItem = item;
        }
    }
}
 