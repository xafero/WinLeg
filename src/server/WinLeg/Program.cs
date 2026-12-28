using System;
using System.Threading;
using System.Windows.Forms;

// ReSharper disable InlineOutVariableDeclaration
// ReSharper disable ConvertToUsingDeclaration
// ReSharper disable LocalizableElement

namespace WinLeg
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--update")
            {
                Updater.RunUpdateHelper(args);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool isFirstInstance;
            using (var mtx = new Mutex(true, "WinLeg", out isFirstInstance))
            {
                if (isFirstInstance)
                {
                    Application.Run(new NoteContext());
                }
                else
                {
                    MessageBox.Show("Application is running already!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
            }
        }
    }
}