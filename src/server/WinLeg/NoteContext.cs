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
			var envPort = Environment.GetEnvironmentVariable("WINLEG_PORT");
			if (!int.TryParse(envPort, out port)) port = 18765;
			var envToken = Environment.GetEnvironmentVariable("WINLEG_TOKEN");
			_server = new AgentServer(port, envToken ?? "winleg");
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