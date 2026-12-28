using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

// ReSharper disable LocalizableElement

namespace WinLeg
{
	public sealed class NoteIcon
	{
		private NotifyIcon notifyIcon;
		private ContextMenu notificationMenu;

		public NoteIcon()
		{
			notifyIcon = new NotifyIcon();
			notificationMenu = new ContextMenu(InitializeMenu());

			notifyIcon.DoubleClick += IconDoubleClick;
			var resources = new ComponentResourceManager(typeof(NoteIcon));
			notifyIcon.Icon = (Icon)resources.GetObject("$this.Icon");
			notifyIcon.ContextMenu = notificationMenu;
		}

		private MenuItem[] InitializeMenu()
		{
			var menu = new MenuItem[]
			{
				new MenuItem("About", menuAboutClick),
				new MenuItem("Exit", menuExitClick)
			};
			return menu;
		}

		private void menuAboutClick(object sender, EventArgs e)
		{
			MessageBox.Show("About This Application");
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