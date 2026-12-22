/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BulkCrapUninstaller.Functions.ApplicationList;
using BulkCrapUninstaller.Forms;
using Klocman.Forms.Tools;

namespace BulkCrapUninstaller.Controls
{
    [WindowStyleController.ControlStyle(false)]
    public partial class ListLegend : UserControl
    {
        public ListLegend()
        {
            InitializeComponent();
            ApplicationTheme.ThemeChanged += ApplicationTheme_ThemeChanged;
            Disposed += (sender, args) => ApplicationTheme.ThemeChanged -= ApplicationTheme_ThemeChanged;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            Properties.Settings.Default.SettingBinder.Subscribe((x, y) => UpdateColors(), settings => settings.MiscColorblind, this);
            UpdateColors();
        }

        private void ApplicationTheme_ThemeChanged(object sender, EventArgs e)
        {
            if (IsDisposed) return;
            if (IsHandleCreated && InvokeRequired)
            {
                try { BeginInvoke(new Action(UpdateColors)); }
                catch (InvalidOperationException) { }
                return;
            }
            UpdateColors();
        }

        private void UpdateColors()
        {
            flowLayoutPanellabelInvalid.BackColor = ApplicationTheme.GetSemanticColor(ApplicationListConstants.Colors.InvalidColor);
            flowLayoutPanellabelOrphaned.BackColor = ApplicationTheme.GetSemanticColor(ApplicationListConstants.Colors.UnregisteredColor);
            flowLayoutPanellabelUnverified.BackColor = ApplicationTheme.GetSemanticColor(ApplicationListConstants.Colors.UnverifiedColor);
            flowLayoutPanellabelVerified.BackColor = ApplicationTheme.GetSemanticColor(ApplicationListConstants.Colors.VerifiedColor);
            flowLayoutPanellabelWinFeature.BackColor = ApplicationTheme.GetSemanticColor(ApplicationListConstants.Colors.WindowsFeatureColor);
            flowLayoutPanellabelStoreApp.BackColor = ApplicationTheme.GetSemanticColor(ApplicationListConstants.Colors.WindowsStoreAppColor);

            foreach (var label in new[] { labelInvalid, labelOrphaned, labelUnverified, labelVerified, labelWinFeature, labelStoreApp })
            {
                label.ForeColor = ApplicationTheme.Text;
                label.BackColor = Color.Transparent;
            }

            labelLegend.BackColor = ApplicationTheme.Surface;
            labelLegend.ForeColor = ApplicationTheme.Text;
            BackColor = ApplicationTheme.Surface;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool InvalidEnabled
        {
            get { return flowLayoutPanellabelInvalid.Visible; }
            set { flowLayoutPanellabelInvalid.Visible = value; }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool WinFeatureEnabled
        {
            get { return flowLayoutPanellabelWinFeature.Visible; }
            set { flowLayoutPanellabelWinFeature.Visible = value; }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CertificatesEnabled
        {
            get { return flowLayoutPanellabelVerified.Visible; }
            set { flowLayoutPanellabelVerified.Visible = value; flowLayoutPanellabelUnverified.Visible = value; }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool OrphanedEnabled
        {
            get { return flowLayoutPanellabelOrphaned.Visible; }
            set { flowLayoutPanellabelOrphaned.Visible = value; }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool StoreAppEnabled
        {
            get { return flowLayoutPanellabelStoreApp.Visible; }
            set { flowLayoutPanellabelStoreApp.Visible = value; }
        }

        private void OnMouseDown(object sender, MouseEventArgs e)
        {
            CloseRequested?.Invoke(sender, e);
        }

        private void ThisEnabledChanged(object sender, EventArgs e)
        {
            BackColor = Enabled ? SystemColors.ControlLightLight : SystemColors.Control;
        }

        public event EventHandler CloseRequested;
    }
}