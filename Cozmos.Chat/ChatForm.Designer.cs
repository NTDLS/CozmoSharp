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
            newButton = new Button();
            sessionList = new ListBox();
            renameButton = new Button();
            deleteButton = new Button();
            cameraPicture = new PictureBox();
            volumeLabel = new Label();
            volumeBar = new TrackBar();
            connectButton = new Button();
            robotLabel = new Label();
            personalityLabel = new Label();
            personalityList = new ComboBox();
            personalitiesButton = new Button();
            settingsButton = new Button();
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            messageTextBox = new TextBox();
            sendButton = new Button();
            agentCheckBox = new CheckBox();
            drawTimer = new System.Windows.Forms.Timer(components);
            robotTimer = new System.Windows.Forms.Timer(components);
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)cameraPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)volumeBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // newButton
            // 
            newButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            newButton.Location = new Point(1090, 383);
            newButton.Name = "newButton";
            newButton.Size = new Size(236, 32);
            newButton.TabIndex = 0;
            newButton.Text = "New chat";
            newButton.UseVisualStyleBackColor = true;
            newButton.Click += NewButton_Click;
            // 
            // sessionList
            // 
            sessionList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            sessionList.IntegralHeight = false;
            sessionList.Location = new Point(43, 126);
            sessionList.Name = "sessionList";
            sessionList.Size = new Size(236, 372);
            sessionList.TabIndex = 1;
            sessionList.SelectedIndexChanged += SessionList_SelectedIndexChanged;
            // 
            // renameButton
            // 
            renameButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            renameButton.Location = new Point(1074, 177);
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
            deleteButton.Location = new Point(1180, 177);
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
            cameraPicture.Location = new Point(1074, 177);
            cameraPicture.Name = "cameraPicture";
            cameraPicture.Size = new Size(206, 155);
            cameraPicture.SizeMode = PictureBoxSizeMode.Zoom;
            cameraPicture.TabIndex = 4;
            cameraPicture.TabStop = false;
            // 
            // volumeLabel
            // 
            volumeLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            volumeLabel.Location = new Point(1071, 177);
            volumeLabel.Name = "volumeLabel";
            volumeLabel.Size = new Size(84, 28);
            volumeLabel.TabIndex = 5;
            volumeLabel.Text = "Volume";
            volumeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // volumeBar
            // 
            volumeBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            volumeBar.AutoSize = false;
            volumeBar.Location = new Point(1156, 177);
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
            connectButton.Location = new Point(1074, 177);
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
            robotLabel.Location = new Point(1180, 177);
            robotLabel.Name = "robotLabel";
            robotLabel.Size = new Size(106, 32);
            robotLabel.TabIndex = 6;
            robotLabel.Text = "Not connected";
            robotLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // personalityLabel
            // 
            personalityLabel.AutoSize = true;
            personalityLabel.Location = new Point(379, 104);
            personalityLabel.Name = "personalityLabel";
            personalityLabel.Size = new Size(68, 15);
            personalityLabel.TabIndex = 0;
            personalityLabel.Text = "Personality:";
            // 
            // personalityList
            // 
            personalityList.DropDownStyle = ComboBoxStyle.DropDownList;
            personalityList.Location = new Point(552, 63);
            personalityList.Name = "personalityList";
            personalityList.Size = new Size(180, 23);
            personalityList.TabIndex = 0;
            personalityList.SelectedIndexChanged += PersonalityList_SelectedIndexChanged;
            // 
            // personalitiesButton
            // 
            personalitiesButton.Location = new Point(758, 54);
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
            settingsButton.Location = new Point(1002, 87);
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
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = Color.White;
            webView.Location = new Point(358, 138);
            webView.Name = "webView";
            webView.Size = new Size(620, 314);
            webView.TabIndex = 3;
            webView.ZoomFactor = 1D;
            // 
            // messageTextBox
            // 
            messageTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            messageTextBox.Font = new Font("Segoe UI", 11F);
            messageTextBox.Location = new Point(402, 458);
            messageTextBox.Multiline = true;
            messageTextBox.Name = "messageTextBox";
            messageTextBox.PlaceholderText = "Say something to Cozmo";
            messageTextBox.ScrollBars = ScrollBars.Vertical;
            messageTextBox.Size = new Size(610, 75);
            messageTextBox.TabIndex = 0;
            messageTextBox.KeyDown += MessageTextBox_KeyDown;
            // 
            // sendButton
            // 
            sendButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sendButton.Location = new Point(1048, 456);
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
            agentCheckBox.Location = new Point(1064, 509);
            agentCheckBox.Name = "agentCheckBox";
            agentCheckBox.Size = new Size(104, 24);
            agentCheckBox.TabIndex = 2;
            agentCheckBox.Text = "Agent mode";
            agentCheckBox.UseVisualStyleBackColor = true;
            // 
            // drawTimer
            // 
            drawTimer.Tick += DrawTimer_Tick;
            // 
            // robotTimer
            // 
            robotTimer.Tick += RobotTimer_Tick;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel });
            statusStrip1.Location = new Point(0, 639);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1488, 22);
            statusStrip1.TabIndex = 7;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(39, 17);
            toolStripStatusLabel.Text = "Ready";
            // 
            // ChatForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1488, 661);
            Controls.Add(statusStrip1);
            Controls.Add(newButton);
            Controls.Add(agentCheckBox);
            Controls.Add(renameButton);
            Controls.Add(sessionList);
            Controls.Add(deleteButton);
            Controls.Add(cameraPicture);
            Controls.Add(sendButton);
            Controls.Add(volumeLabel);
            Controls.Add(messageTextBox);
            Controls.Add(volumeBar);
            Controls.Add(personalityLabel);
            Controls.Add(connectButton);
            Controls.Add(webView);
            Controls.Add(robotLabel);
            Controls.Add(settingsButton);
            Controls.Add(personalityList);
            Controls.Add(personalitiesButton);
            MinimumSize = new Size(700, 500);
            Name = "ChatForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat with Cozmo";
            FormClosing += ChatForm_FormClosing;
            FormClosed += ChatForm_FormClosed;
            Load += ChatForm_Load;
            ((System.ComponentModel.ISupportInitialize)cameraPicture).EndInit();
            ((System.ComponentModel.ISupportInitialize)volumeBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)webView).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button newButton;
        private ListBox sessionList;
        private Button renameButton;
        private Button deleteButton;
        private PictureBox cameraPicture;
        private Label volumeLabel;
        private TrackBar volumeBar;
        private Button connectButton;
        private Label robotLabel;
        private Label personalityLabel;
        private ComboBox personalityList;
        private Button personalitiesButton;
        private Button settingsButton;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private TextBox messageTextBox;
        private Button sendButton;
        private CheckBox agentCheckBox;
        private System.Windows.Forms.Timer drawTimer;
        private System.Windows.Forms.Timer robotTimer;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel;
    }
}
