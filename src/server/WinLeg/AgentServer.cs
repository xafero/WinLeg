using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using WinLeg.Common;
using WinLeg.Lib;

// ReSharper disable LocalizableElement

namespace WinLeg
{
    internal sealed class AgentServer : IDisposable
    {
        private readonly int _port;
        private readonly string _token;
        private TcpListener _listener;
        private Thread _acceptThread;
        private volatile bool _running;

        public AgentServer(int port, string token)
        {
            _port = port;
            _token = token;
        }

        public bool IsRunning
        {
            get { return _running; }
        }

        public void Start()
        {
            _listener = new TcpListener(IPAddress.Any, _port);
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
                if (_listener != null) _listener.Stop();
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

                var t = new Thread(delegate() { HandleClient(client); });
                t.IsBackground = true;
                t.Start();
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                using (client)
                {
                    client.Client.ReceiveTimeout = 10000;
                    using (var stream = client.GetStream())
                    using (var reader = new StreamReader(stream, Encoding.UTF8))
                    using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                    {
                        writer.AutoFlush = true;

                        // First message must be auth.
                        var authLine = reader.ReadLine();
                        if (authLine == null) return;
                        var auth = Parse(authLine);
                        if (auth == null || auth.Method != Methods.Auth)
                        {
                            Send(writer, new Response { Id = auth != null ? auth.Id : 0, Error = new Error { Code = 401, Message = "authentication required" } });
                            return;
                        }
                        var authParams = auth.Params != null ? auth.Params.ToObject<AuthParams>() : null;
                        if (authParams == null || !TokensEqual(authParams.Token, _token))
                        {
                            Send(writer, new Response { Id = auth.Id, Error = new Error { Code = 401, Message = "unauthorized" } });
                            return;
                        }
                        Send(writer, new Response { Id = auth.Id, Result = true });
                        client.Client.ReceiveTimeout = 0;

                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            var request = Parse(line);
                            if (request == null)
                            {
                                Send(writer, new Response { Id = 0, Error = new Error { Code = 400, Message = "invalid JSON" } });
                                continue;
                            }
                            if (request.Method == Methods.Quit) break;
                            Send(writer, Dispatch(request));
                        }
                    }
                }
            }
            catch (IOException)
            {
            }
            catch (SocketException)
            {
            }
        }

        private static Request Parse(string line)
        {
            try
            {
                return JsonTool.Read<Request>(line);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static void Send(StreamWriter writer, Response response)
        {
            writer.WriteLine(JsonTool.Write(response));
        }

        private static Response Dispatch(Request request)
        {
            try
            {
                switch (request.Method)
                {
                    case Methods.Ping:
                        return Ok(request, "pong");
                    case Methods.SystemInfo:
                        return Ok(request, SystemInfo.Get());
                    case Methods.ListWindows:
                        return Ok(request, User32.ListWindows());
                    case Methods.Screenshot:
                        var p = request.Params != null ? request.Params.ToObject<ScreenshotParams>() : null;
                        return Ok(request, Screenshot.Capture(p != null ? p.MaxWidth : null));
                    default:
                        return new Response { Id = request.Id, Error = new Error { Code = 400, Message = "unknown method: " + request.Method } };
                }
            }
            catch (Exception ex)
            {
                return new Response { Id = request.Id, Error = new Error { Code = 500, Message = ex.Message } };
            }
        }

        private static Response Ok(Request request, object result)
        {
            return new Response { Id = request.Id, Result = result };
        }

        private static bool TokensEqual(string supplied, string expected)
        {
            if (supplied == null || expected == null) return false;
            if (supplied.Length != expected.Length) return false;
            int diff = 0;
            for (int i = 0; i < supplied.Length; i++)
            {
                diff |= supplied[i] ^ expected[i];
            }
            return diff == 0;
        }
    }
}
