using System.Net.Sockets;
using System.Text;

namespace ChatClient;

public partial class Form1 : Form
{
    private TcpClient? _client;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private CancellationTokenSource? _receiveLoopCts;

    public Form1()
    {
        InitializeComponent();
        this.AcceptButton = btnSend;
        this.FormClosing += (_, e) => Cleanup();
        ApplyLightTheme();
        SeedConversations();
    }

    private async void BtnConnect_Click(object? sender, EventArgs e)
    {
        if (_client != null)
        {
            return;
        }

        var host = txtHost.Text.Trim();
        if (!int.TryParse(txtPort.Text.Trim(), out var port))
        {
            MessageBox.Show("Geçersiz port", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        var nickname = txtNickname.Text.Trim();

        try
        {
            _client = new TcpClient();
            await _client.ConnectAsync(host, port);
            var stream = _client.GetStream();
            _reader = new StreamReader(stream, Encoding.UTF8);
            _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true, NewLine = "\n" };

            if (!string.IsNullOrWhiteSpace(nickname))
            {
                await _writer.WriteLineAsync($"NICK {nickname}");
            }

            _receiveLoopCts = new CancellationTokenSource();
            _ = Task.Run(() => ReceiveLoopAsync(_receiveLoopCts.Token));

            ToggleConnected(true);
            AppendSystemMessage("Sunucuya bağlandı.");
        }
        catch (Exception ex)
        {
            Cleanup();
            MessageBox.Show($"Bağlantı hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task ReceiveLoopAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested && _reader != null)
            {
                var line = await _reader.ReadLineAsync();
                if (line == null)
                {
                    break;
                }
                HandleIncomingLine(line);
            }
        }
        catch (IOException)
        {
            // connection closed
        }
        catch (Exception ex)
        {
            AppendSystemMessage($"Hata: {ex.Message}");
        }
        finally
        {
            this.BeginInvoke(new Action(() =>
            {
                AppendSystemMessage("Bağlantı kesildi.");
                ToggleConnected(false);
                Cleanup();
            }));
        }
    }

    private void HandleIncomingLine(string line)
    {
        if (line.StartsWith(":server:USERS "))
        {
            var csv = line.Substring(13);
            var users = csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            this.BeginInvoke(new Action(() =>
            {
                lstUsers.BeginUpdate();
                lstUsers.Items.Clear();
                foreach (var u in users) lstUsers.Items.Add(u);
                lstUsers.EndUpdate();
            }));
            return;
        }
        if (line.StartsWith(":server:WELCOME "))
        {
            var nick = line.Substring(16);
            AppendSystemMessage($"Hoş geldin {nick}");
            return;
        }
        if (line.StartsWith(":server:JOIN "))
        {
            var nick = line.Substring(13);
            AppendSystemMessage($"Katıldı: {nick}");
            return;
        }
        if (line.StartsWith(":server:LEAVE "))
        {
            var nick = line.Substring(14);
            AppendSystemMessage($"Ayrıldı: {nick}");
            return;
        }
        if (line.StartsWith(":server:NICK "))
        {
            var rest = line.Substring(13);
            AppendSystemMessage(rest);
            return;
        }
        if (line.StartsWith(":server:ERROR "))
        {
            var msg = line.Substring(14);
            AppendSystemMessage($"Hata: {msg}");
            return;
        }

        AppendMessage(line);
    }

    private void AppendMessage(string text)
    {
        var meta = ExtractMeta(text, out var content, out var sender);
        this.BeginInvoke(new Action(() =>
        {
            var bubble = new MessageBubble
            {
                Dock = DockStyle.Top,
                IsOwn = IsOwnSender(sender),
                Sender = sender,
                Time = meta,
                Message = content
            };
            messagesFlow.Controls.Add(bubble);
            messagesFlow.ScrollControlIntoView(bubble);

            // Increase unread on non-selected conversations (simple demo: first non-selected item)
            var convContainer = conversationsPanel.Controls[0] as Panel;
            if (convContainer != null)
            {
                foreach (Control c in convContainer.Controls)
                {
                    if (c is ConversationItem ci && !ci.Selected)
                    {
                        ci.UnreadCount += 1;
                        break;
                    }
                }
            }
        }));
    }

    private void AppendSystemMessage(string text)
    {
        this.BeginInvoke(new Action(() =>
        {
            var bubble = new MessageBubble
            {
                Dock = DockStyle.Top,
                IsOwn = false,
                Sender = "sistem",
                Time = DateTime.Now.ToString("HH:mm"),
                Message = text
            };
            messagesFlow.Controls.Add(bubble);
            messagesFlow.ScrollControlIntoView(bubble);
        }));
    }

    private async void BtnSend_Click(object? sender, EventArgs e)
    {
        await SendCurrentInputAsync();
    }

    private async void TxtInput_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            await SendCurrentInputAsync();
        }
    }

    private async Task SendCurrentInputAsync()
    {
        var text = txtInput.Text.Trim();
        if (string.IsNullOrEmpty(text) || _writer == null)
        {
            return;
        }
        try
        {
            await _writer.WriteLineAsync(text);
            txtInput.Clear();
        }
        catch (Exception ex)
        {
            AppendSystemMessage($"Gönderim hatası: {ex.Message}");
        }
    }

    private void BtnDisconnect_Click(object? sender, EventArgs e)
    {
        Cleanup();
        ToggleConnected(false);
    }

    private void ToggleConnected(bool connected)
    {
        btnConnect.Enabled = !connected;
        btnDisconnect.Enabled = connected;
        txtHost.Enabled = !connected;
        txtPort.Enabled = !connected;
        txtNickname.Enabled = !connected;
        txtInput.Enabled = connected;
        btnSend.Enabled = connected;
    }

    private void Cleanup()
    {
        try { _receiveLoopCts?.Cancel(); } catch { }
        try { _reader?.Dispose(); } catch { }
        try { _writer?.Dispose(); } catch { }
        try { _client?.Close(); } catch { }
        _receiveLoopCts = null;
        _reader = null;
        _writer = null;
        _client = null;
    }

    private string ExtractMeta(string raw, out string content, out string sender)
    {
        // Expected: [HH:mm] Nick: message
        sender = "";
        content = raw;
        try
        {
            var tsEnd = raw.IndexOf(']');
            if (raw.StartsWith("[") && tsEnd > 0 && raw.Length > tsEnd + 2)
            {
                var timestamp = raw.Substring(1, tsEnd - 1);
                var rest = raw.Substring(tsEnd + 2);
                var sep = rest.IndexOf(':');
                if (sep > 0)
                {
                    sender = rest.Substring(0, sep);
                    content = rest.Substring(sep + 2);
                }
                return timestamp;
            }
        }
        catch { }
        return DateTime.Now.ToString("HH:mm");
    }

    private bool IsOwnSender(string sender)
    {
        var nick = txtNickname.Text.Trim();
        return !string.IsNullOrWhiteSpace(nick) && string.Equals(nick, sender, StringComparison.OrdinalIgnoreCase);
    }

    private void ApplyLightTheme()
    {
        this.BackColor = Color.White;
        // app bar color is configured via Designer; no runtime override here
        sidebar.BackColor = Color.FromArgb(245, 246, 248);
        messagesFlow.BackColor = Color.White;
        foreach (Control c in messagesFlow.Controls)
        {
            if (c is MessageBubble b) b.Invalidate();
        }
    }

    private void SeedConversations()
    {
        var container = convScroll as Panel; // convScroll
        if (container == null) return;
        container.Controls.Clear();

        void Add(string title, string subtitle, string time, bool selected = false)
        {
            var item = new ConversationItem
            {
                Title = title,
                Subtitle = subtitle,
                Time = time,
                Selected = selected
            };
            item.OnSelected += (_, __) =>
            {
                foreach (Control c in container.Controls)
                {
                    if (c is ConversationItem ci)
                    {
                        ci.Selected = ReferenceEquals(ci, item);
                        if (ci.Selected) ci.UnreadCount = 0;
                    }
                }
            };
            container.Controls.Add(item);
            item.BringToFront();
        }

        Add("Genel", "Hoş geldiniz!", DateTime.Now.ToString("HH:mm"), true);
        Add("Sohbet 1", "Son mesaj önizleme...", "12:40");
        Add("Sohbet 2", "Bugün görüşelim mi?", "09:15");
    }
}
