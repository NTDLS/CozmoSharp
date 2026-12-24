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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChatForm));
            sessionList = new ListBox();
            sessionMenu = new ContextMenuStrip(components);
            renameToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            cameraPicture = new PictureBox();
            volumeLabel = new Label();
            volumeBar = new TrackBar();
            robotLabel = new Label();
            personalityLabel = new Label();
            personalityList = new ComboBox();
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            messageTextBox = new TextBox();
            sendButton = new Button();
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
            toolStrip1 = new ToolStrip();
            toolStripButtonConnect = new ToolStripButton();
            toolStripButtonDisconnect = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButtonNewChat = new ToolStripButton();
            toolStripButtonPersonalities = new ToolStripButton();
            toolStripButtonSettings = new ToolStripButton();
            toolStripSplitButton1 = new ToolStripSplitButton();
            toolStripMenuItemChat = new ToolStripMenuItem();
            toolStripMenuItemAgent = new ToolStripMenuItem();
            toolStripButtonToggleSessionList = new ToolStripButton();
            toolStripButtonToggleSensors = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripSeparator3 = new ToolStripSeparator();
            sessionMenu.SuspendLayout();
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
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // sessionList
            // 
            sessionList.ContextMenuStrip = sessionMenu;
            sessionList.Dock = DockStyle.Fill;
            sessionList.IntegralHeight = false;
            sessionList.Location = new Point(0, 0);
            sessionList.Name = "sessionList";
            sessionList.Size = new Size(243, 327);
            sessionList.TabIndex = 1;
            sessionList.SelectedIndexChanged += SessionList_SelectedIndexChanged;
            sessionList.MouseDown += SessionList_MouseDown;
            // 
            // sessionMenu
            // 
            sessionMenu.Items.AddRange(new ToolStripItem[] { renameToolStripMenuItem, deleteToolStripMenuItem });
            sessionMenu.Name = "sessionMenu";
            sessionMenu.Size = new Size(127, 48);
            sessionMenu.Opening += SessionMenu_Opening;
            // 
            // renameToolStripMenuItem
            // 
            renameToolStripMenuItem.Name = "renameToolStripMenuItem";
            renameToolStripMenuItem.Size = new Size(126, 22);
            renameToolStripMenuItem.Text = "Rename...";
            renameToolStripMenuItem.Click += RenameToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(126, 22);
            deleteToolStripMenuItem.Text = "Delete...";
            deleteToolStripMenuItem.Click += DeleteToolStripMenuItem_Click;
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
            volumeLabel.Location = new Point(1012, 461);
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
            volumeBar.Location = new Point(1012, 492);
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
            personalityLabel.Location = new Point(1035, 141);
            personalityLabel.Name = "personalityLabel";
            personalityLabel.Size = new Size(68, 15);
            personalityLabel.TabIndex = 0;
            personalityLabel.Text = "Personality:";
            // 
            // personalityList
            // 
            personalityList.DropDownStyle = ComboBoxStyle.DropDownList;
            personalityList.Location = new Point(1035, 159);
            personalityList.Name = "personalityList";
            personalityList.Size = new Size(180, 23);
            personalityList.TabIndex = 0;
            personalityList.SelectedIndexChanged += PersonalityList_SelectedIndexChanged;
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
            messageTextBox.Location = new Point(3, 183);
            messageTextBox.Multiline = true;
            messageTextBox.Name = "messageTextBox";
            messageTextBox.PlaceholderText = "Say something to Cozmo";
            messageTextBox.ScrollBars = ScrollBars.Vertical;
            messageTextBox.Size = new Size(298, 75);
            messageTextBox.TabIndex = 0;
            messageTextBox.KeyDown += MessageTextBox_KeyDown;
            // 
            // sendButton
            // 
            sendButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sendButton.Location = new Point(307, 183);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(100, 75);
            sendButton.TabIndex = 1;
            sendButton.Text = "Send";
            sendButton.UseVisualStyleBackColor = true;
            sendButton.Click += SendButton_Click;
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
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButtonConnect, toolStripButtonDisconnect, toolStripSeparator1, toolStripButtonNewChat, toolStripSplitButton1, toolStripSeparator2, toolStripButtonToggleSessionList, toolStripButtonToggleSensors, toolStripSeparator3, toolStripButtonPersonalities, toolStripButtonSettings });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1488, 31);
            toolStrip1.TabIndex = 10;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButtonConnect
            // 
            toolStripButtonConnect.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonConnect.Image = (Image)resources.GetObject("toolStripButtonConnect.Image");
            toolStripButtonConnect.ImageTransparentColor = Color.Magenta;
            toolStripButtonConnect.Name = "toolStripButtonConnect";
            toolStripButtonConnect.Size = new Size(28, 28);
            toolStripButtonConnect.Text = "Connect";
            toolStripButtonConnect.Click += toolStripButtonConnect_Click;
            // 
            // toolStripButtonDisconnect
            // 
            toolStripButtonDisconnect.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonDisconnect.Enabled = false;
            toolStripButtonDisconnect.Image = (Image)resources.GetObject("toolStripButtonDisconnect.Image");
            toolStripButtonDisconnect.ImageTransparentColor = Color.Magenta;
            toolStripButtonDisconnect.Name = "toolStripButtonDisconnect";
            toolStripButtonDisconnect.Size = new Size(28, 28);
            toolStripButtonDisconnect.Text = "Disconnect";
            toolStripButtonDisconnect.Click += toolStripButtonDisconnect_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 31);
            // 
            // toolStripButtonNewChat
            // 
            toolStripButtonNewChat.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonNewChat.Image = (Image)resources.GetObject("toolStripButtonNewChat.Image");
            toolStripButtonNewChat.ImageTransparentColor = Color.Magenta;
            toolStripButtonNewChat.Name = "toolStripButtonNewChat";
            toolStripButtonNewChat.Size = new Size(28, 28);
            toolStripButtonNewChat.Text = "New Chat";
            toolStripButtonNewChat.ToolTipText = "New Chat";
            toolStripButtonNewChat.Click += toolStripButtonNewChat_Click;
            // 
            // toolStripButtonPersonalities
            // 
            toolStripButtonPersonalities.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonPersonalities.Image = (Image)resources.GetObject("toolStripButtonPersonalities.Image");
            toolStripButtonPersonalities.ImageTransparentColor = Color.Magenta;
            toolStripButtonPersonalities.Name = "toolStripButtonPersonalities";
            toolStripButtonPersonalities.Size = new Size(28, 28);
            toolStripButtonPersonalities.Text = "Personalities";
            toolStripButtonPersonalities.Click += toolStripButtonPersonalities_Click;
            // 
            // toolStripButtonSettings
            // 
            toolStripButtonSettings.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonSettings.Image = (Image)resources.GetObject("toolStripButtonSettings.Image");
            toolStripButtonSettings.ImageTransparentColor = Color.Magenta;
            toolStripButtonSettings.Name = "toolStripButtonSettings";
            toolStripButtonSettings.Size = new Size(28, 28);
            toolStripButtonSettings.Text = "Settings";
            toolStripButtonSettings.ToolTipText = "Settings";
            toolStripButtonSettings.Click += toolStripButtonSettings_Click;
            // 
            // toolStripSplitButton1
            // 
            toolStripSplitButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripSplitButton1.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemChat, toolStripMenuItemAgent });
            toolStripSplitButton1.Image = (Image)resources.GetObject("toolStripSplitButton1.Image");
            toolStripSplitButton1.ImageTransparentColor = Color.Magenta;
            toolStripSplitButton1.Name = "toolStripSplitButton1";
            toolStripSplitButton1.Size = new Size(40, 28);
            toolStripSplitButton1.Text = "toolStripSplitButton1";
            // 
            // toolStripMenuItemChat
            // 
            toolStripMenuItemChat.Checked = true;
            toolStripMenuItemChat.CheckState = CheckState.Checked;
            toolStripMenuItemChat.Name = "toolStripMenuItemChat";
            toolStripMenuItemChat.Size = new Size(106, 22);
            toolStripMenuItemChat.Text = "Chat";
            toolStripMenuItemChat.Click += toolStripMenuItemChat_Click;
            // 
            // toolStripMenuItemAgent
            // 
            toolStripMenuItemAgent.Name = "toolStripMenuItemAgent";
            toolStripMenuItemAgent.Size = new Size(106, 22);
            toolStripMenuItemAgent.Text = "Agent";
            toolStripMenuItemAgent.Click += toolStripMenuItemAgent_Click;
            // 
            // toolStripButtonToggleSessionList
            // 
            toolStripButtonToggleSessionList.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonToggleSessionList.Image = (Image)resources.GetObject("toolStripButtonToggleSessionList.Image");
            toolStripButtonToggleSessionList.ImageTransparentColor = Color.Magenta;
            toolStripButtonToggleSessionList.Name = "toolStripButtonToggleSessionList";
            toolStripButtonToggleSessionList.Size = new Size(28, 28);
            toolStripButtonToggleSessionList.Text = "Toggle Session List";
            toolStripButtonToggleSessionList.ToolTipText = "Toggle Session List";
            // 
            // toolStripButtonToggleSensors
            // 
            toolStripButtonToggleSensors.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonToggleSensors.Image = (Image)resources.GetObject("toolStripButtonToggleSensors.Image");
            toolStripButtonToggleSensors.ImageTransparentColor = Color.Magenta;
            toolStripButtonToggleSensors.Name = "toolStripButtonToggleSensors";
            toolStripButtonToggleSensors.Size = new Size(28, 28);
            toolStripButtonToggleSensors.Text = "Toggle Sensors";
            toolStripButtonToggleSensors.ToolTipText = "Toggle Sensors";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 31);
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 31);
            // 
            // ChatForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1488, 661);
            Controls.Add(toolStrip1);
            Controls.Add(splitContainer1);
            Controls.Add(statusStrip1);
            Controls.Add(volumeLabel);
            Controls.Add(volumeBar);
            Controls.Add(personalityLabel);
            Controls.Add(robotLabel);
            Controls.Add(personalityList);
            MinimumSize = new Size(700, 500);
            Name = "ChatForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat with Cozmo";
            FormClosing += ChatForm_FormClosing;
            FormClosed += ChatForm_FormClosed;
            Load += ChatForm_Load;
            sessionMenu.ResumeLayout(false);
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
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ListBox sessionList;
        private ContextMenuStrip sessionMenu;
        private ToolStripMenuItem renameToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private PictureBox cameraPicture;
        private Label volumeLabel;
        private TrackBar volumeBar;
        private Label robotLabel;
        private Label personalityLabel;
        private ComboBox personalityList;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private TextBox messageTextBox;
        private Button sendButton;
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
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButtonConnect;
        private ToolStripButton toolStripButtonDisconnect;
        private ToolStripButton toolStripButtonNewChat;
        private ToolStripButton toolStripButtonSettings;
        private ToolStripButton toolStripButtonPersonalities;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripSplitButton toolStripSplitButton1;
        private ToolStripMenuItem toolStripMenuItemChat;
        private ToolStripMenuItem toolStripMenuItemAgent;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton toolStripButtonToggleSessionList;
        private ToolStripButton toolStripButtonToggleSensors;
        private ToolStripSeparator toolStripSeparator3;
    }
}
