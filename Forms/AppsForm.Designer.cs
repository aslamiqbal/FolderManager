using System.Drawing;
using System.Windows.Forms;

namespace FolderManager.Forms;

partial class AppsForm
{
    private ListBox listBox;
    private Button btnAdd;
    private Button btnRemove;
    private Button btnSave;
    private Button btnClose;
    private Label lblHint;

    private void InitializeComponents()
    {
        Text            = "Manage Apps";
        Size            = new Size(520, 400);
        MinimumSize     = new Size(400, 320);
        StartPosition   = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox     = false;
        MinimizeBox     = false;
        Font            = new Font("Segoe UI", 10f);
        BackColor       = Color.FromArgb(22, 22, 34);
        ForeColor       = Color.WhiteSmoke;

        var lblTitle = new Label
        {
            Text      = "⚙  Manage Open-With Apps",
            Dock      = DockStyle.Top,
            Height    = 44,
            Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 170, 255),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding   = new Padding(12, 0, 0, 0),
            BackColor = Color.FromArgb(16, 16, 28),
        };

        lblHint = new Label
        {
            Text      = "Enter executable name (e.g. notepad.exe) or full path.",
            Dock      = DockStyle.Top,
            Height    = 26,
            Font      = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(130, 130, 165),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding   = new Padding(12, 0, 0, 0),
            BackColor = Color.FromArgb(16, 16, 28),
        };

        listBox = new ListBox
        {
            Dock        = DockStyle.Fill,
            BackColor   = Color.FromArgb(32, 32, 48),
            ForeColor   = Color.WhiteSmoke,
            BorderStyle = BorderStyle.None,
            Font        = new Font("Segoe UI", 10f),
        };

        // Bottom button panel
        var bottomPanel = new Panel
        {
            Dock      = DockStyle.Bottom,
            Height    = 52,
            BackColor = Color.FromArgb(16, 16, 28),
            Padding   = new Padding(10, 8, 10, 8),
        };

        btnAdd    = MakeBtn("＋  Add App",   Color.FromArgb(45, 110, 210));
        btnRemove = MakeBtn("✕  Remove",     Color.FromArgb(140, 50, 50));
        btnSave   = MakeBtn("💾  Save",      Color.FromArgb(40, 150, 90));
        btnClose  = MakeBtn("✖  Close",      Color.FromArgb(70, 70, 90));

        btnAdd.Click    += BtnAdd_Click;
        btnRemove.Click += BtnRemove_Click;
        btnSave.Click   += BtnSave_Click;
        btnClose.Click  += (s, e) => Close();

        var flow = new FlowLayoutPanel
        {
            Dock          = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents  = false,
        };
        flow.Controls.AddRange(new Control[] { btnAdd, btnRemove, btnSave, btnClose });
        bottomPanel.Controls.Add(flow);

        Controls.Add(listBox);
        Controls.Add(bottomPanel);
        Controls.Add(lblHint);
        Controls.Add(lblTitle);
    }

    private static Button MakeBtn(string text, Color bg) => new Button
    {
        Text        = text,
        Height      = 34,
        AutoSize    = true,
        MinimumSize = new Size(100, 34),
        BackColor   = bg,
        ForeColor   = Color.White,
        FlatStyle   = FlatStyle.Flat,
        Font        = new Font("Segoe UI", 9f, FontStyle.Bold),
        Cursor      = Cursors.Hand,
        Margin      = new Padding(4, 0, 4, 0),
    };
}
