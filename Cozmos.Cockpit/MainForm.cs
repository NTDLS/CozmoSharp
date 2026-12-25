using Cozmos.Library;
using Cozmos.Library.Face;
using Cozmos.Library.Listening;
using Cozmos.Library.Reactions;
using Cozmos.Library.Speech;
using Icon = Cozmos.Library.Face.Icon;  // Windows also has something called Icon

namespace Cozmos.Cockpit
{
    public partial class MainForm : Form
    {
        /// <summary>How long his screen shows text, icons and pictures.</summary>
        private const float ShowSeconds = 5;

        private readonly CozmoRobot _robot = new CozmoRobot();
        private readonly Listener _listener = new Listener();
        private readonly Steering _steering;
        private readonly CockpitSettings _settings;
        private readonly string _settingsFile;
        private SensorForm? _sensorForm;
        private byte[]? _shownJpeg;
        private bool _wasReconnecting;
        private Task _startListening = Task.CompletedTask;

        /// <param name="settingsFile">Where the settings are kept. It doesn't have to exist yet.</param>
        public MainForm(string settingsFile)
        {
            InitializeComponent();
            _settingsFile = settingsFile;
            _settings = CockpitSettings.Load(settingsFile);
            ModelFile.Folder = _settings.LocalModelsFolder;
            _steering = new Steering(_robot.Drive, _robot.Stop);

            SetUpDriveButton(forwardButton, Direction.Forward);
            SetUpDriveButton(backwardButton, Direction.Backward);
            SetUpDriveButton(leftButton, Direction.Left);
            SetUpDriveButton(rightButton, Direction.Right);

            AddReactionButtons();
            volumeNumber.Value = _robot.VolumePercent;
            UseSpeedSlider();
            emotionList.DataSource = Enum.GetValues<Emotion>();
            iconList.DataSource = Enum.GetValues<Icon>();
            chirpList.DataSource = Enum.GetValues<Chirp>();
            lightEffectList.DataSource = Enum.GetValues<LightEffect>();
            lightColorList.DataSource = new[] { "Red", "Orange", "Yellow", "Lime", "Cyan", "Blue", "Magenta", "White", "Black" };
        }

        // ---------------------------------------------------------------- Connecting

        private async void ConnectButton_Click(object? sender, EventArgs e)
        {
            connectButton.Enabled = false;
            statusLabel.Text = "Connecting...";
            try
            {
                // Connecting waits for Cozmo, so it runs in the background to keep the window alive.
                await Task.Run(_robot.Connect);
                statusLabel.Text = $"Connected. Firmware {_robot.FirmwareVersion}, serial number {_robot.SerialNumber:X8}";
                disconnectButton.Enabled = true;
                ShowHeadPosition();
                SetControlsEnabled(true);
                stopButton.Focus();  // so that W/A/S/D drive, instead of typing in the speech box
                updateTimer.Start();
            }
            catch (CozmoException exception)
            {
                statusLabel.Text = exception.Message;
                connectButton.Enabled = true;
            }
        }

        private async void DisconnectButton_Click(object? sender, EventArgs e)
        {
            disconnectButton.Enabled = false;
            SetControlsEnabled(false);
            updateTimer.Stop();
            _steering.Stop();
            alertLabel.Text = "";
            batteryLabel.Text = "";
            _wasReconnecting = false;

            await Task.Run(_robot.Disconnect);
            statusLabel.Text = "Not connected";
            connectButton.Enabled = true;
        }

        private void SetControlsEnabled(bool enabled)
        {
            controlsPanel.Enabled = enabled;
            photoButton.Enabled = enabled;
            speechTextBox.Enabled = enabled;
            sayButton.Enabled = enabled;
            actionsPanel.Enabled = enabled;
            screenPanel.Enabled = enabled;
            reactionsPanel.Enabled = enabled;
            emotionList.Enabled = enabled;
        }

        /// <summary>
        /// Runs something that takes a while in the background, with its button turned off
        /// until it is done.
        /// </summary>
        private async Task RunInBackground(Button button, Action action)
        {
            stopButton.Focus();
            button.Enabled = false;
            try
            {
                await Task.Run(action);
            }
            catch (CozmoException exception)
            {
                statusLabel.Text = exception.Message;
            }
            button.Enabled = true;
        }

        private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _robot.Dispose();
            _listener.Dispose();
        }

        // ---------------------------------------------------------------- Driving

        /// <summary>He drives while the mouse button is held down on one of these.</summary>
        private void SetUpDriveButton(Button button, Direction direction)
        {
            button.MouseDown += (sender, e) => _steering.Press(direction);
            button.MouseUp += (sender, e) => _steering.Release(direction);
        }

        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (!controlsPanel.Enabled || speechTextBox.Focused || screenTextBox.Focused)
            {
                return;
            }

            Direction? direction = GetDirection(e.KeyCode);
            if (direction != null)
            {
                _steering.Press(direction.Value);
                e.SuppressKeyPress = true;  // keeps the key away from the selected control
            }
            else if (e.KeyCode == Keys.Space)
            {
                _steering.Stop();
                e.SuppressKeyPress = true;  // otherwise Space would also click the selected button
            }
        }

        private void MainForm_KeyUp(object? sender, KeyEventArgs e)
        {
            Direction? direction = GetDirection(e.KeyCode);
            if (direction != null)
            {
                _steering.Release(direction.Value);
            }
        }

        private static Direction? GetDirection(Keys key)
        {
            switch (key)
            {
                case Keys.W: return Direction.Forward;
                case Keys.S: return Direction.Backward;
                case Keys.A: return Direction.Left;
                case Keys.D: return Direction.Right;
                default: return null;
            }
        }

        private void StopButton_Click(object? sender, EventArgs e)
        {
            _steering.Stop();
        }

        private void MainForm_Deactivate(object? sender, EventArgs e)
        {
            // We cannot see a key being released while another window is active.
            _steering.Stop();
        }

        private void UpdateTimer_Tick(object? sender, EventArgs e)
        {
            _steering.Update();
            ShowConnection();
            ShowBattery();
            ShowAlert();
            ShowPicture();
        }

        /// <summary>He reconnects by himself, so this only has to say so.</summary>
        private void ShowConnection()
        {
            bool isReconnecting = _robot.IsReconnecting;
            if (isReconnecting && !_wasReconnecting)
            {
                statusLabel.Text = "Contact lost. Reconnecting...";
            }
            else if (_wasReconnecting && !isReconnecting)
            {
                statusLabel.Text = $"Connected again at {DateTime.Now:T}";
                ShowHeadPosition();
            }
            _wasReconnecting = isReconnecting;
        }

        private void ShowBattery()
        {
            SensorState? sensors = _robot.Sensors;
            if (sensors == null)
            {
                batteryLabel.Text = "";
            }
            else if (_robot.IsBatteryLow)
            {
                batteryLabel.ForeColor = Color.Red;
                batteryLabel.Text = $"Battery low ({sensors.BatteryVolts:F1} V): put him on his charger";
            }
            else
            {
                batteryLabel.ForeColor = SystemColors.ControlText;
                batteryLabel.Text = $"Battery {sensors.BatteryVolts:F1} V" + (sensors.IsCharging ? ", charging" : "");
            }
        }

        private void ShowAlert()
        {
            List<Hazard> hazards = _robot.GetHazards();
            if (hazards.Count == 0 && !_steering.IsRefused)
            {
                alertLabel.ForeColor = Color.Green;
                alertLabel.Text = "All clear";
                return;
            }

            List<string> messages = hazards.Select(HazardText.Describe).ToList();
            if (hazards.Contains(Hazard.Edge))
            {
                messages.Add("You can back away");
            }
            if (_steering.IsRefused)
            {
                messages.Add("Let go of the controls");
            }
            alertLabel.ForeColor = Color.Red;
            alertLabel.Text = string.Join(Environment.NewLine, messages);
        }

        // ---------------------------------------------------------------- Set moves

        private async void DriveDistanceButton_Click(object? sender, EventArgs e)
        {
            float millimeters = (float)distanceNumber.Value;
            float wheelSpeed = _steering.DriveSpeed;
            await RunMove(driveDistanceButton, () => _robot.DriveDistance(millimeters, wheelSpeed));
        }

        private async void TurnAngleButton_Click(object? sender, EventArgs e)
        {
            float degrees = (float)angleNumber.Value;
            float wheelSpeed = _steering.TurnSpeed;
            await RunMove(turnAngleButton, () => _robot.Turn(degrees, wheelSpeed));
        }

        private async Task RunMove(Button button, Func<MoveResult> move)
        {
            statusLabel.Text = "Moving...";
            MoveResult? result = null;
            await RunInBackground(button, () => result = move());
            if (result != null)
            {
                statusLabel.Text = result.Message;
            }
        }

        // ---------------------------------------------------------------- Emotions, chirps and lights

        private void VolumeNumber_ValueChanged(object? sender, EventArgs e)
        {
            _robot.VolumePercent = (int)volumeNumber.Value;
        }

        private void EmotionList_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            _robot.Emotion = (Emotion)emotionList.SelectedItem!;
        }

        private async void ChirpButton_Click(object? sender, EventArgs e)
        {
            Chirp chirp = (Chirp)chirpList.SelectedItem!;
            await RunInBackground(chirpButton, () => _robot.PlayChirp(chirp));
        }

        private void LightsButton_Click(object? sender, EventArgs e)
        {
            Color color = Color.FromName((string)lightColorList.SelectedItem!);
            _robot.SetBackLights(color, (LightEffect)lightEffectList.SelectedItem!);
        }

        // ---------------------------------------------------------------- Reactions

        /// <summary>Adds a button for every reaction, so a new one shows up by itself.</summary>
        private void AddReactionButtons()
        {
            foreach (Reaction reaction in Enum.GetValues<Reaction>())
            {
                Button button = new Button
                {
                    Text = GetButtonText(reaction),
                    Size = new Size(112, 28),
                    UseVisualStyleBackColor = true
                };
                button.Click += async (sender, e) => await React(reaction);
                reactionsPanel.Controls.Add(button);
            }
        }

        /// <summary>Turns "FallAsleep" into "Fall asleep".</summary>
        private static string GetButtonText(Reaction reaction)
        {
            string name = reaction.ToString();
            string text = name.Substring(0, 1);
            foreach (char letter in name.Substring(1))
            {
                text += char.IsUpper(letter) ? " " + char.ToLower(letter) : letter;
            }
            return text;
        }

        private async Task React(Reaction reaction)
        {
            stopButton.Focus();
            reactionsPanel.Enabled = false;  // one at a time
            try
            {
                ReactionResult result = await Task.Run(() => _robot.React(reaction));
                statusLabel.Text = result.Message;
            }
            catch (CozmoException exception)
            {
                statusLabel.Text = exception.Message;
            }
            reactionsPanel.Enabled = controlsPanel.Enabled;
            emotionList.SelectedItem = _robot.Emotion;
            ShowHeadPosition();
        }

        // ---------------------------------------------------------------- Screen

        private void ScreenTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                showTextButton.PerformClick();
                e.SuppressKeyPress = true;  // stops Windows from beeping
            }
            else if (e.KeyCode == Keys.Escape)
            {
                stopButton.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void ShowTextButton_Click(object? sender, EventArgs e)
        {
            ShowOnScreen(() => _robot.ShowText(screenTextBox.Text, ShowSeconds));
        }

        private void ShowIconButton_Click(object? sender, EventArgs e)
        {
            Icon icon = (Icon)iconList.SelectedItem!;
            ShowOnScreen(() => _robot.ShowIcon(icon, ShowSeconds));
        }

        private void ShowPictureButton_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Choose a picture for Cozmo's screen",
                Filter = "Pictures|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                ShowPictureFile(dialog.FileName);
            }
        }

        private void ShowPictureFile(string file)
        {
            try
            {
                using Bitmap picture = new Bitmap(file);
                ShowOnScreen(() => _robot.ShowImage(picture, ShowSeconds));
            }
            catch (ArgumentException)
            {
                statusLabel.Text = "That file is not a picture that Windows can read.";
            }
        }

        private void ShowEyesButton_Click(object? sender, EventArgs e)
        {
            ShowOnScreen(_robot.ShowEyes);
        }

        private void ShowOnScreen(Action show)
        {
            stopButton.Focus();  // the keys drive again
            try
            {
                show();
            }
            catch (CozmoException exception)
            {
                statusLabel.Text = exception.Message;
            }
        }

        // ---------------------------------------------------------------- Speed, head and arm

        // The sliders use the Scroll event, which only happens when the user moves them.

        private void SpeedSlider_Scroll(object? sender, EventArgs e)
        {
            UseSpeedSlider();
        }

        /// <summary>The slider is a percentage of his top speed. It is for driving by hand and for set moves.</summary>
        private void UseSpeedSlider()
        {
            _steering.DriveSpeed = Reflexes.MaxForwardSpeed * speedSlider.Value / 100;
            speedLabel.Text = $"Speed {speedSlider.Value}%";
        }

        private void HeadSlider_Scroll(object? sender, EventArgs e)
        {
            _robot.SetHeadAngle(headSlider.Value);
            headLabel.Text = $"Head {headSlider.Value}°";
        }

        private void ArmSlider_Scroll(object? sender, EventArgs e)
        {
            _robot.SetArmHeight(armSlider.Value);
            armLabel.Text = $"Arm{Environment.NewLine}{armSlider.Value} mm";
        }

        /// <summary>Puts the slider where his head already is, without moving his head.</summary>
        private void ShowHeadPosition()
        {
            if (_robot.Sensors != null)
            {
                int degrees = (int)Math.Round(_robot.Sensors.HeadAngleDegrees);
                headSlider.Value = Math.Clamp(degrees, headSlider.Minimum, headSlider.Maximum);
                headLabel.Text = $"Head {headSlider.Value}°";
            }
        }

        // ---------------------------------------------------------------- Camera

        private void ShowPicture()
        {
            byte[]? jpeg = _robot.LatestJpeg;
            if (jpeg == null || jpeg == _shownJpeg)
            {
                return;
            }
            _shownJpeg = jpeg;

            Image? oldPicture = cameraPicture.Image;
            cameraPicture.Image = Image.FromStream(new MemoryStream(jpeg));
            oldPicture?.Dispose();
        }

        private async void PhotoButton_Click(object? sender, EventArgs e)
        {
            photoButton.Enabled = false;
            try
            {
                byte[] jpeg = await Task.Run(_robot.TakePhoto);

                string pictures = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                string folder = Path.Combine(pictures, "Cozmo");
                Directory.CreateDirectory(folder);
                string file = Path.Combine(folder, $"Cozmo {DateTime.Now:yyyy-MM-dd HH-mm-ss}.jpg");
                File.WriteAllBytes(file, jpeg);
                statusLabel.Text = $"Saved {file}";

                // The status line is far from the button, so the button says it too.
                photoButton.Text = "Saved!";
                await Task.Delay(1500);
            }
            catch (Exception exception) when (exception is CozmoException || exception is IOException)
            {
                statusLabel.Text = exception.Message;
            }
            photoButton.Text = "Save photo";
            photoButton.Enabled = controlsPanel.Enabled;
        }

        // ---------------------------------------------------------------- Speech

        private void SpeechTextBox_Enter(object? sender, EventArgs e)
        {
            // While typing, the keys no longer drive, so we would not see one being released.
            _steering.Stop();
        }

        private void SpeechTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                sayButton.PerformClick();
                e.SuppressKeyPress = true;  // stops Windows from beeping
            }
            else if (e.KeyCode == Keys.Escape)
            {
                stopButton.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private async void SayButton_Click(object? sender, EventArgs e)
        {
            string text = speechTextBox.Text.Trim();
            stopButton.Focus();  // the keys drive again
            if (text == "")
            {
                return;
            }

            speechTextBox.Clear();
            await SayAsync(text);
        }

        private async Task SayAsync(string text)
        {
            sayButton.Enabled = false;
            try
            {
                await Task.Run(() => _robot.Say(text));
            }
            catch (CozmoException exception)
            {
                statusLabel.Text = exception.Message;
            }
            sayButton.Enabled = controlsPanel.Enabled;
        }

        // ---------------------------------------------------------------- Listening

        // With this button, the microphone is only on while the button is held down. Then Cozmo says what he heard.

        private void TalkButton_MouseDown(object? sender, MouseEventArgs e)
        {
            talkButton.Text = "Listening...";
            _startListening = Task.Run(_listener.Start);
        }

        private async void TalkButton_MouseUp(object? sender, MouseEventArgs e)
        {
            talkButton.Enabled = false;
            listenButton.Enabled = false;
            talkButton.Text = SpeechModel.IsDownloaded ? "Thinking..." : "Downloading...";
            string text = "";
            try
            {
                await _startListening;
                text = await Task.Run(_listener.Stop);
                ShowHeardText(text);
            }
            catch (CozmoException exception)
            {
                heardTextBox.Text = exception.Message;
            }
            talkButton.Text = "Hold to talk";
            talkButton.Enabled = true;
            listenButton.Enabled = true;

            if (text != "")
            {
                await SayAsync(text);  // tells if he isn't connected
            }
        }

        /// <summary>With this button, listening ends by itself when you stop talking.</summary>
        private async void ListenButton_Click(object? sender, EventArgs e)
        {
            talkButton.Enabled = false;
            listenButton.Enabled = false;
            listenButton.Text = "Listening...";
            try
            {
                ShowHeardText(await Task.Run(() => _listener.ListenOnce(TimeSpan.FromSeconds(10))));
            }
            catch (CozmoException exception)
            {
                heardTextBox.Text = exception.Message;
            }
            listenButton.Text = "Listen";
            talkButton.Enabled = true;
            listenButton.Enabled = true;
        }

        private void ShowHeardText(string text)
        {
            heardTextBox.Text = text == "" ? "(I did not hear anything)" : text;
        }

        // ---------------------------------------------------------------- Settings

        private void SettingsButton_Click(object? sender, EventArgs e)
        {
            using SettingsForm form = new SettingsForm(_settings.LocalModelsFolder);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            _settings.LocalModelsFolder = form.LocalModelsFolder;
            ModelFile.Folder = form.LocalModelsFolder;
            try
            {
                _settings.Save(_settingsFile);
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                statusLabel.Text = $"The settings could not be saved: {exception.Message}";
            }
        }

        // ---------------------------------------------------------------- Sensors

        private void SensorsButton_Click(object? sender, EventArgs e)
        {
            if (_sensorForm == null || _sensorForm.IsDisposed)
            {
                _sensorForm = new SensorForm(_robot);
            }
            _sensorForm.Show();
            _sensorForm.BringToFront();
        }
    }
}
