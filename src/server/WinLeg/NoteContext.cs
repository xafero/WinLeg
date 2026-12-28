using System;
using System.Windows.Forms;

// ReSharper disable UseObjectOrCollectionInitializer

namespace WinLeg
{
	internal sealed class NoteContext : ApplicationContext
	{
		private readonly NoteIcon _obj;
		private readonly AgentServer _server;

		public NoteContext()
		{
			_obj = new NoteIcon();
			_obj.noteIcon.Visible = true;

			int port;
			if (!int.TryParse(Environment.GetEnvironmentVariable("WINLEG_PORT"), out port))
			{
				port = 18765;
			}
			_server = new AgentServer(port, Environment.GetEnvironmentVariable("WINLEG_TOKEN") ?? "winleg");
			_server.Start();
		}

		protected override void Dispose(bool disposing)
		{
			_server.Dispose();
			_obj.noteIcon.Dispose();
			base.Dispose(disposing);
		}
	}
}