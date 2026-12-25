namespace Cozmos.Cockpit
{
    partial class MainForm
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
            connectButton = new Button();
            disconnectButton = new Button();
            sensorsButton = new Button();
            settingsButton = new Button();
            statusLabel = new Label();
            forwardButton = new Button();
            leftButton = new Button();
            stopButton = new Button();
            rightButton = new Button();
            backwardButton = new Button();
            speedLabel = new Label();
            speedSlider = new TrackBar();
            headLabel = new Label();
            headSlider = new TrackBar();
            armLabel = new Label();
            armSlider = new TrackBar();
            alertLabel = new Label();
            cameraPicture = new PictureBox();
            photoButton = new Button();
            speechTextBox = new TextBox();
            sayButton = new Button();
            batteryLabel = new Label();
            volumeLabel = new Label();
            volumeNumber = new NumericUpDown();
            screenTextBox = new TextBox();
            showTextButton = new Button();
            iconList = new ComboBox();
            showIconButton = new Button();
            showPictureButton = new Button();
            showEyesButton = new Button();
            screenPanel = new Panel();
            reactionsPanel = new FlowLayoutPanel();
            emotionLabel = new Label();
            emotionList = new ComboBox();
            talkButton = new Button();
            heardTextBox = new TextBox();
            distanceNumber = new NumericUpDown();
            driveDistanceButton = new Button();
            angleNumber = new NumericUpDown();
            turnAngleButton = new Button();
            chirpList = new ComboBox();
            chirpButton = new Button();
            lightColorList = new ComboBox();
            lightEffectList = new ComboBox();
            lightsButton = new Button();
            listenButton = new Button();
            actionsPanel = new Panel();
            controlsPanel = new Panel();
            updateTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)cameraPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)headSlider).BeginInit();
            ((System.ComponentModel.ISupportInitialize)armSlider).BeginInit();
            ((System.ComponentModel.ISupportInitialize)distanceNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)angleNumber).BeginInit();
            actionsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)volumeNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)speedSlider).BeginInit();
            screenPanel.SuspendLayout();
            controlsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // connectButton
            // 
            connectButton.Location = new Point(12, 12);
            connectButton.Name = "connectButton";
            connectButton.Size = new Size(100, 32);
            connectButton.TabIndex = 0;
            connectButton.Text = "Connect";
            connectButton.UseVisualStyleBackColor = true;
            connectButton.Click += ConnectButton_Click;
            // 
            // disconnectButton
            // 
            disconnectButton.Location = new Point(118, 12);
            disconnectButton.Name = "disconnectButton";
            disconnectButton.Size = new Size(100, 32);
            disconnectButton.TabIndex = 1;
            disconnectButton.Text = "Disconnect";
            disconnectButton.UseVisualStyleBackColor = true;
            disconnectButton.Enabled = false;
            disconnectButton.Click += DisconnectButton_Click;
            // 
            // sensorsButton
            // 
            sensorsButton.Location = new Point(224, 12);
            sensorsButton.Name = "sensorsButton";
            sensorsButton.Size = new Size(100, 32);
            sensorsButton.TabIndex = 2;
            sensorsButton.Text = "Sensors...";
            sensorsButton.UseVisualStyleBackColor = true;
            sensorsButton.Click += SensorsButton_Click;
            // 
            // settingsButton
            // 
            settingsButton.Location = new Point(330, 12);
            settingsButton.Name = "settingsButton";
            settingsButton.Size = new Size(100, 32);
            settingsButton.TabIndex = 3;
            settingsButton.Text = "Settings...";
            settingsButton.UseVisualStyleBackColor = true;
            settingsButton.Click += SettingsButton_Click;
            // 
            // statusLabel
            // 
            statusLabel.Location = new Point(12, 56);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(940, 20);
            statusLabel.TabIndex = 3;
            statusLabel.Text = "Not connected";
            // 
            // forwardButton
            // 
            forwardButton.Location = new Point(112, 8);
            forwardButton.Name = "forwardButton";
            forwardButton.Size = new Size(96, 48);
            forwardButton.TabIndex = 0;
            forwardButton.Text = "Forward (W)";
            forwardButton.UseVisualStyleBackColor = true;
            // 
            // leftButton
            // 
            leftButton.Location = new Point(8, 62);
            leftButton.Name = "leftButton";
            leftButton.Size = new Size(96, 48);
            leftButton.TabIndex = 1;
            leftButton.Text = "Left (A)";
            leftButton.UseVisualStyleBackColor = true;
            // 
            // stopButton
            // 
            stopButton.Location = new Point(112, 62);
            stopButton.Name = "stopButton";
            stopButton.Size = new Size(96, 48);
            stopButton.TabIndex = 2;
            stopButton.Text = "STOP (Space)";
            stopButton.UseVisualStyleBackColor = true;
            stopButton.Click += StopButton_Click;
            // 
            // rightButton
            // 
            rightButton.Location = new Point(216, 62);
            rightButton.Name = "rightButton";
            rightButton.Size = new Size(96, 48);
            rightButton.TabIndex = 3;
            rightButton.Text = "Right (D)";
            rightButton.UseVisualStyleBackColor = true;
            // 
            // backwardButton
            // 
            backwardButton.Location = new Point(112, 116);
            backwardButton.Name = "backwardButton";
            backwardButton.Size = new Size(96, 48);
            backwardButton.TabIndex = 4;
            backwardButton.Text = "Back (S)";
            backwardButton.UseVisualStyleBackColor = true;
            // 
            // speedLabel
            // 
            speedLabel.Location = new Point(314, 8);
            speedLabel.Name = "speedLabel";
            speedLabel.Size = new Size(45, 34);
            speedLabel.TabIndex = 5;
            speedLabel.Text = "Speed";
            speedLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // speedSlider
            // 
            speedSlider.Location = new Point(314, 44);
            speedSlider.Name = "speedSlider";
            speedSlider.Size = new Size(45, 130);
            speedSlider.TabIndex = 6;
            speedSlider.Orientation = Orientation.Vertical;
            speedSlider.Minimum = 20;
            speedSlider.Maximum = 100;
            speedSlider.Value = 70;
            speedSlider.TickFrequency = 10;
            speedSlider.Scroll += SpeedSlider_Scroll;
            // 
            // headLabel
            // 
            headLabel.Location = new Point(359, 8);
            headLabel.Name = "headLabel";
            headLabel.Size = new Size(45, 34);
            headLabel.TabIndex = 7;
            headLabel.Text = "Head";
            headLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // headSlider
            // 
            headSlider.Location = new Point(359, 44);
            headSlider.Name = "headSlider";
            headSlider.Size = new Size(45, 130);
            headSlider.TabIndex = 8;
            headSlider.Orientation = Orientation.Vertical;
            headSlider.Minimum = -25;
            headSlider.Maximum = 44;
            headSlider.TickFrequency = 10;
            headSlider.Scroll += HeadSlider_Scroll;
            // 
            // armLabel
            // 
            armLabel.Location = new Point(403, 8);
            armLabel.Name = "armLabel";
            armLabel.Size = new Size(45, 34);
            armLabel.TabIndex = 9;
            armLabel.Text = "Arm";
            armLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // armSlider
            // 
            armSlider.Location = new Point(403, 44);
            armSlider.Name = "armSlider";
            armSlider.Size = new Size(45, 130);
            armSlider.TabIndex = 10;
            armSlider.Orientation = Orientation.Vertical;
            armSlider.Minimum = 32;
            armSlider.Maximum = 92;
            armSlider.Value = 32;
            armSlider.TickFrequency = 10;
            armSlider.Scroll += ArmSlider_Scroll;
            // 
            // alertLabel
            // 
            alertLabel.Location = new Point(504, 274);
            alertLabel.Name = "alertLabel";
            alertLabel.Size = new Size(440, 66);
            alertLabel.TabIndex = 5;
            alertLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            // 
            // cameraPicture
            // 
            cameraPicture.BackColor = Color.Black;
            cameraPicture.Location = new Point(12, 84);
            cameraPicture.Name = "cameraPicture";
            cameraPicture.Size = new Size(480, 360);
            cameraPicture.SizeMode = PictureBoxSizeMode.Zoom;
            cameraPicture.TabStop = false;
            // 
            // photoButton
            // 
            photoButton.Enabled = false;
            photoButton.Location = new Point(392, 452);
            photoButton.Name = "photoButton";
            photoButton.Size = new Size(100, 28);
            photoButton.TabIndex = 8;
            photoButton.Text = "Save photo";
            photoButton.UseVisualStyleBackColor = true;
            photoButton.Click += PhotoButton_Click;
            // 
            // speechTextBox
            // 
            speechTextBox.Enabled = false;
            speechTextBox.Location = new Point(504, 454);
            speechTextBox.MaxLength = 300;
            speechTextBox.Name = "speechTextBox";
            speechTextBox.PlaceholderText = "Type something for Cozmo to say";
            speechTextBox.Size = new Size(360, 23);
            speechTextBox.TabIndex = 6;
            speechTextBox.Enter += SpeechTextBox_Enter;
            speechTextBox.KeyDown += SpeechTextBox_KeyDown;
            // 
            // sayButton
            // 
            sayButton.Enabled = false;
            sayButton.Location = new Point(872, 452);
            sayButton.Name = "sayButton";
            sayButton.Size = new Size(80, 28);
            sayButton.TabIndex = 7;
            sayButton.Text = "Say";
            sayButton.UseVisualStyleBackColor = true;
            sayButton.Click += SayButton_Click;
            // 
            // batteryLabel
            // 
            batteryLabel.Location = new Point(504, 18);
            batteryLabel.Name = "batteryLabel";
            batteryLabel.Size = new Size(440, 20);
            // 
            // emotionLabel
            // 
            emotionLabel.Location = new Point(12, 458);
            emotionLabel.Name = "emotionLabel";
            emotionLabel.Size = new Size(58, 20);
            emotionLabel.Text = "Emotion";
            // 
            // emotionList
            // 
            emotionList.DropDownStyle = ComboBoxStyle.DropDownList;
            emotionList.Enabled = false;
            emotionList.Location = new Point(72, 454);
            emotionList.MaxDropDownItems = 10;
            emotionList.Name = "emotionList";
            emotionList.Size = new Size(120, 23);
            emotionList.TabIndex = 7;
            emotionList.SelectionChangeCommitted += EmotionList_SelectionChangeCommitted;
            // 
            // screenTextBox
            // 
            screenTextBox.Location = new Point(12, 6);
            screenTextBox.Name = "screenTextBox";
            screenTextBox.Size = new Size(250, 23);
            screenTextBox.TabIndex = 0;
            screenTextBox.MaxLength = 300;
            screenTextBox.PlaceholderText = "Text for his screen";
            screenTextBox.Enter += SpeechTextBox_Enter;
            screenTextBox.KeyDown += ScreenTextBox_KeyDown;
            // 
            // showTextButton
            // 
            showTextButton.Location = new Point(270, 4);
            showTextButton.Name = "showTextButton";
            showTextButton.Size = new Size(90, 28);
            showTextButton.TabIndex = 1;
            showTextButton.Text = "Show text";
            showTextButton.UseVisualStyleBackColor = true;
            showTextButton.Click += ShowTextButton_Click;
            // 
            // iconList
            // 
            iconList.Location = new Point(504, 6);
            iconList.Name = "iconList";
            iconList.Size = new Size(100, 23);
            iconList.TabIndex = 2;
            iconList.DropDownStyle = ComboBoxStyle.DropDownList;
            iconList.MaxDropDownItems = 13;
            // 
            // showIconButton
            // 
            showIconButton.Location = new Point(610, 4);
            showIconButton.Name = "showIconButton";
            showIconButton.Size = new Size(84, 28);
            showIconButton.TabIndex = 3;
            showIconButton.Text = "Show icon";
            showIconButton.UseVisualStyleBackColor = true;
            showIconButton.Click += ShowIconButton_Click;
            // 
            // showPictureButton
            // 
            showPictureButton.Location = new Point(702, 4);
            showPictureButton.Name = "showPictureButton";
            showPictureButton.Size = new Size(110, 28);
            showPictureButton.TabIndex = 4;
            showPictureButton.Text = "Show picture...";
            showPictureButton.UseVisualStyleBackColor = true;
            showPictureButton.Click += ShowPictureButton_Click;
            // 
            // showEyesButton
            // 
            showEyesButton.Location = new Point(820, 4);
            showEyesButton.Name = "showEyesButton";
            showEyesButton.Size = new Size(132, 28);
            showEyesButton.TabIndex = 5;
            showEyesButton.Text = "Back to eyes";
            showEyesButton.UseVisualStyleBackColor = true;
            showEyesButton.Click += ShowEyesButton_Click;
            // 
            // reactionsPanel
            // 
            reactionsPanel.Enabled = false;
            reactionsPanel.Location = new Point(9, 565);
            reactionsPanel.Name = "reactionsPanel";
            reactionsPanel.Size = new Size(950, 72);
            reactionsPanel.TabIndex = 13;
            // 
            // screenPanel
            // 
            screenPanel.Controls.Add(screenTextBox);
            screenPanel.Controls.Add(showTextButton);
            screenPanel.Controls.Add(iconList);
            screenPanel.Controls.Add(showIconButton);
            screenPanel.Controls.Add(showPictureButton);
            screenPanel.Controls.Add(showEyesButton);
            screenPanel.Enabled = false;
            screenPanel.Location = new Point(0, 526);
            screenPanel.Name = "screenPanel";
            screenPanel.Size = new Size(964, 38);
            screenPanel.TabIndex = 12;
            // 
            // volumeLabel
            // 
            volumeLabel.Location = new Point(204, 458);
            volumeLabel.Name = "volumeLabel";
            volumeLabel.Size = new Size(72, 20);
            volumeLabel.Text = "Volume %";
            // 
            // volumeNumber
            // 
            volumeNumber.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            volumeNumber.Location = new Point(278, 454);
            volumeNumber.Name = "volumeNumber";
            volumeNumber.Size = new Size(56, 23);
            volumeNumber.TabIndex = 7;
            volumeNumber.ValueChanged += VolumeNumber_ValueChanged;
            // 
            // talkButton
            // 
            talkButton.Location = new Point(504, 350);
            talkButton.Name = "talkButton";
            talkButton.Size = new Size(110, 42);
            talkButton.TabIndex = 9;
            talkButton.Text = "Hold to talk";
            talkButton.UseVisualStyleBackColor = true;
            talkButton.MouseDown += TalkButton_MouseDown;
            talkButton.MouseUp += TalkButton_MouseUp;
            // 
            // heardTextBox
            // 
            heardTextBox.Location = new Point(622, 350);
            heardTextBox.Multiline = true;
            heardTextBox.Name = "heardTextBox";
            heardTextBox.PlaceholderText = "What you say appears here";
            heardTextBox.ReadOnly = true;
            heardTextBox.ScrollBars = ScrollBars.Vertical;
            heardTextBox.Size = new Size(330, 88);
            heardTextBox.TabStop = false;
            // 
            // distanceNumber
            // 
            distanceNumber.Location = new Point(12, 6);
            distanceNumber.Name = "distanceNumber";
            distanceNumber.Size = new Size(70, 23);
            distanceNumber.TabIndex = 0;
            distanceNumber.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            distanceNumber.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            distanceNumber.Value = new decimal(new int[] { 100, 0, 0, 0 });
            distanceNumber.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // driveDistanceButton
            // 
            driveDistanceButton.Location = new Point(88, 4);
            driveDistanceButton.Name = "driveDistanceButton";
            driveDistanceButton.Size = new Size(90, 28);
            driveDistanceButton.TabIndex = 1;
            driveDistanceButton.Text = "Drive mm";
            driveDistanceButton.UseVisualStyleBackColor = true;
            driveDistanceButton.Click += DriveDistanceButton_Click;
            // 
            // angleNumber
            // 
            angleNumber.Location = new Point(204, 6);
            angleNumber.Name = "angleNumber";
            angleNumber.Size = new Size(60, 23);
            angleNumber.TabIndex = 2;
            angleNumber.Minimum = new decimal(new int[] { 360, 0, 0, int.MinValue });
            angleNumber.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            angleNumber.Value = new decimal(new int[] { 90, 0, 0, 0 });
            angleNumber.Increment = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // turnAngleButton
            // 
            turnAngleButton.Location = new Point(270, 4);
            turnAngleButton.Name = "turnAngleButton";
            turnAngleButton.Size = new Size(90, 28);
            turnAngleButton.TabIndex = 3;
            turnAngleButton.Text = "Turn °";
            turnAngleButton.UseVisualStyleBackColor = true;
            turnAngleButton.Click += TurnAngleButton_Click;
            // 
            // chirpList
            // 
            chirpList.Location = new Point(504, 6);
            chirpList.Name = "chirpList";
            chirpList.Size = new Size(100, 23);
            chirpList.TabIndex = 5;
            chirpList.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // chirpButton
            // 
            chirpButton.Location = new Point(610, 4);
            chirpButton.Name = "chirpButton";
            chirpButton.Size = new Size(64, 28);
            chirpButton.TabIndex = 6;
            chirpButton.Text = "Chirp";
            chirpButton.UseVisualStyleBackColor = true;
            chirpButton.Click += ChirpButton_Click;
            // 
            // lightColorList
            // 
            lightColorList.Location = new Point(692, 6);
            lightColorList.Name = "lightColorList";
            lightColorList.Size = new Size(90, 23);
            lightColorList.TabIndex = 7;
            lightColorList.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // lightEffectList
            // 
            lightEffectList.Location = new Point(788, 6);
            lightEffectList.Name = "lightEffectList";
            lightEffectList.Size = new Size(84, 23);
            lightEffectList.TabIndex = 8;
            lightEffectList.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // lightsButton
            // 
            lightsButton.Location = new Point(878, 4);
            lightsButton.Name = "lightsButton";
            lightsButton.Size = new Size(74, 28);
            lightsButton.TabIndex = 9;
            lightsButton.Text = "Lights";
            lightsButton.UseVisualStyleBackColor = true;
            lightsButton.Click += LightsButton_Click;
            // 
            // listenButton
            // 
            listenButton.Location = new Point(504, 396);
            listenButton.Name = "listenButton";
            listenButton.Size = new Size(110, 42);
            listenButton.TabIndex = 10;
            listenButton.Text = "Listen";
            listenButton.UseVisualStyleBackColor = true;
            listenButton.Click += ListenButton_Click;
            // 
            // actionsPanel
            // 
            actionsPanel.Controls.Add(distanceNumber);
            actionsPanel.Controls.Add(driveDistanceButton);
            actionsPanel.Controls.Add(angleNumber);
            actionsPanel.Controls.Add(turnAngleButton);
            actionsPanel.Controls.Add(chirpList);
            actionsPanel.Controls.Add(chirpButton);
            actionsPanel.Controls.Add(lightColorList);
            actionsPanel.Controls.Add(lightEffectList);
            actionsPanel.Controls.Add(lightsButton);
            actionsPanel.Enabled = false;
            actionsPanel.Location = new Point(0, 488);
            actionsPanel.Name = "actionsPanel";
            actionsPanel.Size = new Size(964, 38);
            actionsPanel.TabIndex = 11;
            // 
            // controlsPanel
            // 
            controlsPanel.Controls.Add(forwardButton);
            controlsPanel.Controls.Add(leftButton);
            controlsPanel.Controls.Add(stopButton);
            controlsPanel.Controls.Add(rightButton);
            controlsPanel.Controls.Add(backwardButton);
            controlsPanel.Controls.Add(speedLabel);
            controlsPanel.Controls.Add(speedSlider);
            controlsPanel.Controls.Add(headLabel);
            controlsPanel.Controls.Add(headSlider);
            controlsPanel.Controls.Add(armLabel);
            controlsPanel.Controls.Add(armSlider);
            controlsPanel.Enabled = false;
            controlsPanel.Location = new Point(504, 84);
            controlsPanel.Name = "controlsPanel";
            controlsPanel.Size = new Size(448, 180);
            controlsPanel.TabIndex = 4;
            // 
            // updateTimer
            // 
            updateTimer.Interval = 50;
            updateTimer.Tick += UpdateTimer_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 644);
            Controls.Add(connectButton);
            Controls.Add(disconnectButton);
            Controls.Add(sensorsButton);
            Controls.Add(settingsButton);
            Controls.Add(statusLabel);
            Controls.Add(alertLabel);
            Controls.Add(controlsPanel);
            Controls.Add(cameraPicture);
            Controls.Add(photoButton);
            Controls.Add(speechTextBox);
            Controls.Add(sayButton);
            Controls.Add(batteryLabel);
            Controls.Add(volumeLabel);
            Controls.Add(volumeNumber);
            Controls.Add(screenPanel);
            Controls.Add(reactionsPanel);
            Controls.Add(emotionLabel);
            Controls.Add(emotionList);
            Controls.Add(talkButton);
            Controls.Add(heardTextBox);
            Controls.Add(listenButton);
            Controls.Add(actionsPanel);
            KeyPreview = true;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cozmo";
            Deactivate += MainForm_Deactivate;
            FormClosed += MainForm_FormClosed;
            KeyDown += MainForm_KeyDown;
            KeyUp += MainForm_KeyUp;
            ((System.ComponentModel.ISupportInitialize)cameraPicture).EndInit();
            ((System.ComponentModel.ISupportInitialize)headSlider).EndInit();
            ((System.ComponentModel.ISupportInitialize)armSlider).EndInit();
            ((System.ComponentModel.ISupportInitialize)distanceNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)angleNumber).EndInit();
            actionsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)volumeNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)speedSlider).EndInit();
            screenPanel.ResumeLayout(false);
            screenPanel.PerformLayout();
            controlsPanel.ResumeLayout(false);
            controlsPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button connectButton;
        private Button disconnectButton;
        private Button sensorsButton;
        private Button settingsButton;
        private Label statusLabel;
        private Button forwardButton;
        private Button leftButton;
        private Button stopButton;
        private Button rightButton;
        private Button backwardButton;
        private Label headLabel;
        private TrackBar headSlider;
        private Label speedLabel;
        private TrackBar speedSlider;
        private Label armLabel;
        private TrackBar armSlider;
        private Label alertLabel;
        private PictureBox cameraPicture;
        private Button photoButton;
        private TextBox speechTextBox;
        private Button sayButton;
        private Label batteryLabel;
        private Label volumeLabel;
        private NumericUpDown volumeNumber;
        private TextBox screenTextBox;
        private Button showTextButton;
        private ComboBox iconList;
        private Button showIconButton;
        private Button showPictureButton;
        private Button showEyesButton;
        private Panel screenPanel;
        private FlowLayoutPanel reactionsPanel;
        private Label emotionLabel;
        private ComboBox emotionList;
        private Button talkButton;
        private TextBox heardTextBox;
        private NumericUpDown distanceNumber;
        private Button driveDistanceButton;
        private NumericUpDown angleNumber;
        private Button turnAngleButton;
        private ComboBox chirpList;
        private Button chirpButton;
        private ComboBox lightColorList;
        private ComboBox lightEffectList;
        private Button lightsButton;
        private Button listenButton;
        private Panel actionsPanel;
        private Panel controlsPanel;
        private System.Windows.Forms.Timer updateTimer;
    }
}
