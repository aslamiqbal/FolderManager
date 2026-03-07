using System.Drawing;
using System.Windows.Forms;
using System;

namespace FolderManager.Forms;

partial class MainForm
{
    // ── UI Controls ────────────────────────────────────────────────────────────
    private FlowLayoutPanel folderPanel;
    private Button btnAdd;
    private Button btnSave;
    private Button btnClear;
    private Button btnExit;
    private Button btnApps;
    private Label lblStatus;
    private Label lblCount;
    private CheckBox chkStartup;
    private Panel topPanel;
    private Panel bottomPanel;

    // ── Tray ───────────────────────────────────────────────────────────────────
    private NotifyIcon trayIcon;
    private ContextMenuStrip trayMenu;
    private ToolStripMenuItem itemOpenFolder;

    // ══════════════════════════════════════════════════════════════════════════
    //  UI SETUP
    // ══════════════════════════════════════════════════════════════════════════
    private void InitializeComponents()
    {
        Text            = "Folder Manager";
        Size            = new Size(760, 560);
        MinimumSize     = new Size(520, 400);
        StartPosition   = FormStartPosition.CenterScreen;
        Font            = new Font("Segoe UI", 10f);
        BackColor       = Color.FromArgb(22, 22, 34);
        ForeColor       = Color.WhiteSmoke;
        Icon            = CreateDefaultIcon();

        // ── Top bar ────────────────────────────────────────────────────────
        topPanel = new Panel
        {
            Height    = 56,
            Dock      = DockStyle.Top,
            BackColor = Color.FromArgb(16, 16, 28),
            Padding   = new Padding(14, 0, 14, 0),
        };

        var lblTitle = new Label
        {
            Text      = "📁  Folder Manager",
            AutoSize  = true,
            Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 170, 255),
            Location  = new Point(14, 12),
        };

        chkStartup = new CheckBox
        {
            Text      = "Run on Startup",
            AutoSize  = true,
            Font      = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(130, 160, 200),
            Cursor    = Cursors.Hand,
            Anchor    = AnchorStyles.Top | AnchorStyles.Right,
            Location  = new Point(600, 18),
        };

        lblCount = new Label
        {
            AutoSize  = true,
            Font      = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(120, 120, 160),
            Location  = new Point(14, 36),
            Text      = "0 folders",
        };

        topPanel.Controls.AddRange(new Control[] { lblTitle, lblCount, chkStartup });
        Controls.Add(topPanel);

        // ── Folder card panel (scrollable) ─────────────────────────────────
        folderPanel = new FlowLayoutPanel
        {
            Dock          = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents  = false,
            AutoScroll    = true,
            BackColor     = Color.FromArgb(22, 22, 34),
            Padding       = new Padding(10, 18, 10, 10), // Increased top padding from 10 to 18
        };

        Controls.Add(folderPanel);

        // ── Bottom button panel ────────────────────────────────────────────
        bottomPanel = new Panel
        {
            Height    = 58,
            Dock      = DockStyle.Bottom,
            BackColor = Color.FromArgb(16, 16, 28),
            Padding   = new Padding(10, 8, 10, 8),
        };

        btnAdd   = MakeButton("＋  Add Folder",  Color.FromArgb(45, 110, 210));
        btnSave  = MakeButton("💾  Save",        Color.FromArgb(40, 150, 90));
        btnClear = MakeButton("🗑  Clear All",   Color.FromArgb(90, 70, 130));
        btnExit  = MakeButton("✖  Exit",         Color.FromArgb(150, 45, 45));
        btnApps  = MakeButton("⚙  Apps",          Color.FromArgb(60, 100, 130));

        btnAdd.Click   += BtnAdd_Click;
        btnSave.Click  += BtnSave_Click;
        btnClear.Click += BtnClear_Click;
        btnExit.Click  += (s, e) => ExitApp();
        btnApps.Click  += BtnApps_Click;

        var btnFlow = new FlowLayoutPanel
        {
            Dock          = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents  = false,
        };
        btnFlow.Controls.AddRange(new Control[] { btnAdd, btnSave, btnClear, btnApps, btnExit });
        bottomPanel.Controls.Add(btnFlow);

        // ── Status bar ─────────────────────────────────────────────────────
        lblStatus = new Label
        {
            Dock        = DockStyle.Bottom,
            Height      = 24,
            BackColor   = Color.FromArgb(12, 12, 22),
            ForeColor   = Color.FromArgb(130, 130, 165),
            Font        = new Font("Segoe UI", 8.5f),
            TextAlign   = ContentAlignment.MiddleLeft,
            Padding     = new Padding(10, 0, 0, 0),
            Text        = "Ready.",
        };

        Controls.Add(bottomPanel);
        Controls.Add(lblStatus);
        
        folderPanel.BringToFront(); // Ensures the Fill dock respects the Top/Bottom panels

        Resize        += MainForm_Resize;
        FormClosing   += MainForm_FormClosing;
    }

    private static Button MakeButton(string text, Color bg) => new Button
    {
        Text        = text,
        Height      = 38,
        AutoSize    = true,
        MinimumSize = new Size(120, 38),
        BackColor   = bg,
        ForeColor   = Color.White,
        FlatStyle   = FlatStyle.Flat,
        Font        = new Font("Segoe UI", 9.5f, FontStyle.Bold),
        Cursor      = Cursors.Hand,
        Margin      = new Padding(4, 0, 4, 0),
    };
}
