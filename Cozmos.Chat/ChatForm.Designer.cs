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
            splitContainer1 = new SplitContainer();
            splitContainer3 = new SplitContainer();
            splitContainer2 = new SplitContainer();
            splitContainer4 = new SplitContainer();
            sensorList = new ListView();
            nameColumn = new ColumnHeader();
            valueColumn = new ColumnHeader();
            menuStrip1 = new MenuStrip();
            cosmoToolStripMenuItem = new ToolStripMenuItem();
            connectToolStripMenuItem = new ToolStripMenuItem();
            disconnectToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)cameraPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)volumeBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
            splitContainer3.Panel1.SuspendLayout();
            splitContainer3.Panel2.SuspendLayout();
            splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer4).BeginInit();
            splitContainer4.Panel1.SuspendLayout();
            splitContainer4.Panel2.SuspendLayout();
            splitContainer4.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // newButton
            // 
            newButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            newButton.Location = new Point(314, 604);
            newButton.Name = "newButton";
            newButton.Size = new Size(84, 32);
            newButton.TabIndex = 0;
            newButton.Text = "New chat";
            newButton.UseVisualStyleBackColor = true;
            newButton.Click += NewButton_Click;
            // 
            // sessionList
            // 
            sessionList.Dock = DockStyle.Fill;
            sessionList.IntegralHeight = false;
            sessionList.Location = new Point(0, 0);
            sessionList.Name = "sessionList";
            sessionList.Size = new Size(243, 327);
            sessionList.TabIndex = 1;
            sessionList.SelectedIndexChanged += SessionList_SelectedIndexChanged;
            // 
            // renameButton
            // 
            renameButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            renameButton.Location = new Point(46, 604);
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
            deleteButton.Location = new Point(171, 604);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(100, 32);
            deleteButton.TabIndex = 3;
            deleteButton.Text = "Delete...";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += DeleteButton_Click;
            // 
            // cameraPicture
            // 
            cameraPicture.BackColor = Color.Black;
            cameraPicture.Dock = DockStyle.Fill;
            cameraPicture.Location = new Point(0, 0);
            cameraPicture.Name = "cameraPicture";
            cameraPicture.Size = new Size(243, 205);
            cameraPicture.SizeMode = PictureBoxSizeMode.Zoom;
            cameraPicture.TabIndex = 4;
            cameraPicture.TabStop = false;
            // 
            // volumeLabel
            // 
            volumeLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            volumeLabel.Location = new Point(966, 600);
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
            volumeBar.Location = new Point(966, 631);
            volumeBar.Maximum = 100;
            volumeBar.Name = "volumeBar";
            volumeBar.Size = new Size(128, 28);
            volumeBar.TabIndex = 4;
            volumeBar.TickStyle = TickStyle.None;
            volumeBar.ValueChanged += VolumeBar_ValueChanged;
            // 
            // robotLabel
            // 
            robotLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            robotLabel.Location = new Point(990, 631);
            robotLabel.Name = "robotLabel";
            robotLabel.Size = new Size(106, 32);
            robotLabel.TabIndex = 6;
            robotLabel.Text = "Not connected";
            robotLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // personalityLabel
            // 
            personalityLabel.AutoSize = true;
            personalityLabel.Location = new Point(755, 595);
            personalityLabel.Name = "personalityLabel";
            personalityLabel.Size = new Size(68, 15);
            personalityLabel.TabIndex = 0;
            personalityLabel.Text = "Personality:";
            // 
            // personalityList
            // 
            personalityList.DropDownStyle = ComboBoxStyle.DropDownList;
            personalityList.Location = new Point(755, 613);
            personalityList.Name = "personalityList";
            personalityList.Size = new Size(180, 23);
            personalityList.TabIndex = 0;
            personalityList.SelectedIndexChanged += PersonalityList_SelectedIndexChanged;
            // 
            // personalitiesButton
            // 
            personalitiesButton.Location = new Point(510, 604);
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
            settingsButton.Location = new Point(404, 604);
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
            webView.Dock = DockStyle.Fill;
            webView.Location = new Point(0, 0);
            webView.Name = "webView";
            webView.Size = new Size(410, 271);
            webView.TabIndex = 3;
            webView.ZoomFactor = 1D;
            // 
            // messageTextBox
            // 
            messageTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            messageTextBox.Font = new Font("Segoe UI", 11F);
            messageTextBox.Location = new Point(23, 121);
            messageTextBox.Multiline = true;
            messageTextBox.Name = "messageTextBox";
            messageTextBox.PlaceholderText = "Say something to Cozmo";
            messageTextBox.ScrollBars = ScrollBars.Vertical;
            messageTextBox.Size = new Size(319, 75);
            messageTextBox.TabIndex = 0;
            messageTextBox.KeyDown += MessageTextBox_KeyDown;
            // 
            // sendButton
            // 
            sendButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sendButton.Location = new Point(263, 213);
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
            agentCheckBox.Location = new Point(1111, 613);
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
            // splitContainer1
            // 
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.Location = new Point(46, 43);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(splitContainer3);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(896, 536);
            splitContainer1.SplitterDistance = 243;
            splitContainer1.TabIndex = 8;
            // 
            // splitContainer3
            // 
            splitContainer3.Dock = DockStyle.Fill;
            splitContainer3.FixedPanel = FixedPanel.Panel2;
            splitContainer3.Location = new Point(0, 0);
            splitContainer3.Name = "splitContainer3";
            splitContainer3.Orientation = Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            splitContainer3.Panel1.Controls.Add(sessionList);
            // 
            // splitContainer3.Panel2
            // 
            splitContainer3.Panel2.Controls.Add(cameraPicture);
            splitContainer3.Size = new Size(243, 536);
            splitContainer3.SplitterDistance = 327;
            splitContainer3.TabIndex = 9;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.FixedPanel = FixedPanel.Panel2;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(splitContainer4);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(sensorList);
            splitContainer2.Size = new Size(649, 536);
            splitContainer2.SplitterDistance = 410;
            splitContainer2.TabIndex = 0;
            // 
            // splitContainer4
            // 
            splitContainer4.Dock = DockStyle.Fill;
            splitContainer4.FixedPanel = FixedPanel.Panel2;
            splitContainer4.Location = new Point(0, 0);
            splitContainer4.Name = "splitContainer4";
            splitContainer4.Orientation = Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            splitContainer4.Panel1.Controls.Add(webView);
            // 
            // splitContainer4.Panel2
            // 
            splitContainer4.Panel2.Controls.Add(messageTextBox);
            splitContainer4.Panel2.Controls.Add(sendButton);
            splitContainer4.Size = new Size(410, 536);
            splitContainer4.SplitterDistance = 271;
            splitContainer4.TabIndex = 0;
            // 
            // sensorList
            // 
            sensorList.Columns.AddRange(new ColumnHeader[] { nameColumn, valueColumn });
            sensorList.Dock = DockStyle.Fill;
            sensorList.FullRowSelect = true;
            sensorList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            sensorList.Location = new Point(0, 0);
            sensorList.Name = "sensorList";
            sensorList.Size = new Size(235, 536);
            sensorList.TabIndex = 1;
            sensorList.UseCompatibleStateImageBehavior = false;
            sensorList.View = View.Details;
            // 
            // nameColumn
            // 
            nameColumn.Text = "Sensor";
            nameColumn.Width = 120;
            // 
            // valueColumn
            // 
            valueColumn.Text = "Value";
            valueColumn.Width = 200;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { cosmoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1488, 24);
            menuStrip1.TabIndex = 9;
            menuStrip1.Text = "menuStrip1";
            // 
            // cosmoToolStripMenuItem
            // 
            cosmoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { connectToolStripMenuItem, disconnectToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
            cosmoToolStripMenuItem.Name = "cosmoToolStripMenuItem";
            cosmoToolStripMenuItem.Size = new Size(57, 20);
            cosmoToolStripMenuItem.Text = "Cosmo";
            // 
            // connectToolStripMenuItem
            // 
            connectToolStripMenuItem.Name = "connectToolStripMenuItem";
            connectToolStripMenuItem.Size = new Size(180, 22);
            connectToolStripMenuItem.Text = "Connect";
            connectToolStripMenuItem.Click += connectToolStripMenuItem_Click;
            // 
            // disconnectToolStripMenuItem
            // 
            disconnectToolStripMenuItem.Enabled = false;
            disconnectToolStripMenuItem.Name = "disconnectToolStripMenuItem";
            disconnectToolStripMenuItem.Size = new Size(180, 22);
            disconnectToolStripMenuItem.Text = "Disconnect";
            disconnectToolStripMenuItem.Click += disconnectToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(177, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(180, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // ChatForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1488, 661);
            Controls.Add(renameButton);
            Controls.Add(deleteButton);
            Controls.Add(personalitiesButton);
            Controls.Add(splitContainer1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            Controls.Add(newButton);
            Controls.Add(agentCheckBox);
            Controls.Add(volumeLabel);
            Controls.Add(volumeBar);
            Controls.Add(personalityLabel);
            Controls.Add(robotLabel);
            Controls.Add(settingsButton);
            Controls.Add(personalityList);
            MainMenuStrip = menuStrip1;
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
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer3.Panel1.ResumeLayout(false);
            splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
            splitContainer3.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            splitContainer4.Panel1.ResumeLayout(false);
            splitContainer4.Panel2.ResumeLayout(false);
            splitContainer4.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer4).EndInit();
            splitContainer4.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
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
        private SplitContainer splitContainer1;
        private SplitContainer splitContainer3;
        private SplitContainer splitContainer2;
        private SplitContainer splitContainer4;
        private ListView sensorList;
        private ColumnHeader nameColumn;
        private ColumnHeader valueColumn;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem cosmoToolStripMenuItem;
        private ToolStripMenuItem connectToolStripMenuItem;
        private ToolStripMenuItem disconnectToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem exitToolStripMenuItem;
    }
}
