namespace Cozmos.Chat
{
    partial class ChatForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            sidePanel = new Panel();
            newButton = new Button();
            sessionList = new ListBox();
            renameButton = new Button();
            deleteButton = new Button();
            cameraPicture = new PictureBox();
            volumeLabel = new Label();
            volumeBar = new TrackBar();
            connectButton = new Button();
            robotLabel = new Label();
            topPanel = new Panel();
            personalityLabel = new Label();
            personalityList = new ComboBox();
            personalitiesButton = new Button();
            settingsButton = new Button();
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            bottomPanel = new Panel();
            messageTextBox = new TextBox();
            sendButton = new Button();
            agentCheckBox = new CheckBox();
            statusLabel = new Label();
            drawTimer = new System.Windows.Forms.Timer(components);
            robotTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)cameraPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)volumeBar).BeginInit();
            SuspendLayout();
            // 
            // sidePanel
            // 
            sidePanel.Controls.Add(newButton);
            sidePanel.Controls.Add(sessionList);
            sidePanel.Controls.Add(renameButton);
            sidePanel.Controls.Add(deleteButton);
            sidePanel.Controls.Add(cameraPicture);
            sidePanel.Controls.Add(volumeLabel);
            sidePanel.Controls.Add(volumeBar);
            sidePanel.Controls.Add(connectButton);
            sidePanel.Controls.Add(robotLabel);
            sidePanel.Dock = DockStyle.Left;
            sidePanel.Location = new Point(0, 0);
            sidePanel.Name = "sidePanel";
            sidePanel.Size = new Size(230, 661);
            sidePanel.TabIndex = 2;
            // 
            // newButton
            // 
            newButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            newButton.Location = new Point(12, 8);
            newButton.Name = "newButton";
            newButton.Size = new Size(206, 32);
            newButton.TabIndex = 0;
            newButton.Text = "New chat";
            newButton.UseVisualStyleBackColor = true;
            newButton.Click += NewButton_Click;
            // 
            // sessionList
            // 
            sessionList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            sessionList.IntegralHeight = false;
            sessionList.ItemHeight = 15;
            sessionList.Location = new Point(12, 48);
            sessionList.Name = "sessionList";
            sessionList.Size = new Size(206, 326);
            sessionList.TabIndex = 1;
            sessionList.SelectedIndexChanged += SessionList_SelectedIndexChanged;
            // 
            // renameButton
            // 
            renameButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            renameButton.Location = new Point(12, 382);
            renameButton.Name = "renameButton";
            renameButton.Size = new Size(100, 32);
            renameButton.TabIndex = 2;
            renameButton.Text = "Rename...";
            renameButton.UseVisualStyleBackColor = true;
            renameButton.Click += RenameButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            deleteButton.Location = new Point(118, 382);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(100, 32);
            deleteButton.TabIndex = 3;
            deleteButton.Text = "Delete...";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += DeleteButton_Click;
            // 
            // cameraPicture
            // 
            cameraPicture.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cameraPicture.BackColor = Color.Black;
            cameraPicture.Location = new Point(12, 422);
            cameraPicture.Name = "cameraPicture";
            cameraPicture.Size = new Size(206, 155);
            cameraPicture.SizeMode = PictureBoxSizeMode.Zoom;
            cameraPicture.TabStop = false;
            // 
            // volumeLabel
            // 
            volumeLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            volumeLabel.Location = new Point(9, 584);
            volumeLabel.Name = "volumeLabel";
            volumeLabel.Size = new Size(84, 28);
            volumeLabel.Text = "Volume";
            volumeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // volumeBar
            // 
            volumeBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            volumeBar.AutoSize = false;
            volumeBar.LargeChange = 5;
            volumeBar.Location = new Point(94, 584);
            volumeBar.Maximum = 100;
            volumeBar.Name = "volumeBar";
            volumeBar.Size = new Size(128, 28);
            volumeBar.TabIndex = 4;
            volumeBar.TickStyle = TickStyle.None;
            volumeBar.ValueChanged += VolumeBar_ValueChanged;
            // 
            // connectButton
            // 
            connectButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            connectButton.Location = new Point(12, 619);
            connectButton.Name = "connectButton";
            connectButton.Size = new Size(100, 32);
            connectButton.TabIndex = 5;
            connectButton.Text = "Connect";
            connectButton.UseVisualStyleBackColor = true;
            connectButton.Click += ConnectButton_Click;
            // 
            // robotLabel
            // 
            robotLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            robotLabel.Location = new Point(118, 619);
            robotLabel.Name = "robotLabel";
            robotLabel.Size = new Size(106, 32);
            robotLabel.Text = "Not connected";
            robotLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // topPanel
            // 
            topPanel.Controls.Add(personalityLabel);
            topPanel.Controls.Add(personalityList);
            topPanel.Controls.Add(personalitiesButton);
            topPanel.Controls.Add(settingsButton);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(230, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(754, 48);
            topPanel.TabIndex = 1;
            // 
            // personalityLabel
            // 
            personalityLabel.AutoSize = true;
            personalityLabel.Location = new Point(6, 16);
            personalityLabel.Name = "personalityLabel";
            personalityLabel.Text = "Personality:";
            // 
            // personalityList
            // 
            personalityList.DropDownStyle = ComboBoxStyle.DropDownList;
            personalityList.Location = new Point(82, 12);
            personalityList.Name = "personalityList";
            personalityList.Size = new Size(180, 23);
            personalityList.TabIndex = 0;
            personalityList.SelectedIndexChanged += PersonalityList_SelectedIndexChanged;
            // 
            // personalitiesButton
            // 
            personalitiesButton.Location = new Point(268, 8);
            personalitiesButton.Name = "personalitiesButton";
            personalitiesButton.Size = new Size(120, 32);
            personalitiesButton.TabIndex = 1;
            personalitiesButton.Text = "Personalities...";
            personalitiesButton.UseVisualStyleBackColor = true;
            personalitiesButton.Click += PersonalitiesButton_Click;
            // 
            // settingsButton
            // 
            settingsButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            settingsButton.Location = new Point(642, 8);
            settingsButton.Name = "settingsButton";
            settingsButton.Size = new Size(100, 32);
            settingsButton.TabIndex = 2;
            settingsButton.Text = "Settings...";
            settingsButton.UseVisualStyleBackColor = true;
            settingsButton.Click += SettingsButton_Click;
            // 
            // webView
            // 
            webView.AllowExternalDrop = false;
            webView.DefaultBackgroundColor = Color.White;
            webView.Dock = DockStyle.Fill;
            webView.Location = new Point(230, 48);
            webView.Name = "webView";
            webView.Size = new Size(754, 498);
            webView.TabIndex = 3;
            webView.ZoomFactor = 1D;
            // 
            // bottomPanel
            // 
            bottomPanel.Controls.Add(messageTextBox);
            bottomPanel.Controls.Add(sendButton);
            bottomPanel.Controls.Add(agentCheckBox);
            bottomPanel.Controls.Add(statusLabel);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(230, 546);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Size = new Size(754, 115);
            bottomPanel.TabIndex = 0;
            // 
            // messageTextBox
            // 
            messageTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            messageTextBox.Font = new Font("Segoe UI", 11F);
            messageTextBox.Location = new Point(9, 8);
            messageTextBox.Multiline = true;
            messageTextBox.Name = "messageTextBox";
            messageTextBox.PlaceholderText = "Say something to Cozmo";
            messageTextBox.ScrollBars = ScrollBars.Vertical;
            messageTextBox.Size = new Size(627, 75);
            messageTextBox.TabIndex = 0;
            messageTextBox.KeyDown += MessageTextBox_KeyDown;
            // 
            // sendButton
            // 
            sendButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sendButton.Location = new Point(642, 8);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(100, 32);
            sendButton.TabIndex = 1;
            sendButton.Text = "Send";
            sendButton.UseVisualStyleBackColor = true;
            sendButton.Click += SendButton_Click;
            // 
            // agentCheckBox
            // 
            agentCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            agentCheckBox.Location = new Point(644, 48);
            agentCheckBox.Name = "agentCheckBox";
            agentCheckBox.Size = new Size(104, 24);
            agentCheckBox.TabIndex = 2;
            agentCheckBox.Text = "Agent mode";
            agentCheckBox.UseVisualStyleBackColor = true;
            // 
            // statusLabel
            // 
            statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            statusLabel.AutoEllipsis = true;
            statusLabel.Location = new Point(6, 90);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(736, 20);
            // 
            // drawTimer
            // 
            drawTimer.Tick += DrawTimer_Tick;
            // 
            // robotTimer
            // 
            robotTimer.Tick += RobotTimer_Tick;
            // 
            // ChatForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 661);
            Controls.Add(webView);
            Controls.Add(topPanel);
            Controls.Add(bottomPanel);
            Controls.Add(sidePanel);
            MinimumSize = new Size(700, 500);
            Name = "ChatForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat with Cozmo";
            FormClosed += ChatForm_FormClosed;
            FormClosing += ChatForm_FormClosing;
            Load += ChatForm_Load;
            ((System.ComponentModel.ISupportInitialize)cameraPicture).EndInit();
            ((System.ComponentModel.ISupportInitialize)volumeBar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel sidePanel;
        private Button newButton;
        private ListBox sessionList;
        private Button renameButton;
        private Button deleteButton;
        private PictureBox cameraPicture;
        private Label volumeLabel;
        private TrackBar volumeBar;
        private Button connectButton;
        private Label robotLabel;
        private Panel topPanel;
        private Label personalityLabel;
        private ComboBox personalityList;
        private Button personalitiesButton;
        private Button settingsButton;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private Panel bottomPanel;
        private TextBox messageTextBox;
        private Button sendButton;
        private CheckBox agentCheckBox;
        private Label statusLabel;
        private System.Windows.Forms.Timer drawTimer;
        private System.Windows.Forms.Timer robotTimer;
    }
}
