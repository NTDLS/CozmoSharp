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
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            messageTextBox = new TextBox();
            sendButton = new Button();
            drawTimer = new System.Windows.Forms.Timer(components);
            robotTimer = new System.Windows.Forms.Timer(components);
            statusStrip1 = new StatusStrip();
            toolStripStatusLabelRobotLabel = new ToolStripStatusLabel();
            toolStripStatusLabel = new ToolStripStatusLabel();
            toolStripStatusLabelPersonality = new ToolStripStatusLabel();
            splitContainer1 = new SplitContainer();
            splitContainer3 = new SplitContainer();
            splitContainer2 = new SplitContainer();
            splitContainer4 = new SplitContainer();
            listViewSensors = new ListView();
            nameColumn = new ColumnHeader();
            valueColumn = new ColumnHeader();
            toolStrip1 = new ToolStrip();
            toolStripButtonConnect = new ToolStripButton();
            toolStripButtonDisconnect = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButtonNewChat = new ToolStripButton();
            toolStripSplitButton1 = new ToolStripSplitButton();
            toolStripMenuItemChat = new ToolStripMenuItem();
            toolStripMenuItemAgent = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripButtonToggleSessionList = new ToolStripButton();
            toolStripButtonToggleSensors = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            toolStripLabelVolume = new ToolStripLabel();
            toolStripProgressBarVolume = new ToolStripProgressBar();
            toolStripSeparator4 = new ToolStripSeparator();
            toolStripButtonPersonalities = new ToolStripButton();
            toolStripButtonSettings = new ToolStripButton();
            toolStripButtonSpeakCommand = new ToolStripButton();
            sessionMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cameraPicture).BeginInit();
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
            sessionList.Size = new Size(260, 395);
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
            cameraPicture.Size = new Size(260, 205);
            cameraPicture.SizeMode = PictureBoxSizeMode.Zoom;
            cameraPicture.TabIndex = 4;
            cameraPicture.TabStop = false;
            // 
            // webView
            // 
            webView.AllowExternalDrop = false;
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = Color.White;
            webView.Dock = DockStyle.Fill;
            webView.Location = new Point(0, 0);
            webView.Name = "webView";
            webView.Size = new Size(535, 526);
            webView.TabIndex = 3;
            webView.ZoomFactor = 1D;
            // 
            // messageTextBox
            // 
            messageTextBox.Dock = DockStyle.Fill;
            messageTextBox.Font = new Font("Segoe UI", 11F);
            messageTextBox.Location = new Point(0, 0);
            messageTextBox.Multiline = true;
            messageTextBox.Name = "messageTextBox";
            messageTextBox.PlaceholderText = "Say something to Cozmo";
            messageTextBox.ScrollBars = ScrollBars.Vertical;
            messageTextBox.Size = new Size(479, 74);
            messageTextBox.TabIndex = 0;
            messageTextBox.KeyDown += MessageTextBox_KeyDown;
            // 
            // sendButton
            // 
            sendButton.Dock = DockStyle.Right;
            sendButton.Location = new Point(479, 0);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(56, 74);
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
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelRobotLabel, toolStripStatusLabel, toolStripStatusLabelPersonality });
            statusStrip1.Location = new Point(0, 635);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1115, 22);
            statusStrip1.TabIndex = 7;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabelRobotLabel
            // 
            toolStripStatusLabelRobotLabel.Name = "toolStripStatusLabelRobotLabel";
            toolStripStatusLabelRobotLabel.Size = new Size(130, 17);
            toolStripStatusLabelRobotLabel.Text = "Cozmo: Not connected";
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(83, 17);
            toolStripStatusLabel.Text = "System: Ready";
            // 
            // toolStripStatusLabelPersonality
            // 
            toolStripStatusLabelPersonality.Name = "toolStripStatusLabelPersonality";
            toolStripStatusLabelPersonality.Size = new Size(98, 17);
            toolStripStatusLabelPersonality.Text = "Personality: none";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.Location = new Point(0, 31);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(splitContainer3);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(1115, 604);
            splitContainer1.SplitterDistance = 260;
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
            splitContainer3.Size = new Size(260, 604);
            splitContainer3.SplitterDistance = 395;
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
            splitContainer2.Panel2.Controls.Add(listViewSensors);
            splitContainer2.Size = new Size(851, 604);
            splitContainer2.SplitterDistance = 535;
            splitContainer2.TabIndex = 0;
            // 
            // splitContainer4
            // 
            splitContainer4.Dock = DockStyle.Fill;
            splitContainer4.FixedPanel = FixedPanel.Panel2;
            splitContainer4.IsSplitterFixed = true;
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
            splitContainer4.Size = new Size(535, 604);
            splitContainer4.SplitterDistance = 526;
            splitContainer4.TabIndex = 0;
            // 
            // listViewSensors
            // 
            listViewSensors.Columns.AddRange(new ColumnHeader[] { nameColumn, valueColumn });
            listViewSensors.Dock = DockStyle.Fill;
            listViewSensors.FullRowSelect = true;
            listViewSensors.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listViewSensors.Location = new Point(0, 0);
            listViewSensors.Name = "listViewSensors";
            listViewSensors.Size = new Size(312, 604);
            listViewSensors.TabIndex = 1;
            listViewSensors.UseCompatibleStateImageBehavior = false;
            listViewSensors.View = View.Details;
            // 
            // nameColumn
            // 
            nameColumn.Text = "Sensor";
            nameColumn.Width = 120;
            // 
            // valueColumn
            // 
            valueColumn.Text = "Value";
            valueColumn.Width = 180;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButtonConnect, toolStripButtonDisconnect, toolStripSeparator1, toolStripButtonNewChat, toolStripSplitButton1, toolStripButtonSpeakCommand, toolStripSeparator2, toolStripButtonToggleSessionList, toolStripButtonToggleSensors, toolStripSeparator3, toolStripLabelVolume, toolStripProgressBarVolume, toolStripSeparator4, toolStripButtonPersonalities, toolStripButtonSettings });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1115, 31);
            toolStrip1.TabIndex = 10;
            toolStrip1.Text = "toolStrip1";
            toolStrip1.MouseCaptureChanged += toolStrip1_MouseCaptureChanged;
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
            // toolStripSplitButton1
            // 
            toolStripSplitButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripSplitButton1.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemChat, toolStripMenuItemAgent });
            toolStripSplitButton1.Image = (Image)resources.GetObject("toolStripSplitButton1.Image");
            toolStripSplitButton1.ImageTransparentColor = Color.Magenta;
            toolStripSplitButton1.Name = "toolStripSplitButton1";
            toolStripSplitButton1.Size = new Size(40, 28);
            toolStripSplitButton1.Text = "Mode";
            toolStripSplitButton1.ToolTipText = "Mode";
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
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 31);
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
            toolStripButtonToggleSessionList.Click += toolStripButtonToggleSessionList_Click;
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
            toolStripButtonToggleSensors.Click += toolStripButtonToggleSensors_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 31);
            // 
            // toolStripLabelVolume
            // 
            toolStripLabelVolume.Name = "toolStripLabelVolume";
            toolStripLabelVolume.Size = new Size(47, 28);
            toolStripLabelVolume.Text = "Volume";
            toolStripLabelVolume.Click += toolStripLabelVolume_Click;
            // 
            // toolStripProgressBarVolume
            // 
            toolStripProgressBarVolume.Name = "toolStripProgressBarVolume";
            toolStripProgressBarVolume.Size = new Size(100, 28);
            toolStripProgressBarVolume.Click += toolStripProgressBarVolume_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(6, 31);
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
            // toolStripButtonSpeakCommand
            // 
            toolStripButtonSpeakCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonSpeakCommand.Image = (Image)resources.GetObject("toolStripButtonSpeakCommand.Image");
            toolStripButtonSpeakCommand.ImageTransparentColor = Color.Magenta;
            toolStripButtonSpeakCommand.Name = "toolStripButtonSpeakCommand";
            toolStripButtonSpeakCommand.Size = new Size(28, 28);
            toolStripButtonSpeakCommand.Text = "Speak Command";
            toolStripButtonSpeakCommand.ToolTipText = "Hold to speak";
            toolStripButtonSpeakCommand.MouseDown += toolStripButtonSpeakCommand_MouseDown;
            // 
            // ChatForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1115, 657);
            Controls.Add(splitContainer1);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(700, 500);
            Name = "ChatForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat with Cozmo";
            FormClosing += ChatForm_FormClosing;
            FormClosed += ChatForm_FormClosed;
            Load += ChatForm_Load;
            sessionMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)cameraPicture).EndInit();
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
        private ListView listViewSensors;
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
        private ToolStripStatusLabel toolStripStatusLabelRobotLabel;
        private ToolStripProgressBar toolStripProgressBarVolume;
        private ToolStripLabel toolStripLabelVolume;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripStatusLabel toolStripStatusLabelPersonality;
        private ToolStripButton toolStripButtonSpeakCommand;
    }
}
