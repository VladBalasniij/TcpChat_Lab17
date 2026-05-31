/*
 * ChatServer.cs
 * Серверна частина TCP чату
 * Підтримує необмежену кількість клієнтів одночасно.
 * Кожен клієнт обробляється у своєму потоці (IsBackground=true).
 */

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace TcpChat
{
    // ── Один підключений клієнт ────────────────────────────────
    public class ClientObject
    {
        public string Id   { get; private set; }
        public NetworkStream Stream { get; private set; }

        private string       _userName;
        private TcpClient    _client;
        private ChatServer   _server;

        public ClientObject(TcpClient tcpClient, ChatServer server)
        {
            Id      = Guid.NewGuid().ToString();
            _client = tcpClient;
            _server = server;
            server.AddConnection(this);
        }

        // ── Головний цикл обробки клієнта ──────────────────────
        public void Process()
        {
            try
            {
                Stream = _client.GetStream();

                // перше повідомлення = ім'я користувача
                _userName = ReadMessage();
                string welcome = $"🟢 {_userName} приєднався до чату";
                _server.Log(welcome);
                _server.BroadcastMessage(welcome, Id);

                // головний цикл
                while (true)
                {
                    string msg;
                    try
                    {
                        msg = ReadMessage();
                        if (string.IsNullOrEmpty(msg)) continue;
                    }
                    catch
                    {
                        // клієнт від'єднався
                        string bye = $"🔴 {_userName} покинув чат";
                        _server.Log(bye);
                        _server.BroadcastMessage(bye, Id);
                        break;
                    }

                    string full = $"{_userName}: {msg}";
                    _server.Log(full);
                    _server.BroadcastMessage(full, Id);
                }
            }
            catch (Exception ex)
            {
                _server.Log("Помилка клієнта: " + ex.Message);
            }
            finally
            {
                _server.RemoveConnection(Id);
                Close();
            }
        }

        // ── Читання повідомлення з потоку ──────────────────────
        public string ReadMessage()
        {
            var sb    = new StringBuilder();
            var buf   = new byte[1024];
            int bytes;
            do
            {
                bytes = Stream.Read(buf, 0, buf.Length);
                sb.Append(Encoding.Unicode.GetString(buf, 0, bytes));
            }
            while (Stream.DataAvailable);
            return sb.ToString();
        }

        // ── Надіслати повідомлення цьому клієнту ───────────────
        public void SendMessage(string text)
        {
            byte[] data = Encoding.Unicode.GetBytes(text);
            Stream.Write(data, 0, data.Length);
        }

        public void Close()
        {
            Stream?.Close();
            _client?.Close();
        }
    }

    // ════════════════════════════════════════════════════════════
    //  Сервер
    // ════════════════════════════════════════════════════════════
    public class ChatServer
    {
        private TcpListener              _listener;
        private readonly List<ClientObject> _clients = new List<ClientObject>();
        private readonly object          _lock      = new object();
        private Thread                   _listenThread;
        private volatile bool            _running;

        // Подія для виведення логу у UI
        public event Action<string> OnLog;

        public bool IsRunning => _running;

        // ── Запустити сервер ────────────────────────────────────
        public void Start(int port)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            _running = true;
            Log($"Сервер запущено на порту {port}");

            _listenThread = new Thread(ListenLoop) { IsBackground = true, Name = "ServerListen" };
            _listenThread.Start();
        }

        // ── Зупинити сервер ─────────────────────────────────────
        public void Stop()
        {
            _running = false;
            try { _listener?.Stop(); } catch { }
            lock (_lock)
            {
                foreach (var c in _clients) try { c.Close(); } catch { }
                _clients.Clear();
            }
            Log("Сервер зупинено");
        }

        private void ListenLoop()
        {
            try
            {
                while (_running)
                {
                    TcpClient tcp = _listener.AcceptTcpClient();
                    var client = new ClientObject(tcp, this);
                    var t = new Thread(client.Process)
                    { IsBackground = true, Name = "Client_" + client.Id };
                    t.Start();
                }
            }
            catch (Exception ex)
            {
                if (_running) Log("Сервер: " + ex.Message);
            }
        }

        // ── Broadcast ───────────────────────────────────────────
        public void BroadcastMessage(string message, string senderId)
        {
            lock (_lock)
            {
                foreach (var c in _clients)
                {
                    if (c.Id == senderId) continue;
                    try { c.SendMessage(message); } catch { }
                }
            }
        }

        // ── Кількість клієнтів ──────────────────────────────────
        public int ClientCount
        {
            get { lock (_lock) return _clients.Count; }
        }

        public void AddConnection(ClientObject c)
        {
            lock (_lock) _clients.Add(c);
        }

        public void RemoveConnection(string id)
        {
            lock (_lock) _clients.RemoveAll(c => c.Id == id);
        }

        public void Log(string msg) => OnLog?.Invoke(msg);
    }
}
