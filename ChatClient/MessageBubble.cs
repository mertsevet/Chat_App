using System.ComponentModel;

namespace ChatClient;

public class MessageBubble : UserControl
{
    private readonly Label _lblText;
    private readonly Label _lblMeta;

    private bool _isOwn;
    private string _sender = string.Empty;
    private string _message = string.Empty;
    private string _time = string.Empty;

    [Browsable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [DefaultValue(false)]
    public bool IsOwn
    {
        get => _isOwn;
        set { _isOwn = value; ApplyStyle(); }
    }

    [Browsable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [DefaultValue("")]
    public string Sender
    {
        get => _sender;
        set { _sender = value; UpdateMeta(); }
    }

    [Browsable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [DefaultValue("")]
    public string Message
    {
        get => _message;
        set { _message = value; _lblText.Text = value; AutoSizeHeight(); }
    }

    [Browsable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [DefaultValue("")]
    public string Time
    {
        get => _time;
        set { _time = value; UpdateMeta(); }
    }

    public MessageBubble()
    {
        this.Padding = new Padding(12);
        this.Margin = new Padding(8);
        this.BackColor = Color.FromArgb(240, 244, 248);
        this.AutoSize = true;
        this.MaximumSize = new Size(560, 0);

        _lblText = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(520, 0),
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.Black,
        };

        _lblMeta = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8F),
            ForeColor = Color.DimGray,
            Margin = new Padding(0, 6, 0, 0)
        };

        this.Controls.Add(_lblText);
        this.Controls.Add(_lblMeta);
        this.Resize += (_, __) => AutoSizeHeight();
        ApplyStyle();
    }

    private void UpdateMeta()
    {
        _lblMeta.Text = string.IsNullOrEmpty(_sender) ? _time : $"{_sender} • {_time}";
    }

    private void ApplyStyle()
    {
        if (_isOwn)
        {
            this.BackColor = Color.FromArgb(209, 232, 255); // own bubble blue
            this.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        }
        else
        {
            this.BackColor = Color.FromArgb(240, 244, 248); // others gray
            this.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        }
        this.BorderStyle = BorderStyle.None;
        this.Region = System.Drawing.Region.FromHrgn(
            NativeMethods.CreateRoundRectRgn(0, 0, this.Width, this.Height, 18, 18));
    }

    private void AutoSizeHeight()
    {
        this.Region = System.Drawing.Region.FromHrgn(
            NativeMethods.CreateRoundRectRgn(0, 0, this.Width, this.Height, 18, 18));
    }

    private static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("gdi32.dll", SetLastError = true)]
        public static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);
    }
}


