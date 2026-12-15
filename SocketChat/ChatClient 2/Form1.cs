using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatClient_2
{
    public partial class Form1 : Form
    {
        TcpClient client;
        StreamReader reader;
        StreamWriter writer;
        Thread listenThread;

        public Form1()
        {
            InitializeComponent();
            btnSend.Enabled = false;
            txtServerIP.Text = "127.0.0.1";
            txtPort.Text = "5000";
            txtUsername.Text = "User" + new Random().Next(1000, 9999);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                client = new TcpClient(txtServerIP.Text.Trim(), int.Parse(txtPort.Text.Trim()));
                var stream = client.GetStream();
                reader = new StreamReader(stream, Encoding.UTF8);
                writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                // Opsiyonel: sunucuya kullanıcı katıldı bildirimi
                writer.WriteLine($"*** {txtUsername.Text} katıldı ***");

                listenThread = new Thread(Listen);
                listenThread.IsBackground = true;
                listenThread.Start();

                btnConnect.Enabled = false;
                btnSend.Enabled = true;
                AppendText("Sunucuya bağlandı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        private void SendMessage()
        {
            if (client == null || !client.Connected) return;
            var msg = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;

            try
            {
                writer.WriteLine($"[{txtUsername.Text}] {msg}");
                txtMessage.Clear();
                txtMessage.Focus();
            }
            catch (Exception ex)
            {
                AppendText("Gönderme hatası: " + ex.Message);
            }
        }

        private void Listen()
        {
            try
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    AppendText(line);
                }
            }
            catch (Exception ex)
            {
                AppendText("Dinleme hatası: " + ex.Message);
            }
            finally
            {
                Disconnect();
            }
        }

        private void AppendText(string text)
        {
            if (rtbChat.InvokeRequired)
            {
                rtbChat.Invoke(new Action<string>(AppendText), text);
                return;
            }
            rtbChat.AppendText(text + Environment.NewLine);
        }

        private void Disconnect()
        {
            try { writer?.WriteLine($"*** {txtUsername.Text} ayrıldı ***"); } catch { }
            try { client?.Close(); } catch { }

            this.Invoke((Action)(() =>
            {
                btnConnect.Enabled = true;
                btnSend.Enabled = false;
            }));
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try { writer?.WriteLine($"*** {txtUsername.Text} ayrıldı ***"); } catch { }
            try { client?.Close(); } catch { }
        }

        // Shortcut: Enter ile gönderme (opsiyonel)
        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendMessage();
            }
        }
    }
}
