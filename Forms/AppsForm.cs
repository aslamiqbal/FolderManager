using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FolderManager.Stores;

namespace FolderManager.Forms;

/// <summary>
/// Dialog for managing the apps in apps.json.
/// </summary>
public partial class AppsForm : Form
{
    private List<string> _apps;

    public AppsForm(List<string> apps)
    {
        _apps = new List<string>(apps);
        InitializeComponents();
        RefreshList();
    }

    /// <summary>Returns the updated app list after the dialog closes.</summary>
    public List<string> Result => _apps;

    private void RefreshList()
    {
        listBox.Items.Clear();
        foreach (var app in _apps)
            listBox.Items.Add(app);
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title       = "Select an executable",
            Filter      = "Executables (*.exe)|*.exe|All files (*.*)|*.*",
            Multiselect = true,
        };

        if (ofd.ShowDialog() == DialogResult.OK)
        {
            foreach (var file in ofd.FileNames)
            {
                if (!_apps.Contains(file, StringComparer.OrdinalIgnoreCase))
                {
                    _apps.Add(file);
                    listBox.Items.Add(file);
                }
            }
        }
    }

    private void BtnRemove_Click(object? sender, EventArgs e)
    {
        if (listBox.SelectedIndex < 0) return;
        var selected = listBox.SelectedItem?.ToString();
        if (selected != null)
        {
            _apps.Remove(selected);
            listBox.Items.Remove(selected);
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        AppsStore.Save(_apps);
        MessageBox.Show("apps.json saved!", "Saved",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
