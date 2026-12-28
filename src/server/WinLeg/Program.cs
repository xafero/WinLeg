using System;
using System.Threading;
using System.Windows.Forms;

// ReSharper disable LocalizableElement

namespace WinLeg
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            const string name = "WinLeg";
            using var mtx = new Mutex(true, name, out var isFirstInstance);
            if (isFirstInstance)
            {
                var notificationIcon = new NoteIcon();
                notificationIcon.notifyIcon.Visible = true;
                Application.Run();
                notificationIcon.notifyIcon.Dispose();
            }
            else
            {
                MessageBox.Show("This application is already running!",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}