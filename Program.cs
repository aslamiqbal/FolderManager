using System;
using System.Windows.Forms;

using FolderManager.Forms;

namespace FolderManager;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}