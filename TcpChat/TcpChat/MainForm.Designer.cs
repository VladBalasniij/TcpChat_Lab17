namespace TcpChat
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1     = new System.Windows.Forms.TabControl();
            this.tabServer       = new System.Windows.Forms.TabPage();
            this.tabClient       = new System.Windows.Forms.TabPage();

            // Server tab controls
            this.pnlServerTop    = new System.Windows.Forms.Panel();
            this.lblServerPort   = new System.Windows.Forms.Label();
            this.txtServerPort   = new System.Windows.Forms.TextBox();
            this.btnStartServer  = new System.Windows.Forms.Button();
            this.lblClients      = new System.Windows.Forms.Label();
            this.rtbServerLog    = new System.Windows.Forms.RichTextBox();
            this.btnClearServerLog = new System.Windows.Forms.Button();

            // Client tab controls
            this.pnlClientTop    = new System.Windows.Forms.Panel();
            this.lblUserName     = new System.Windows.Forms.Label();
            this.txtUserName     = new System.Windows.Forms.TextBox();
            this.lblHost         = new System.Windows.Forms.Label();
            this.txtHost         = new System.Windows.Forms.TextBox();
            this.lblClientPort   = new System.Windows.Forms.Label();
            this.txtClientPort   = new System.Windows.Forms.TextBox();
            this.btnConnect      = new System.Windows.Forms.Button();
            this.lblConnStatus   = new System.Windows.Forms.Label();
            this.rtbChat         = new System.Windows.Forms.RichTextBox();
            this.pnlSend         = new System.Windows.Forms.Panel();
            this.txtMessage      = new System.Windows.Forms.TextBox();
            this.btnSend         = new System.Windows.Forms.Button();
            this.btnClearChat    = new System.Windows.Forms.Button();

            this.tabControl1.SuspendLayout();
            this.tabServer.SuspendLayout();
            this.tabClient.SuspendLayout();
            this.pnlServerTop.SuspendLayout();
            this.pnlClientTop.SuspendLayout();
            this.pnlSend.SuspendLayout();
            this.SuspendLayout();

            // ── tabControl1 ───────────────────────────────────────
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.tabControl1.Controls.AddRange(new System.Windows.Forms.TabPage[]
                { this.tabServer, this.tabClient });

            // ══════════════ TAB SERVER ════════════════════════════

            // pnlServerTop
            this.pnlServerTop.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlServerTop.Height    = 52;
            this.pnlServerTop.BackColor = System.Drawing.Color.FromArgb(37, 37, 42);
            this.pnlServerTop.Padding   = new System.Windows.Forms.Padding(6, 8, 6, 6);

            this.lblServerPort.Text      = "Порт:";
            this.lblServerPort.Left      = 8; this.lblServerPort.Top = 15;
            this.lblServerPort.AutoSize  = true;
            this.lblServerPort.ForeColor = System.Drawing.Color.White;

            this.txtServerPort.Text    = "8888";
            this.txtServerPort.Left    = 50; this.txtServerPort.Top = 12;
            this.txtServerPort.Width   = 70; this.txtServerPort.Height = 26;

            this.btnStartServer.Text      = "▶ Запустити сервер";
            this.btnStartServer.Left      = 132; this.btnStartServer.Top = 10;
            this.btnStartServer.Size      = new System.Drawing.Size(170, 30);
            this.btnStartServer.BackColor = System.Drawing.Color.FromArgb(0, 140, 70);
            this.btnStartServer.ForeColor = System.Drawing.Color.White;
            this.btnStartServer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartServer.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnStartServer.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnStartServer.Click    += new System.EventHandler(this.btnStartServer_Click);

            this.lblClients.Text      = "Сервер не запущено";
            this.lblClients.Left      = 315; this.lblClients.Top = 16;
            this.lblClients.AutoSize  = true;
            this.lblClients.ForeColor = System.Drawing.Color.LightGray;

            this.pnlServerTop.Controls.AddRange(new System.Windows.Forms.Control[]
                { lblServerPort, txtServerPort, btnStartServer, lblClients });

            // rtbServerLog
            this.rtbServerLog.Dock        = System.Windows.Forms.DockStyle.Fill;
            this.rtbServerLog.BackColor   = System.Drawing.Color.FromArgb(22, 22, 30);
            this.rtbServerLog.ForeColor   = System.Drawing.Color.FromArgb(180, 255, 180);
            this.rtbServerLog.Font        = new System.Drawing.Font("Consolas", 9.5f);
            this.rtbServerLog.ReadOnly    = true;
            this.rtbServerLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbServerLog.ScrollBars  = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            // btnClearServerLog
            this.btnClearServerLog.Text      = "🗑 Очистити лог";
            this.btnClearServerLog.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.btnClearServerLog.Height    = 28;
            this.btnClearServerLog.BackColor = System.Drawing.Color.FromArgb(60, 60, 70);
            this.btnClearServerLog.ForeColor = System.Drawing.Color.White;
            this.btnClearServerLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearServerLog.Click    += new System.EventHandler(this.btnClearServerLog_Click);

            this.tabServer.Text = "🖥  Сервер";
            this.tabServer.BackColor = System.Drawing.Color.FromArgb(28, 28, 35);
            this.tabServer.Controls.Add(this.rtbServerLog);
            this.tabServer.Controls.Add(this.btnClearServerLog);
            this.tabServer.Controls.Add(this.pnlServerTop);

            // ══════════════ TAB CLIENT ════════════════════════════

            // pnlClientTop
            this.pnlClientTop.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlClientTop.Height    = 56;
            this.pnlClientTop.BackColor = System.Drawing.Color.FromArgb(30, 60, 100);

            this.lblUserName.Text      = "Ім'я:";
            this.lblUserName.Left      = 8; this.lblUserName.Top = 17;
            this.lblUserName.AutoSize  = true;
            this.lblUserName.ForeColor = System.Drawing.Color.White;

            this.txtUserName.Text    = "Користувач";
            this.txtUserName.Left    = 45; this.txtUserName.Top = 14;
            this.txtUserName.Width   = 110;

            this.lblHost.Text      = "Хост:";
            this.lblHost.Left      = 168; this.lblHost.Top = 17;
            this.lblHost.AutoSize  = true;
            this.lblHost.ForeColor = System.Drawing.Color.White;

            this.txtHost.Text    = "127.0.0.1";
            this.txtHost.Left    = 205; this.txtHost.Top = 14;
            this.txtHost.Width   = 110;

            this.lblClientPort.Text      = "Порт:";
            this.lblClientPort.Left      = 325; this.lblClientPort.Top = 17;
            this.lblClientPort.AutoSize  = true;
            this.lblClientPort.ForeColor = System.Drawing.Color.White;

            this.txtClientPort.Text    = "8888";
            this.txtClientPort.Left    = 362; this.txtClientPort.Top = 14;
            this.txtClientPort.Width   = 65;

            this.btnConnect.Text      = "🔗 Підключитися";
            this.btnConnect.Left      = 440; this.btnConnect.Top = 12;
            this.btnConnect.Size      = new System.Drawing.Size(155, 30);
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(0, 140, 70);
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnConnect.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnConnect.Click    += new System.EventHandler(this.btnConnect_Click);

            this.lblConnStatus.Text      = "🔴 Відключено";
            this.lblConnStatus.Left      = 608; this.lblConnStatus.Top = 18;
            this.lblConnStatus.AutoSize  = true;
            this.lblConnStatus.ForeColor = System.Drawing.Color.Red;
            this.lblConnStatus.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);

            this.pnlClientTop.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblUserName, txtUserName, lblHost, txtHost,
                lblClientPort, txtClientPort, btnConnect, lblConnStatus
            });

            // rtbChat
            this.rtbChat.Dock        = System.Windows.Forms.DockStyle.Fill;
            this.rtbChat.BackColor   = System.Drawing.Color.FromArgb(24, 24, 32);
            this.rtbChat.ForeColor   = System.Drawing.Color.WhiteSmoke;
            this.rtbChat.Font        = new System.Drawing.Font("Segoe UI", 10.5f);
            this.rtbChat.ReadOnly    = true;
            this.rtbChat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbChat.ScrollBars  = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            // pnlSend
            this.pnlSend.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSend.Height    = 44;
            this.pnlSend.BackColor = System.Drawing.Color.FromArgb(37, 37, 48);
            this.pnlSend.Padding   = new System.Windows.Forms.Padding(6, 6, 6, 6);

            this.txtMessage.Left      = 6; this.txtMessage.Top = 8;
            this.txtMessage.Width     = 530; this.txtMessage.Height = 26;
            this.txtMessage.Font      = new System.Drawing.Font("Segoe UI", 10f);
            this.txtMessage.BackColor = System.Drawing.Color.FromArgb(55, 55, 65);
            this.txtMessage.ForeColor = System.Drawing.Color.White;
            this.txtMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMessage.Enabled   = false;
            this.txtMessage.KeyDown  += new System.Windows.Forms.KeyEventHandler(this.txtMessage_KeyDown);

            this.btnSend.Text      = "▶ Надіслати";
            this.btnSend.Left      = 546; this.btnSend.Top = 7;
            this.btnSend.Size      = new System.Drawing.Size(120, 28);
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnSend.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnSend.Enabled   = false;
            this.btnSend.Click    += new System.EventHandler(this.btnSend_Click);

            this.btnClearChat.Text      = "🗑";
            this.btnClearChat.Left      = 676; this.btnClearChat.Top = 7;
            this.btnClearChat.Size      = new System.Drawing.Size(36, 28);
            this.btnClearChat.BackColor = System.Drawing.Color.FromArgb(70, 70, 80);
            this.btnClearChat.ForeColor = System.Drawing.Color.White;
            this.btnClearChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearChat.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnClearChat.Click    += new System.EventHandler(this.btnClearChat_Click);

            this.pnlSend.Controls.AddRange(new System.Windows.Forms.Control[]
                { txtMessage, btnSend, btnClearChat });

            this.tabClient.Text      = "💬  Чат";
            this.tabClient.BackColor = System.Drawing.Color.FromArgb(24, 24, 32);
            this.tabClient.Controls.Add(this.rtbChat);
            this.tabClient.Controls.Add(this.pnlSend);
            this.tabClient.Controls.Add(this.pnlClientTop);

            // ── Form ──────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(750, 520);
            this.MinimumSize         = new System.Drawing.Size(650, 420);
            this.Text                = "TCP Чат — Лабораторна №17";
            this.Font                = new System.Drawing.Font("Segoe UI", 9f);
            this.BackColor           = System.Drawing.Color.FromArgb(28, 28, 35);
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.tabControl1);
            this.FormClosing        += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);

            this.tabControl1.ResumeLayout(false);
            this.tabServer.ResumeLayout(false);
            this.tabClient.ResumeLayout(false);
            this.pnlServerTop.ResumeLayout(false);
            this.pnlClientTop.ResumeLayout(false);
            this.pnlSend.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        // ── fields ────────────────────────────────────────────────
        private System.Windows.Forms.TabControl    tabControl1;
        private System.Windows.Forms.TabPage       tabServer, tabClient;
        private System.Windows.Forms.Panel         pnlServerTop, pnlClientTop, pnlSend;
        private System.Windows.Forms.Label         lblServerPort, lblClients;
        private System.Windows.Forms.Label         lblUserName, lblHost, lblClientPort, lblConnStatus;
        private System.Windows.Forms.TextBox       txtServerPort, txtUserName, txtHost, txtClientPort, txtMessage;
        private System.Windows.Forms.Button        btnStartServer, btnClearServerLog;
        private System.Windows.Forms.Button        btnConnect, btnSend, btnClearChat;
        private System.Windows.Forms.RichTextBox   rtbServerLog, rtbChat;
    }
}
