using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WinLeg.Lib;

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
			MessageBox.Show("WinLeg 1.0", "Info",
				MessageBoxButtons.OK, MessageBoxIcon.Information);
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