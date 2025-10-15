namespace ChatClient;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        messagesFlow = new FlowLayoutPanel();
        lstUsers = new ListBox();
        txtInput = new TextBox();
        btnSend = new Button();
        appBarr = new Panel();
        lblTitle = new Label();
        btnHeaderSearch = new Button();
        btnHeaderInfo = new Button();
        lblHost = new Label();
        txtHost = new TextBox();
        lblPort = new Label();
        txtPort = new TextBox();
        lblNick = new Label();
        txtNickname = new TextBox();
        btnConnect = new Button();
        btnDisconnect = new Button();
        sidebar = new Panel();
        lblUsersHeader = new Label();
        conversationsPanel = new Panel();
        convScroll = new Panel();
        conversationsHeader = new Panel();
        lblConvTitle = new Label();
        composer = new Panel();
        composerInner = new Panel();
        appBarr.SuspendLayout();
        sidebar.SuspendLayout();
        conversationsPanel.SuspendLayout();
        conversationsHeader.SuspendLayout();
        composer.SuspendLayout();
        composerInner.SuspendLayout();
        SuspendLayout();
        // 
        // messagesFlow
        // 
        messagesFlow.AutoScroll = true;
        messagesFlow.BackColor = Color.White;
        messagesFlow.Dock = DockStyle.Fill;
        messagesFlow.FlowDirection = FlowDirection.TopDown;
        messagesFlow.Location = new Point(300, 64);
        messagesFlow.Name = "messagesFlow";
        messagesFlow.Padding = new Padding(16);
        messagesFlow.Size = new Size(613, 603);
        messagesFlow.TabIndex = 0;
        messagesFlow.WrapContents = false;
        // 
        // lstUsers
        // 
        lstUsers.Dock = DockStyle.Fill;
        lstUsers.Location = new Point(0, 8);
        lstUsers.Name = "lstUsers";
        lstUsers.Size = new Size(240, 657);
        lstUsers.TabIndex = 0;
        // 
        // txtInput
        // 
        txtInput.Dock = DockStyle.Fill;
        txtInput.Location = new Point(0, 4);
        txtInput.Margin = new Padding(0);
        txtInput.Name = "txtInput";
        txtInput.Size = new Size(485, 31);
        txtInput.TabIndex = 0;
        txtInput.KeyDown += TxtInput_KeyDown;
        // 
        // btnSend
        // 
        btnSend.Dock = DockStyle.Right;
        btnSend.Location = new Point(485, 4);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(96, 30);
        btnSend.TabIndex = 1;
        btnSend.Text = "Gönder";
        btnSend.Click += BtnSend_Click;
        // 
        // appBarr
        // 
        appBarr.BackColor = Color.Navy;
        appBarr.Controls.Add(lblTitle);
        appBarr.Controls.Add(btnHeaderSearch);
        appBarr.Controls.Add(btnHeaderInfo);
        appBarr.Controls.Add(lblHost);
        appBarr.Controls.Add(txtHost);
        appBarr.Controls.Add(lblPort);
        appBarr.Controls.Add(txtPort);
        appBarr.Controls.Add(lblNick);
        appBarr.Controls.Add(txtNickname);
        appBarr.Controls.Add(btnConnect);
        appBarr.Controls.Add(btnDisconnect);
        appBarr.Dock = DockStyle.Top;
        appBarr.Location = new Point(0, 0);
        appBarr.Name = "appBarr";
        appBarr.Padding = new Padding(16, 12, 16, 8);
        appBarr.Size = new Size(1153, 64);
        appBarr.TabIndex = 4;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.BackColor = Color.Lavender;
        lblTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        lblTitle.ForeColor = Color.Blue;
        lblTitle.Location = new Point(16, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(91, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Sohbet";
        // 
        // btnHeaderSearch
        // 
        btnHeaderSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnHeaderSearch.FlatStyle = FlatStyle.System;
        btnHeaderSearch.Location = new Point(1773, 19);
        btnHeaderSearch.Name = "btnHeaderSearch";
        btnHeaderSearch.Size = new Size(60, 26);
        btnHeaderSearch.TabIndex = 1;
        btnHeaderSearch.Text = "Ara";
        // 
        // btnHeaderInfo
        // 
        btnHeaderInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnHeaderInfo.FlatStyle = FlatStyle.System;
        btnHeaderInfo.Location = new Point(1838, 19);
        btnHeaderInfo.Name = "btnHeaderInfo";
        btnHeaderInfo.Size = new Size(60, 26);
        btnHeaderInfo.TabIndex = 2;
        btnHeaderInfo.Text = "Bilgi";
        // 
        // lblHost
        // 
        lblHost.AutoSize = true;
        lblHost.BackColor = Color.AliceBlue;
        lblHost.ForeColor = Color.FromArgb(32, 33, 36);
        lblHost.Location = new Point(127, 24);
        lblHost.Name = "lblHost";
        lblHost.Size = new Size(50, 25);
        lblHost.TabIndex = 3;
        lblHost.Text = "Host";
        // 
        // txtHost
        // 
        txtHost.Location = new Point(183, 22);
        txtHost.Name = "txtHost";
        txtHost.Size = new Size(140, 31);
        txtHost.TabIndex = 4;
        txtHost.Text = "127.0.0.1";
        // 
        // lblPort
        // 
        lblPort.AutoSize = true;
        lblPort.BackColor = Color.AliceBlue;
        lblPort.ForeColor = Color.FromArgb(32, 33, 36);
        lblPort.Location = new Point(335, 24);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(44, 25);
        lblPort.TabIndex = 5;
        lblPort.Text = "Port";
        // 
        // txtPort
        // 
        txtPort.Location = new Point(385, 22);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(60, 31);
        txtPort.TabIndex = 6;
        txtPort.Text = "5000";
        // 
        // lblNick
        // 
        lblNick.AutoSize = true;
        lblNick.BackColor = Color.AliceBlue;
        lblNick.FlatStyle = FlatStyle.Flat;
        lblNick.ForeColor = Color.FromArgb(32, 33, 36);
        lblNick.Location = new Point(455, 24);
        lblNick.Name = "lblNick";
        lblNick.Size = new Size(46, 25);
        lblNick.TabIndex = 7;
        lblNick.Text = "Nick";
        // 
        // txtNickname
        // 
        txtNickname.Location = new Point(507, 22);
        txtNickname.Name = "txtNickname";
        txtNickname.PlaceholderText = "Takma ad";
        txtNickname.Size = new Size(140, 31);
        txtNickname.TabIndex = 8;
        // 
        // btnConnect
        // 
        btnConnect.BackColor = Color.DarkGreen;
        btnConnect.FlatStyle = FlatStyle.Flat;
        btnConnect.ForeColor = Color.ForestGreen;
        btnConnect.Location = new Point(709, 16);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(107, 42);
        btnConnect.TabIndex = 9;
        btnConnect.Text = "Bağlan";
        btnConnect.UseVisualStyleBackColor = false;
        btnConnect.Click += BtnConnect_Click;
        // 
        // btnDisconnect
        // 
        btnDisconnect.BackColor = Color.Maroon;
        btnDisconnect.Enabled = false;
        btnDisconnect.FlatStyle = FlatStyle.Flat;
        btnDisconnect.ForeColor = Color.Red;
        btnDisconnect.Location = new Point(820, 16);
        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Size = new Size(110, 42);
        btnDisconnect.TabIndex = 10;
        btnDisconnect.Text = "Kes";
        btnDisconnect.UseVisualStyleBackColor = false;
        btnDisconnect.Click += BtnDisconnect_Click;
        // 
        // sidebar
        // 
        sidebar.BackColor = Color.FromArgb(245, 246, 248);
        sidebar.Controls.Add(lstUsers);
        sidebar.Controls.Add(lblUsersHeader);
        sidebar.Dock = DockStyle.Right;
        sidebar.Location = new Point(913, 64);
        sidebar.Name = "sidebar";
        sidebar.Padding = new Padding(0, 8, 0, 8);
        sidebar.Size = new Size(240, 673);
        sidebar.TabIndex = 2;
        // 
        // lblUsersHeader
        // 
        lblUsersHeader.AutoSize = true;
        lblUsersHeader.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblUsersHeader.ForeColor = Color.FromArgb(60, 64, 67);
        lblUsersHeader.Location = new Point(12, 10);
        lblUsersHeader.Name = "lblUsersHeader";
        lblUsersHeader.Size = new Size(109, 28);
        lblUsersHeader.TabIndex = 1;
        lblUsersHeader.Text = "Kullanıcılar";
        // 
        // conversationsPanel
        // 
        conversationsPanel.BackColor = Color.FromArgb(250, 250, 250);
        conversationsPanel.Controls.Add(convScroll);
        conversationsPanel.Controls.Add(conversationsHeader);
        conversationsPanel.Dock = DockStyle.Left;
        conversationsPanel.Location = new Point(0, 64);
        conversationsPanel.Name = "conversationsPanel";
        conversationsPanel.Size = new Size(300, 673);
        conversationsPanel.TabIndex = 3;
        // 
        // convScroll
        // 
        convScroll.AutoScroll = true;
        convScroll.Dock = DockStyle.Fill;
        convScroll.Location = new Point(0, 52);
        convScroll.Name = "convScroll";
        convScroll.Size = new Size(300, 621);
        convScroll.TabIndex = 0;
        // 
        // conversationsHeader
        // 
        conversationsHeader.BackColor = Color.FromArgb(245, 246, 248);
        conversationsHeader.Controls.Add(lblConvTitle);
        conversationsHeader.Dock = DockStyle.Top;
        conversationsHeader.Location = new Point(0, 0);
        conversationsHeader.Name = "conversationsHeader";
        conversationsHeader.Padding = new Padding(16, 12, 16, 8);
        conversationsHeader.Size = new Size(300, 52);
        conversationsHeader.TabIndex = 1;
        // 
        // lblConvTitle
        // 
        lblConvTitle.AutoSize = true;
        lblConvTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        lblConvTitle.ForeColor = Color.FromArgb(60, 64, 67);
        lblConvTitle.Location = new Point(94, 12);
        lblConvTitle.Name = "lblConvTitle";
        lblConvTitle.Size = new Size(105, 30);
        lblConvTitle.TabIndex = 0;
        lblConvTitle.Text = "Sohbetler";
        // 
        // composer
        // 
        composer.BackColor = Color.FromArgb(250, 250, 252);
        composer.Controls.Add(composerInner);
        composer.Dock = DockStyle.Bottom;
        composer.Location = new Point(300, 667);
        composer.Name = "composer";
        composer.Padding = new Padding(16);
        composer.Size = new Size(613, 70);
        composer.TabIndex = 1;
        // 
        // composerInner
        // 
        composerInner.Controls.Add(txtInput);
        composerInner.Controls.Add(btnSend);
        composerInner.Dock = DockStyle.Fill;
        composerInner.Location = new Point(16, 16);
        composerInner.Name = "composerInner";
        composerInner.Padding = new Padding(0, 4, 0, 4);
        composerInner.Size = new Size(581, 38);
        composerInner.TabIndex = 0;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1153, 737);
        Controls.Add(messagesFlow);
        Controls.Add(composer);
        Controls.Add(sidebar);
        Controls.Add(conversationsPanel);
        Controls.Add(appBarr);
        MinimumSize = new Size(840, 520);
        Name = "Form1";
        Text = "Sohbet - ChatClient";
        appBarr.ResumeLayout(false);
        appBarr.PerformLayout();
        sidebar.ResumeLayout(false);
        sidebar.PerformLayout();
        conversationsPanel.ResumeLayout(false);
        conversationsHeader.ResumeLayout(false);
        conversationsHeader.PerformLayout();
        composer.ResumeLayout(false);
        composerInner.ResumeLayout(false);
        composerInner.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.FlowLayoutPanel messagesFlow;
    private System.Windows.Forms.ListBox lstUsers;
    private System.Windows.Forms.TextBox txtInput;
    private System.Windows.Forms.Button btnSend;
    private System.Windows.Forms.Panel appBarr;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Button btnHeaderSearch;
    private System.Windows.Forms.Button btnHeaderInfo;
    private System.Windows.Forms.TextBox txtHost;
    private System.Windows.Forms.TextBox txtPort;
    private System.Windows.Forms.TextBox txtNickname;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.Label lblHost;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.Label lblNick;
    private System.Windows.Forms.Panel sidebar;
    private System.Windows.Forms.Label lblUsersHeader;
    private System.Windows.Forms.Panel conversationsPanel;
    private System.Windows.Forms.Panel conversationsHeader;
    private System.Windows.Forms.Label lblConvTitle;
    private System.Windows.Forms.Panel convScroll;
    private System.Windows.Forms.Panel composer;
    private System.Windows.Forms.Panel composerInner;
}
