using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
// ReSharper disable UseObjectOrCollectionInitializer

// ReSharper disable UnusedMember.Global

namespace WinLeg.Net
{
    public sealed class FtpServer : IDisposable
    {
        private readonly int _port;
        private TcpListener _listener;
        private Thread _acceptThread;
        private volatile bool _running;

        internal Queue<int> DataPorts;

        public FtpServer(int port, int[] datP, string root, string user = null, string password = null)
        {
            _port = port;
            DataPorts = new Queue<int>(datP);
            Root = root;
            User = user;
            Password = password;
        }

        public string Root { get; private set; }
        public string User { get; private set; }
        public string Password { get; private set; }
        public EndPoint Endpoint => _running ? _listener.LocalEndpoint : null;

        public void Start()
        {
            var addr = IPAddress.Any;
            _listener = new TcpListener(addr, _port);
            _listener.Start();
            _running = true;
            _acceptThread = new Thread(AcceptLoop);
            _acceptThread.IsBackground = true;
            _acceptThread.Start();
        }

        public void Stop()
        {
            _running = false;
            try
            {
                if (_listener != null)
                {
                    _listener.Stop();
                }
            }
            catch (SocketException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
        }

        public void Dispose()
        {
            Stop();
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                TcpClient client;
                try
                {
                    client = _listener.AcceptTcpClient();
                }
                catch (SocketException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (InvalidOperationException)
                {
                    break;
                }
                var thread = new Thread(() => HandleClient(client));
                thread.IsBackground = true;
                thread.Start();
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                using (client)
                {
                    var session = new FtpSession(this, client);
                    session.Run();
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("FunFtp client error: " + ex.Message);
            }
        }
    }
}