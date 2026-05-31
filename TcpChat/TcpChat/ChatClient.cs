/*
 * ChatClient.cs
 * Клієнтська частина TCP чату
 */

using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace TcpChat
{
    public class ChatClient
    {
        private TcpClient      _client;
        private NetworkStream  _stream;
        private Thread         _receiveThread;
        private volatile bool  _connected;

        public string UserName { get; private set; }

        // Подія: отримано повідомлення (для виведення у UI)
        public event Action<string> OnMessage;
        // Подія: з'єднання розірвано
        public event Action<string> OnDisconnected;

        public bool IsConnected => _connected;

        // ── Підключитися до сервера ─────────────────────────────
        public void Connect(string host, int port, string userName)
        {
            UserName = userName;
            _client  = new TcpClient();
            _client.Connect(host, port);
            _stream   = _client.GetStream();
            _connected = true;

            // Перше повідомлення = ім'я
            SendRaw(userName);

            // Потік прийому
            _receiveThread = new Thread(ReceiveLoop)
            { IsBackground = true, Name = "ChatReceive" };
            _receiveThread.Start();
        }

        // ── Надіслати повідомлення ─────────────────────────────
        public void Send(string message)
        {
            if (!_connected) return;
            SendRaw(message);
        }

        private void SendRaw(string text)
        {
            byte[] data = Encoding.Unicode.GetBytes(text);
            _stream.Write(data, 0, data.Length);
        }

        // ── Цикл прийому ───────────────────────────────────────
        private void ReceiveLoop()
        {
            var buf = new byte[1024];
            var sb  = new StringBuilder();
            try
            {
                while (_connected)
                {
                    sb.Clear();
                    int bytes;
                    do
                    {
                        bytes = _stream.Read(buf, 0, buf.Length);
                        if (bytes == 0) throw new Exception("З'єднання закрито сервером");
                        sb.Append(Encoding.Unicode.GetString(buf, 0, bytes));
                    }
                    while (_stream.DataAvailable);

                    OnMessage?.Invoke(sb.ToString());
                }
            }
            catch (Exception ex)
            {
                if (_connected)
                    OnDisconnected?.Invoke("Від'єднано: " + ex.Message);
                _connected = false;
            }
        }

        // ── Від'єднатися ────────────────────────────────────────
        public void Disconnect()
        {
            _connected = false;
            try { _stream?.Close(); } catch { }
            try { _client?.Close(); } catch { }
        }
    }
}
