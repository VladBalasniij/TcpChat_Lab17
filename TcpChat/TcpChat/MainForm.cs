/*
 * Лабораторна робота №17 — Мережеве програмування .NET (TCP)
 * MainForm.cs — Windows Forms чат
 *
 * Одна форма містить обидві вкладки: Сервер і Клієнт.
 * Можна запустити сервер і підключити клієнта в одному вікні,
 * або відкрити кілька екземплярів програми для тестування чату.
 */

using System;
using System.Drawing;
using System.Windows.Forms;

namespace TcpChat
{
    public partial class MainForm : Form
    {
        private ChatServer _server;
        private ChatClient _client;

        // Таймер для оновлення кількості клієнтів
        private Timer _timer;

        public MainForm()
        {
            InitializeComponent();
            _timer = new Timer { Interval = 1000 };
            _timer.Tick += (s, e) => UpdateServerStatus();
            _timer.Start();
        }

        // ════════════════════════════════════════════════════════
        //  ВКЛАДКА СЕРВЕР
        // ════════════════════════════════════════════════════════

        private void btnStartServer_Click(object sender, EventArgs e)
        {
            if (_server != null && _server.IsRunning)
            {
                // Зупинити
                _server.Stop();
                _server = null;
                btnStartServer.Text      = "▶ Запустити сервер";
                btnStartServer.BackColor = Color.FromArgb(0, 140, 70);
                AppendServer("Сервер зупинено.");
                return;
            }

            if (!int.TryParse(txtServerPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Невірний порт!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _server = new ChatServer();
            _server.OnLog += msg => SafeInvoke(() => AppendServer(msg));

            try
            {
                _server.Start(port);
                btnStartServer.Text      = "⏹ Зупинити сервер";
                btnStartServer.BackColor = Color.FromArgb(180, 30, 30);
                AppendServer($"✅ Сервер запущено на порту {port}. Очікуємо підключень…");
            }
            catch (Exception ex)
            {
                _server = null;
                MessageBox.Show("Помилка запуску сервера:\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearServerLog_Click(object sender, EventArgs e) =>
            rtbServerLog.Clear();

        private void AppendServer(string msg)
        {
            string line = $"[{DateTime.Now:HH:mm:ss}] {msg}";
            rtbServerLog.AppendText(line + "\r\n");
            rtbServerLog.ScrollToCaret();
        }

        private void UpdateServerStatus()
        {
            if (_server != null && _server.IsRunning)
                lblClients.Text = $"Підключено клієнтів: {_server.ClientCount}";
            else
                lblClients.Text = "Сервер не запущено";
        }

        // ════════════════════════════════════════════════════════
        //  ВКЛАДКА КЛІЄНТ
        // ════════════════════════════════════════════════════════

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (_client != null && _client.IsConnected)
            {
                // Від'єднатися
                _client.Disconnect();
                _client = null;
                SetClientConnected(false);
                AppendChat("🔴 Від'єднано від сервера.");
                return;
            }

            string name = txtUserName.Text.Trim();
            string host = txtHost.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введіть ім'я!", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtClientPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Невірний порт!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _client = new ChatClient();
            _client.OnMessage     += msg  => SafeInvoke(() => AppendChat(msg));
            _client.OnDisconnected += msg => SafeInvoke(() =>
            {
                AppendChat("🔴 " + msg);
                SetClientConnected(false);
                _client = null;
            });

            try
            {
                _client.Connect(host, port, name);
                SetClientConnected(true);
                AppendChat($"🟢 Підключено до {host}:{port} як «{name}»");
            }
            catch (Exception ex)
            {
                _client = null;
                MessageBox.Show("Не вдалось підключитися:\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSend_Click(object sender, EventArgs e) => SendMessage();

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // без звуку
                SendMessage();
            }
        }

        private void SendMessage()
        {
            if (_client == null || !_client.IsConnected)
            {
                MessageBox.Show("Не підключено до сервера!", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string msg = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;

            // Показуємо власне повідомлення у чаті
            AppendChatOwn($"Ви: {msg}");
            _client.Send(msg);
            txtMessage.Clear();
            txtMessage.Focus();
        }

        private void btnClearChat_Click(object sender, EventArgs e) =>
            rtbChat.Clear();

        // ── Вивести чужє повідомлення ──────────────────────────
        private void AppendChat(string msg)
        {
            rtbChat.SelectionColor = Color.FromArgb(30, 90, 200);
            rtbChat.SelectionFont  = new Font(rtbChat.Font, FontStyle.Regular);
            rtbChat.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\n");
            rtbChat.ScrollToCaret();
        }

        // ── Вивести власне повідомлення ────────────────────────
        private void AppendChatOwn(string msg)
        {
            rtbChat.SelectionColor = Color.FromArgb(0, 130, 60);
            rtbChat.SelectionFont  = new Font(rtbChat.Font, FontStyle.Bold);
            rtbChat.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\n");
            rtbChat.SelectionColor = rtbChat.ForeColor;
            rtbChat.ScrollToCaret();
        }

        // ── Стан кнопок при підключенні/відключенні ─────────────
        private void SetClientConnected(bool connected)
        {
            btnConnect.Text      = connected ? "🔌 Від'єднатися" : "🔗 Підключитися";
            btnConnect.BackColor = connected
                ? Color.FromArgb(180, 30, 30)
                : Color.FromArgb(0, 140, 70);
            btnSend.Enabled     = connected;
            txtMessage.Enabled  = connected;
            txtUserName.Enabled = !connected;
            txtHost.Enabled     = !connected;
            txtClientPort.Enabled = !connected;
            lblConnStatus.Text  = connected ? "🟢 Підключено" : "🔴 Відключено";
            lblConnStatus.ForeColor = connected ? Color.Green : Color.Red;
        }

        // ── Thread-safe виклик UI ──────────────────────────────
        private void SafeInvoke(Action a)
        {
            if (InvokeRequired) Invoke(a);
            else a();
        }

        // ── Закриття форми ──────────────────────────────────────
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _timer?.Stop();
            _client?.Disconnect();
            _server?.Stop();
        }
    }
}
