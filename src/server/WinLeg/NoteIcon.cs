using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using WinLeg.Lib;

// ReSharper disable InconsistentNaming
// ReSharper disable ArrangeObjectCreationWhenTypeEvident
// ReSharper disable RedundantExplicitArrayCreation
// ReSharper disable LocalizableElement

namespace WinLeg
{
	public sealed class NoteIcon
	{
		internal NotifyIcon noteIcon;
		private ContextMenuStrip noteMenu;

		public NoteIcon()
		{
			noteIcon = new NotifyIcon();
			noteMenu = new ContextMenuStrip();
			noteMenu.Items.AddRange(InitializeMenu());

			noteIcon.DoubleClick += IconDoubleClick;
			var ico = ResTool.GetStream(typeof(NoteIcon), "Resources", "app.ico");
			noteIcon.Icon = new Icon(ico);
			noteIcon.ContextMenuStrip = noteMenu;
		}

		private ToolStripItem[] InitializeMenu()
		{
			var menu = new ToolStripMenuItem[]
			{
				new ToolStripMenuItem("About", null, menuAboutClick),
				new ToolStripMenuItem("Exit", null, menuExitClick)
			};
			return menu;
		}

		private void menuAboutClick(object sender, EventArgs e)
		{
			var asm = typeof(NoteIcon).Assembly;
			var info = asm
				.GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false)
				.OfType<AssemblyInformationalVersionAttribute>()
				.FirstOrDefault();
			var version = info != null ? info.InformationalVersion : "1.0";
			var text = "WinLeg " + version;
			var plus = version.IndexOf('+');
			if (plus >= 0)
			{
				var built = version.Substring(plus + 1);
				var dot = built.IndexOf('.');
				if (dot >= 0) built = built.Substring(0, dot);
				text = "WinLeg " + version.Substring(0, plus)
				                 + "\n[ " + built + " ]";
			}
			MessageBox.Show(text, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private void menuExitClick(object sender, EventArgs e)
		{
			Application.Exit();
		}

		private void IconDoubleClick(object sender, EventArgs e)
		{
			MessageBox.Show("The icon was double clicked");
		}
	}
}