using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FolderManager.Stores;
using FolderManager.Managers;

namespace FolderManager.Forms;

public partial class MainForm : Form
{
    // ── Data ───────────────────────────────────────────────────────────────────
    private List<string> _paths = new();
    private List<string> _apps  = new();

    public MainForm()
    {
        InitializeComponents();
        
        // Setup initial startup state and listen for changes
        chkStartup.Checked = StartupManager.IsStartupEnabled();
        chkStartup.CheckedChanged += (s, e) => StartupManager.SetStartup(chkStartup.Checked);
        
        BuildTrayIcon();
        LoadData();
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  FOLDER CARDS
    // ══════════════════════════════════════════════════════════════════════════
    private Panel MakeFolderCard(string path)
    {
        var folderName = Path.GetFileName(path.TrimEnd('\\', '/'));
        if (string.IsNullOrEmpty(folderName)) folderName = path;

        int cardHeight = _apps.Count > 0 ? 94 : 58;

        var card = new Panel
        {
            Size      = new Size(folderPanel.ClientSize.Width - 28, cardHeight),
            BackColor = Color.FromArgb(34, 34, 52),
            Cursor    = Cursors.Default,
            Margin    = new Padding(0, 0, 0, 6),
            Tag       = path,
        };

        card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(44, 44, 66);
        card.MouseLeave += (s, e) => card.BackColor = Color.FromArgb(34, 34, 52);

        // Folder icon
        var icon = new Label
        {
            Text      = "📂",
            Font      = new Font("Segoe UI Emoji", 18f),
            ForeColor = Color.FromArgb(100, 170, 255),
            Location  = new Point(10, 8),
            AutoSize  = true,
            Cursor    = Cursors.Hand,
        };
        icon.Click += (s, e) => OpenFolder(path);

        // Folder name
        var lblName = new Label
        {
            Text      = folderName,
            Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Color.WhiteSmoke,
            Location  = new Point(48, 8),
            AutoSize  = false,
            Size      = new Size(card.Width - 90, 20),
            Cursor    = Cursors.Hand,
        };
        lblName.Click += (s, e) => OpenFolder(path);

        // Full path
        var lblPath = new Label
        {
            Text      = path,
            Font      = new Font("Segoe UI", 8f),
            ForeColor = Color.FromArgb(130, 130, 165),
            Location  = new Point(48, 30),
            AutoSize  = false,
            Size      = new Size(card.Width - 90, 18),
            Cursor    = Cursors.Hand,
        };
        lblPath.Click += (s, e) => OpenFolder(path);

        // Remove button
        var btnX = new Button
        {
            Text      = "✕",
            Size      = new Size(28, 28),
            Location  = new Point(card.Width - 36, 8),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(140, 50, 50),
            ForeColor = Color.White,
            Cursor    = Cursors.Hand,
            Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Anchor    = AnchorStyles.Right | AnchorStyles.Top,
        };
        btnX.FlatAppearance.BorderSize = 0;
        btnX.Click += (s, e) => RemoveFolderCard(path, card);

        card.Controls.AddRange(new Control[] { icon, lblName, lblPath, btnX });

        // ── App buttons row ────────────────────────────────────────────────
        if (_apps.Count > 0)
        {
            var sep = new Label
            {
                Location  = new Point(10, 56),
                Size      = new Size(card.Width - 20, 1),
                BackColor = Color.FromArgb(55, 55, 78),
                Anchor    = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
            };
            card.Controls.Add(sep);

            var appFlow = new FlowLayoutPanel
            {
                Location      = new Point(8, 60),
                Size          = new Size(card.Width - 50, 28),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent,
                Anchor        = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
            };

            foreach (var app in _apps)
            {
                var appName      = Path.GetFileNameWithoutExtension(app);
                var capturedApp  = app;
                var capturedPath = path;

                var btn = new Button
                {
                    Text        = $"▶ {appName}",
                    AutoSize    = true,
                    MinimumSize = new Size(60, 24),
                    Height      = 24,
                    BackColor   = Color.FromArgb(40, 80, 140),
                    ForeColor   = Color.White,
                    FlatStyle   = FlatStyle.Flat,
                    Font        = new Font("Segoe UI", 8f, FontStyle.Bold),
                    Cursor      = Cursors.Hand,
                    Margin      = new Padding(0, 0, 6, 0),
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => LaunchApp(capturedApp, capturedPath);
                appFlow.Controls.Add(btn);
            }

            card.Controls.Add(appFlow);
        }

        return card;
    }

    private void ResizeCards()
    {
        foreach (Control c in folderPanel.Controls)
        {
            if (c is Panel card)
            {
                int w = folderPanel.ClientSize.Width - 28;
                card.Width = w;
                // Resize name/path labels
                if (card.Controls.Count >= 3)
                {
                    card.Controls[1].Size = new Size(w - 90, 20);
                    card.Controls[2].Size = new Size(w - 90, 18);
                }
                // Reposition remove button
                if (card.Controls.Count >= 4)
                    card.Controls[3].Location = new Point(w - 36, 14);
            }
        }
    }

    private void RemoveFolderCard(string path, Panel card)
    {
        _paths.Remove(path);
        folderPanel.Controls.Remove(card);
        card.Dispose();
        UpdateCount();
        SetStatus($"Removed: {path}");
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  TRAY ICON
    // ══════════════════════════════════════════════════════════════════════════
    private void BuildTrayIcon()
    {
        trayMenu = new ContextMenuStrip();
        trayMenu.Font = new Font("Segoe UI", 9.5f);

        var itemOpenApp = new ToolStripMenuItem("📂  Open App");
        itemOpenApp.Click += (s, e) => RestoreWindow();

        itemOpenFolder = new ToolStripMenuItem("📁  Open Folder");

        var itemExit = new ToolStripMenuItem("✖  Exit");
        itemExit.Click += (s, e) => ExitApp();

        trayMenu.Items.Add(itemOpenApp);
        trayMenu.Items.Add(itemOpenFolder);
        trayMenu.Items.Add(new ToolStripSeparator());
        trayMenu.Items.Add(itemExit);

        trayMenu.Opening += TrayMenu_Opening;

        trayIcon = new NotifyIcon
        {
            Text             = "Folder Manager",
            Icon             = CreateDefaultIcon(),
            ContextMenuStrip = trayMenu,
            Visible          = true,
        };
        trayIcon.DoubleClick += (s, e) => RestoreWindow();
    }

    private void TrayMenu_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        // ── Open Folder > FolderName > [apps from apps.json] ─────────────
        _apps = AppsStore.Load(); // Reload live from disk
        itemOpenFolder.DropDownItems.Clear();

        if (_paths.Count == 0)
        {
            itemOpenFolder.DropDownItems.Add(
                new ToolStripMenuItem("(no folders saved)") { Enabled = false });
        }
        else
        {
            foreach (var path in _paths)
            {
                var folderName = Path.GetFileName(path.TrimEnd('\\', '/'));
                if (string.IsNullOrEmpty(folderName)) folderName = path;

                // Parent = folder name
                var pathItem = new ToolStripMenuItem($"🗂  {folderName}") { ToolTipText = path };

                if (_apps.Count == 0)
                {
                    pathItem.DropDownItems.Add(
                        new ToolStripMenuItem("(no apps in apps.json)") { Enabled = false });
                }
                else
                {
                    // Children = one entry per app in apps.json
                    foreach (var app in _apps)
                    {
                        var appName = Path.GetFileName(app);
                        var appItem = new ToolStripMenuItem($"▶  {appName}") { ToolTipText = app };
                        var capturedPath = path;
                        var capturedApp  = app;
                        appItem.Click += (s, ev) => LaunchApp(capturedApp, capturedPath);
                        pathItem.DropDownItems.Add(appItem);
                    }
                }

                itemOpenFolder.DropDownItems.Add(pathItem);
            }
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  BUTTON HANDLERS
    // ══════════════════════════════════════════════════════════════════════════
    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description      = "Select a folder to add",
            ShowNewFolderButton = false,
            RootFolder       = Environment.SpecialFolder.MyComputer,
        };

        if (dlg.ShowDialog() == DialogResult.OK)
        {
            var selected = dlg.SelectedPath;
            if (!_paths.Contains(selected, StringComparer.OrdinalIgnoreCase))
            {
                _paths.Add(selected);
                folderPanel.Controls.Add(MakeFolderCard(selected));
                UpdateCount();
                SetStatus($"Added: {selected}");
            }
            else
            {
                SetStatus("Folder already in list.");
            }
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        PathStore.Save(_paths);
        SetStatus($"✔  Saved {_paths.Count} path(s) to paths.json");
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        if (_paths.Count == 0) return;
        var confirm = MessageBox.Show(
            "Clear all folders from the list?", "Confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm == DialogResult.Yes)
        {
            _paths.Clear();
            folderPanel.Controls.Clear();
            UpdateCount();
            SetStatus("List cleared.");
        }
    }

    private void BtnApps_Click(object? sender, EventArgs e)
    {
        using var dlg = new AppsForm(_apps);
        dlg.ShowDialog(this);

        // Refresh _apps and rebuild all cards so app buttons update live
        _apps = dlg.Result;
        folderPanel.SuspendLayout();
        folderPanel.Controls.Clear();
        foreach (var path in _paths)
            folderPanel.Controls.Add(MakeFolderCard(path));
        folderPanel.ResumeLayout();
        SetStatus($"Apps updated · {_apps.Count} app(s) configured.");
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  WINDOW BEHAVIOUR
    // ══════════════════════════════════════════════════════════════════════════
    private void MainForm_Resize(object? sender, EventArgs e)
    {
        if (WindowState == FormWindowState.Minimized)
        {
            Hide();
            trayIcon.ShowBalloonTip(1500, "Folder Manager",
                "Running in the system tray.", ToolTipIcon.Info);
        }
        else
        {
            ResizeCards();
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            WindowState = FormWindowState.Minimized;
            Hide();
        }
    }

    private void RestoreWindow()
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
        ResizeCards();
    }

    private void ExitApp()
    {
        trayIcon.Visible = false;
        Application.Exit();
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  HELPERS
    // ══════════════════════════════════════════════════════════════════════════
    private void LoadData()
    {
        _paths = PathStore.Load();
        _apps  = AppsStore.Load();

        folderPanel.SuspendLayout();
        foreach (var path in _paths)
            folderPanel.Controls.Add(MakeFolderCard(path));
        folderPanel.ResumeLayout();

        UpdateCount();
        SetStatus($"Loaded {_paths.Count} folder(s) · {_apps.Count} app(s) configured.");
    }

    private void UpdateCount()
    {
        lblCount.Text = $"{_paths.Count} folder{(_paths.Count == 1 ? "" : "s")}";
    }

    private void SetStatus(string msg) => lblStatus.Text = "  " + msg;

    private static void OpenFolder(string path)
    {
        if (Directory.Exists(path))
            Process.Start("explorer.exe", path);
        else
            MessageBox.Show($"Folder not found:\n{path}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static void LaunchApp(string appPath, string? folderPath = null)
    {
        try
        {
            var psi = new ProcessStartInfo(appPath)
            {
                UseShellExecute = true,
                Arguments       = folderPath != null ? $"\"{folderPath}\"" : string.Empty,
            };
            Process.Start(psi);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not launch:\n{appPath}\n\n{ex.Message}",
                "Launch Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static Icon CreateDefaultIcon()
    {
        using var bmp = new Bitmap(32, 32);
        using var g   = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(45, 110, 210));
        g.FillRectangle(Brushes.White, 7, 10, 18, 13);
        g.FillRectangle(new SolidBrush(Color.FromArgb(45, 110, 210)), 8, 11, 16, 11);
        return Icon.FromHandle(bmp.GetHicon());
    }
}
