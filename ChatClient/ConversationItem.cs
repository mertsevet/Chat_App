using System.ComponentModel;

namespace ChatClient;

public class ConversationItem : UserControl
{
    private readonly Panel _avatar;
    private readonly Label _lblTitle;
    private readonly Label _lblSubtitle;
    private readonly Label _lblTime;
    private readonly Label _badge;

    private bool _selected;
    private int _unread;

    [Browsable(true)]
    [DefaultValue("")]
    public string Title
    {
        get => _lblTitle.Text;
        set => _lblTitle.Text = value;
    }

    [Browsable(true)]
    [DefaultValue("")]
    public string Subtitle
    {
        get => _lblSubtitle.Text;
        set => _lblSubtitle.Text = value;
    }

    [Browsable(true)]
    [DefaultValue("")]
    public string Time
    {
        get => _lblTime.Text;
        set => _lblTime.Text = value;
    }

    [Browsable(true)]
    [DefaultValue(false)]
    public bool Selected
    {
        get => _selected;
        set { _selected = value; ApplyState(); }
    }

    public ConversationItem()
    {
        this.Height = 68;
        this.Padding = new Padding(12, 8, 12, 8);
        this.Margin = new Padding(0);
        this.Dock = DockStyle.Top;
        this.BackColor = Color.Transparent;

        _avatar = new Panel
        {
            Width = 40,
            Height = 40,
            BackColor = Color.FromArgb(100, 181, 246),
            Margin = new Padding(0),
            Left = 12,
            Top = 12
        };
        _avatar.Paint += (_, e) => e.Graphics.FillEllipse(new SolidBrush(_avatar.BackColor), 0, 0, _avatar.Width - 1, _avatar.Height - 1);

        _lblTitle = new Label
        {
            AutoSize = false,
            Left = 64,
            Top = 8,
            Width = 180,
            Height = 20,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(32, 33, 36),
            AutoEllipsis = true
        };

        _lblSubtitle = new Label
        {
            AutoSize = false,
            Left = 64,
            Top = 30,
            Width = 220,
            Height = 22,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(95, 99, 104),
            AutoEllipsis = true
        };

        _lblTime = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Top = 12,
            Left = this.Width - 60,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(95, 99, 104)
        };
        this.Resize += (_, __) => { _lblTime.Left = this.Width - _lblTime.Width - 12; UpdateTextWidths(); };

        _badge = new Label
        {
            AutoSize = false,
            Width = 22,
            Height = 18,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(52, 168, 83),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            Top = 32,
            Left = this.Width - 34,
            Visible = false
        };
        _badge.Paint += (_, e) => e.Graphics.FillEllipse(new SolidBrush(_badge.BackColor), 0, 0, _badge.Width - 1, _badge.Height - 1);
        this.Resize += (_, __) => _badge.Left = this.Width - _badge.Width - 12;

        this.Controls.Add(_avatar);
        this.Controls.Add(_lblTitle);
        this.Controls.Add(_lblSubtitle);
        this.Controls.Add(_lblTime);
        this.Controls.Add(_badge);

        this.Cursor = Cursors.Hand;
        this.MouseEnter += (_, __) => { if (!Selected) this.BackColor = Color.FromArgb(238, 242, 246); };
        this.MouseLeave += (_, __) => { if (!Selected) this.BackColor = Color.Transparent; };
        this.Click += (_, __) => { Selected = true; OnSelected?.Invoke(this, EventArgs.Empty); };
        foreach (Control c in this.Controls) c.Click += (_, __) => this.OnClick(EventArgs.Empty);

        UpdateTextWidths();
    }

    public event EventHandler? OnSelected;

    private void ApplyState()
    {
        this.BackColor = Selected ? Color.FromArgb(225, 235, 245) : Color.Transparent;
    }

    [Browsable(true)]
    [DefaultValue(0)]
    public int UnreadCount
    {
        get => _unread;
        set
        {
            _unread = value;
            _badge.Text = _unread.ToString();
            _badge.Visible = _unread > 0;
        }
    }

    private void UpdateTextWidths()
    {
        int rightPadding = 12;
        int leftStart = 64;
        int availableRight = Math.Min(_lblTime.Left, _badge.Visible ? _badge.Left : this.Width - rightPadding);
        int maxWidth = Math.Max(100, availableRight - leftStart - 8);
        _lblTitle.Width = maxWidth;
        _lblSubtitle.Width = maxWidth;
    }
}


