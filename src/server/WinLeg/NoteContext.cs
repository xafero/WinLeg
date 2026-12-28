using System.Windows.Forms;

// ReSharper disable UseObjectOrCollectionInitializer

namespace WinLeg
{
	internal sealed class NoteContext : ApplicationContext
	{
		private readonly NoteIcon _obj;

		public NoteContext()
		{
			_obj = new NoteIcon();
			_obj.notifyIcon.Visible = true;
		}

		protected override void Dispose(bool disposing)
		{
			_obj.notifyIcon.Dispose();
			base.Dispose(disposing);
		}
	}
}