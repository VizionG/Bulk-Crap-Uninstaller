/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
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
        private readonly SettingBinder<Settings> _settings = Settings.Default.SettingBinder;
        private bool _restartNeeded;
        private readonly List<Button> _navigationButtons = new List<Button>();

        private static readonly Color DarkWindowColor = Color.FromArgb(32, 32, 32);
        private static readonly Color DarkPanelColor = Color.FromArgb(39, 39, 39);
        private static readonly Color DarkSurfaceColor = Color.FromArgb(45, 45, 45);
        private static readonly Color DarkSelectionColor = Color.FromArgb(55, 55, 55);
        private static readonly Color DarkTextColor = Color.FromArgb(243, 243, 243);
        private static readonly Color DarkAccentColor = Color.FromArgb(0, 120, 212);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int OpenedTab { get { return tabControl.SelectedIndex; } set { tabControl.SelectedIndex = value; } }

        public SettingsWindow()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (DesignMode) return;

            Icon = Resources.Icon_Logo;
            ApplyDarkSettingsDesign();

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
                var wrapper = new LocalisedEnumWrapper(value);
                comboBoxJunk.Items.Add(wrapper);
                comboBoxRestore.Items.Add(wrapper);
            }
            _settings.Subscribe(JunkSettingChanged, x => x.MessagesRemoveJunk, this);
            _settings.Subscribe(RestoreSettingChanged, x => x.MessagesRestorePoints, this);

            foreach (UninstallerListDoubleClickAction value in Enum.GetValues(typeof(UninstallerListDoubleClickAction)))
            {
                var wrapper = new LocalisedEnumWrapper(value);
                comboBoxDoubleClick.Items.Add(wrapper);
            }
            _settings.Subscribe(DoubleClickSettingChanged, x => x.UninstallerListDoubleClickAction, this);

            comboBoxLanguage.Items.Add(Localisable.DefaultLanguage);
            foreach (var languageCode in CultureConfigurator.SupportedLanguages.OrderBy(x => x.DisplayName))
            {
                comboBoxLanguage.Items.Add(new ComboBoxWrapper<CultureInfo>(languageCode, x => x.DisplayName));
            }
            _settings.Subscribe(LanguageSettingChanged, x => x.Language, this);

            _settings.Subscribe(BackupSettingChanged, x => x.BackupLeftovers, this);
            _settings.BindProperty(directorySelectBoxBackup,
                box => box.DirectoryPath, nameof(directorySelectBoxBackup.DirectoryPathChanged),
                settings => settings.BackupLeftoversDirectory, this);

            _settings.SendUpdates(this);

            _restartNeeded = false;
        }

        private void ApplyDarkSettingsDesign()
        {
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(760, 560);
            BackColor = DarkWindowColor;
            ForeColor = DarkTextColor;

            if (Controls.Contains(tabControl))
                Controls.Remove(tabControl);

            var navigationPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = DarkPanelColor,
                Padding = new Padding(8, 12, 8, 8),
                Tag = "DarkNavigation"
            };

            var title = new Label
            {
                Dock = DockStyle.Top,
                Height = 52,
                Text = "Settings",
                ForeColor = DarkTextColor,
                BackColor = DarkPanelColor,
                Font = new Font(Font.FontFamily, 15f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            };
            navigationPanel.Controls.Add(title);

            var navigationItems = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = DarkPanelColor,
                Padding = new Padding(0, 8, 0, 0),
                Tag = "DarkNavigation"
            };
            navigationPanel.Controls.Add(navigationItems);
            navigationItems.BringToFront();

            tabControl.Appearance = TabAppearance.FlatButtons;
            tabControl.ItemSize = new Size(1, 1);
            tabControl.SizeMode = TabSizeMode.Fixed;
            tabControl.Multiline = false;

            var contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                BackColor = DarkWindowColor
            };
            tabControl.Dock = DockStyle.Fill;
            contentHost.Controls.Add(tabControl);

            for (var i = 0; i < tabControl.TabPages.Count; i++)
            {
                var tabIndex = i;
                var navigationButton = new Button
                {
                    Width = 196,
                    Height = 38,
                    Margin = new Padding(0, 2, 0, 2),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(12, 0, 0, 0),
                    Text = tabControl.TabPages[tabIndex].Text,
                    Tag = tabIndex,
                    BackColor = DarkPanelColor,
                    ForeColor = DarkTextColor,
                    Font = new Font(Font.FontFamily, 9f)
                };
                navigationButton.FlatAppearance.BorderSize = 0;
                navigationButton.FlatAppearance.MouseOverBackColor = DarkSelectionColor;
                navigationButton.Click += (s, e) => tabControl.SelectedIndex = tabIndex;
                navigationItems.Controls.Add(navigationButton);
                _navigationButtons.Add(navigationButton);
            }

            tabControl.SelectedIndexChanged += UpdateNavigationSelection;
            UpdateNavigationSelection(tabControl, EventArgs.Empty);

            panel4.Dock = DockStyle.Bottom;
            panel4.BackColor = DarkWindowColor;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 1;
            button2.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 90);
            button2.BackColor = DarkSurfaceColor;
            button2.ForeColor = DarkTextColor;
            button2.UseVisualStyleBackColor = false;

            Controls.Add(contentHost);
            Controls.Add(navigationPanel);
            Controls.SetChildIndex(contentHost, 0);
            Controls.SetChildIndex(navigationPanel, 1);
            ApplyDarkColors(this);
        }

        private void UpdateNavigationSelection(object sender, EventArgs e)
        {
            for (var i = 0; i < _navigationButtons.Count; i++)
            {
                var selected = i == tabControl.SelectedIndex;
                _navigationButtons[i].BackColor = selected ? DarkSelectionColor : DarkPanelColor;
                _navigationButtons[i].ForeColor = selected ? DarkAccentColor : DarkTextColor;
            }
        }

        private void ApplyDarkColors(Control root)
        {
            foreach (Control control in root.Controls)
            {
                if (Equals(control.Tag, "DarkNavigation"))
                    continue;

                if (control is TabControl)
                {
                    control.BackColor = DarkWindowColor;
                    control.ForeColor = DarkTextColor;
                }
                else if (control is TabPage)
                {
                    control.BackColor = DarkWindowColor;
                    control.ForeColor = DarkTextColor;
                }
                else if (control is TextBoxBase or ComboBox)
                {
                    control.BackColor = DarkSurfaceColor;
                    control.ForeColor = DarkTextColor;
                }
                else if (control is Button)
                {
                    control.BackColor = DarkSurfaceColor;
                    control.ForeColor = DarkTextColor;
                }
                else if (control is Panel or GroupBox or TableLayoutPanel or FlowLayoutPanel)
                {
                    control.BackColor = control is Panel ? DarkWindowColor : DarkSurfaceColor;
                    control.ForeColor = DarkTextColor;
                }
                else
                {
                    control.BackColor = DarkWindowColor;
                    control.ForeColor = DarkTextColor;
                }

                if (control.Controls.Count > 0)
                    ApplyDarkColors(control);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();

            if (_restartNeeded && MessageBoxes.RestartNeededForSettingChangeQuestion())
            {
                EntryPoint.Restart();
            }
        }

        private void checkBoxEnableExternal_CheckedChanged(object sender, EventArgs e)
        {
            splitContainer1.Enabled = checkBoxEnableExternal.Checked;
            //textBoxPreUninstall.Enabled = checkBoxEnableExternal.Checked;
            //textBoxPostUninstall.Enabled = checkBoxEnableExternal.Checked;
        }

        private void comboBoxJunk_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxJunk.SelectedItem is LocalisedEnumWrapper wrapper)
            {
                _settings.Settings.MessagesRemoveJunk = (YesNoAsk)wrapper.TargetEnum;
            }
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
            {
                _settings.Settings.MessagesRestorePoints = (YesNoAsk)wrapper.TargetEnum;
            }
        }

        private void JunkSettingChanged(object sender, SettingChangedEventArgs<YesNoAsk> args)
        {
            var newSelection =
                comboBoxJunk.Items.Cast<LocalisedEnumWrapper>().FirstOrDefault(x => x.TargetEnum.Equals(args.NewValue));
            if (newSelection == null || newSelection.Equals(comboBoxJunk.SelectedItem))
                return;

            comboBoxJunk.SelectedItem = newSelection;
        }

        private void LanguageSettingChanged(object sender, SettingChangedEventArgs<string> args)
        {
            if (!string.IsNullOrEmpty(args.NewValue))
            {
                var selectedItem = comboBoxLanguage.Items.OfType<ComboBoxWrapper<CultureInfo>>()
                    .FirstOrDefault(x => x.WrappedObject.Name.Equals(args.NewValue));
                if (selectedItem != null)
                {
                    comboBoxLanguage.SelectedItem = selectedItem;
                    return;
                }
            }
            comboBoxLanguage.SelectedIndex = 0;
        }

        private void RestoreSettingChanged(object sender, SettingChangedEventArgs<YesNoAsk> args)
        {
            var newSelection =
                comboBoxRestore.Items.Cast<LocalisedEnumWrapper>()
                    .FirstOrDefault(x => x.TargetEnum.Equals(args.NewValue));
            if (newSelection == null || newSelection.Equals(comboBoxRestore.SelectedItem))
                return;

            comboBoxRestore.SelectedItem = newSelection;
        }

        private void SettingsWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            _settings.RemoveHandlers(this);
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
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
            else
                throw new InvalidOperationException();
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
                default:
                    throw new ArgumentOutOfRangeException(nameof(args), args.NewValue, "Unknown value");
            }
        }

        private void comboBoxDoubleClick_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxDoubleClick.SelectedItem is LocalisedEnumWrapper wrapper)
            {
                _settings.Settings.UninstallerListDoubleClickAction = (UninstallerListDoubleClickAction)wrapper.TargetEnum;
            }
        }

        private void DoubleClickSettingChanged(object sender, SettingChangedEventArgs<UninstallerListDoubleClickAction> args)
        {
            var newSelection = comboBoxDoubleClick.Items.Cast<LocalisedEnumWrapper>().FirstOrDefault(x => x.TargetEnum.Equals(args.NewValue));
            if (newSelection == null || newSelection.Equals(comboBoxDoubleClick.SelectedItem))
                return;

            comboBoxDoubleClick.SelectedItem = newSelection;
        }
    }
}