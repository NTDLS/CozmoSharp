using Cozmos.Agent;
using Cozmos.Agent.Model;
using Cozmos.Agent.Storage;
using Cozmos.Agent.Tools;
using Cozmos.Chat.Forms;
using Cozmos.Library;
using Cozmos.Library.Listening;
using Microsoft.Web.WebView2.Core;
using NTDLS.WinFormsHelpers;
using System.ComponentModel;
using System.Diagnostics;

namespace Cozmos.Chat
{
    public partial class ChatForm : Form
    {
        private const int MaxTitleLength = 40;

        /// <summary>How many older messages appear at a time when you scroll up.</summary>
        private const int OlderMessages = 100;

        private const string WebViewDownload = "https://go.microsoft.com/fwlink/p/?LinkId=2124703";

        private readonly CozmoDatabase _database;
        private readonly string _webViewFolder;
        private readonly ChatPage _page;
        private readonly CozmoRobot _robot = new CozmoRobot();
        private readonly Listener _listener = new Listener();
        private readonly Inbox _inbox = new Inbox();
        private readonly ToolBox _tools;
        private readonly AppSettings _appSettings;

        /// <summary>The open conversation, or null for a new one that isn't saved yet.</summary>
        private Conversation? _conversation;

        /// <summary>What the user chose for the new chat. Null if they weren't asked yet.</summary>
        private int? _newPersonalityId;

        /// <summary>The message that is being written, or the tool that is being used.</summary>
        private ChatMessage? _unfinished;

        /// <summary>What the user should still see when the reply is done, such as a problem.</summary>
        private string _notice = "";

        private string _busyText = "";

        private byte[]? _shownJpeg;
        private CancellationTokenSource? _stopReply;
        private Task _sending = Task.CompletedTask;
        private bool _isFillingLists;

        /// <summary>Turns the microphone on. Null when the speak button is not held down.</summary>
        private Task? _startListening;

        /// <param name="webViewFolder">Where the WebView2 keeps its own files.</param>
        public ChatForm(CozmoDatabase database, string webViewFolder)
        {
            InitializeComponent();

            Theming.InitializeForm(this);

            _database = database;
            _webViewFolder = webViewFolder;
            _page = new ChatPage(webView);
            _page.OlderNeeded += ShowOlderMessages;
            _tools = new ToolBox(new CozmoTools(_robot, _inbox));
            _appSettings = database.GetAppSettings();
            ModelFile.Folder = _appSettings.LocalModelsFolder;
            toolStripProgressBarVolume.Value = Math.Clamp(_appSettings.Volume, toolStripProgressBarVolume.Minimum, toolStripProgressBarVolume.Maximum);
            SetVolume();
        }

        private bool IsReplying => _stopReply != null;

        private async void ChatForm_Load(object? sender, EventArgs e)
        {
            splitContainer2.Panel2Collapsed = true;

            SetControlsEnabled(false);
            try
            {
                await _page.LoadAsync(_webViewFolder);
            }
            catch (Exception exception)
            {
                // Without the page there is nothing to work with, so say why and stop.
                ShowPageProblem(exception);
                Close();
                return;
            }

            ShowSessions();
            SetControlsEnabled(true);
            OpenSession(sessionList.Items.Cast<Session>().FirstOrDefault());

            if (!_database.GetModelSettings().IsComplete)
            {
                ShowStatus("Click Settings to choose your model server.");
            }
        }

        private void ShowPageProblem(Exception exception)
        {
            if (exception is WebView2RuntimeNotFoundException)
            {
                DialogResult answer = MessageBox.Show(this,
                    "This PC doesn't have Microsoft's WebView2 Runtime, which shows the chat.\n\n"
                    + "Download it from Microsoft now? Install it, and then start this program again.",
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(WebViewDownload) { UseShellExecute = true });
                }
                return;
            }

            string problem = exception is DllNotFoundException
                ? "A file of this program is missing. Copy its whole folder again."
                : "The chat page can't be shown.";
            MessageBox.Show(this, $"{problem}\n\n{exception.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void ChatForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (IsReplying)
            {
                // Stop everything first and save what is there. Then close for real.
                e.Cancel = true;
                StopReply();
                await _sending;
                Close();
            }
        }

        private void ChatForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            robotTimer.Stop();
            _robot.Dispose();
            _listener.Dispose();
        }

        // ---------------------------------------------------------------- Cozmo

        /// <summary>Saved right away, so that it isn't lost if the app doesn't close normally.</summary>
        private void SetVolume()
        {
            _robot.VolumePercent = toolStripProgressBarVolume.Value;
            _appSettings.Volume = toolStripProgressBarVolume.Value;
            _database.SaveAppSettings(_appSettings);
            //volumeLabel.Text = $"Volume {toolStripProgressBarVolume.Value}%";
        }

        /// <summary>Shows what he sees, and how he is.</summary>
        private void RobotTimer_Tick(object? sender, EventArgs e)
        {
            byte[]? jpeg = _robot.LatestJpeg;
            if (jpeg != null && jpeg != _shownJpeg)
            {
                _shownJpeg = jpeg;
                Image? oldImage = cameraPicture.Image;
                cameraPicture.Image = Image.FromStream(new MemoryStream(jpeg));
                oldImage?.Dispose();
            }
            ShowCozmoStatus(DescribeRobot());
            ShowSensors();
        }

        private string DescribeRobot()
        {
            SensorState? sensors = _robot.Sensors;
            if (_robot.IsReconnecting || !_robot.IsConnected || sensors == null)
            {
                return "Contact lost. Reconnecting...";
            }

            string battery = $"{sensors.BatteryVolts:F2} V" + (_robot.IsBatteryLow ? ", LOW" : "");
            string hazards = string.Join(", ", _robot.GetHazards().Select(HazardText.Describe));
            return hazards == "" ? battery : $"{battery}, {hazards}";
        }

        // ---------------------------------------------------------------- Sensors

        private void ShowSensors()
        {
            ShowValue("Connected", YesNo(_robot.IsConnected));

            SensorState? sensors = _robot.Sensors;
            if (sensors == null)
            {
                return;
            }

            ShowValue("Battery", $"{sensors.BatteryVolts:F2} V" + (_robot.IsBatteryLow ? " (low)" : ""));
            ShowValue("On charger", YesNo(sensors.IsOnCharger));
            ShowValue("Charging", YesNo(sensors.IsCharging));
            ShowValue("Edge detected", YesNo(sensors.IsEdgeDetected));
            ShowValue("Edge sensor", $"{sensors.EdgeSensor}");
            ShowValue("Picked up", YesNo(sensors.IsPickedUp));
            ShowValue("Falling", YesNo(sensors.IsFalling));
            ShowValue("Wheels moving", YesNo(sensors.AreWheelsMoving));
            ShowValue("Left wheel", $"{Format(sensors.LeftWheelSpeed, 0)} mm/s");
            ShowValue("Right wheel", $"{Format(sensors.RightWheelSpeed, 0)} mm/s");
            ShowValue("Head angle", $"{Format(sensors.HeadAngleDegrees, 1)}°");
            ShowValue("Arm height", $"{Format(sensors.ArmHeightMm, 0)} mm");
            ShowValue("Position", $"{Format(sensors.PositionXMm, 0)}, {Format(sensors.PositionYMm, 0)} mm");
            ShowValue("Heading", $"{Format(sensors.HeadingDegrees, 0)}°");
            ShowValue("Pitch", $"{Format(sensors.PitchDegrees, 0)}°");
            ShowValue("Acceleration", $"{Format(sensors.AccelerationX, 0)}, {Format(sensors.AccelerationY, 0)}, {Format(sensors.AccelerationZ, 0)} mm/s²");
            ShowValue("Total acceleration", $"{Format(sensors.TotalAcceleration, 0)} mm/s²");
            ShowValue("Gyro", $"{Format(sensors.GyroX, 2)}, {Format(sensors.GyroY, 2)}, {Format(sensors.GyroZ, 2)} rad/s");
        }

        /// <summary>Updates the row with this name, or adds it the first time.</summary>
        private void ShowValue(string name, string value)
        {
            ListViewItem? row = listViewSensors.Items[name];
            if (row == null)
            {
                row = new ListViewItem(name) { Name = name };
                row.SubItems.Add(value);
                listViewSensors.Items.Add(row);
            }
            else if (row.SubItems[1].Text != value)
            {
                row.SubItems[1].Text = value;
            }
        }

        private static string Format(float value, int decimals)
        {
            string text = value.ToString("F" + decimals);

            // A tiny negative number would otherwise show as "-0.00".
            return float.Parse(text) == 0 ? text.TrimStart('-') : text;
        }

        private static string YesNo(bool value)
        {
            return value ? "Yes" : "No";
        }

        // ---------------------------------------------------------------- Sessions

        private void ShowSessions()
        {
            _isFillingLists = true;
            sessionList.DataSource = _database.GetSessions();
            sessionList.DisplayMember = nameof(Session.Title);
            SelectOpenSession();
            _isFillingLists = false;
        }

        private void SelectOpenSession()
        {
            sessionList.SelectedIndex = sessionList.Items.Cast<Session>().ToList()
                .FindIndex(session => session.Id == _conversation?.Session.Id);
        }

        private void SessionList_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isFillingLists && sessionList.SelectedItem is Session session)
            {
                OpenSession(session);
            }
        }

        /// <summary>Opens the chat that is right-clicked, so that the menu is about that one.</summary>
        private void SessionList_MouseDown(object? sender, MouseEventArgs e)
        {
            int index = sessionList.IndexFromPoint(e.Location);
            if (e.Button == MouseButtons.Right && index >= 0)
            {
                sessionList.SelectedIndex = index;
            }
        }

        private void SessionMenu_Opening(object? sender, CancelEventArgs e)
        {
            e.Cancel = _conversation == null;  // a new chat has nothing to rename or delete yet
        }


        /// <summary>Opens a session, or starts a new one that is saved with its first message.</summary>
        private void OpenSession(Session? session)
        {
            _conversation = session == null ? null : CreateConversation(session);
            _newPersonalityId = null;
            _page.Show(_conversation?.Messages ?? []);

            _isFillingLists = true;
            SelectOpenSession();
            _isFillingLists = false;

            ShowPersonality();
            ShowTokenCount();
            messageTextBox.Focus();
        }

        private void ShowOlderMessages(int beforeId)
        {
            if (_conversation != null)
            {
                _page.ShowOlder(beforeId, _database.GetOlderMessages(_conversation.Session.Id, beforeId, OlderMessages));
            }
        }

        /// <summary>The one of the open chat, or the one that was chosen for a new chat.</summary>
        private void ShowPersonality()
        {
            int? id = _conversation?.Session.PersonalityId ?? _newPersonalityId;
            Personality? personality = _database.GetPersonalities().Find(item => item.Id == id);
            toolStripStatusLabelPersonality.Text = "Personality: " + (personality?.Name ?? "none");
        }

        /// <summary>Returns null if the user cancels.</summary>
        private int? AskPersonality()
        {
            using FormNewSession form = new FormNewSession(_database.GetPersonalities());
            return form.ShowDialog(this) == DialogResult.OK ? form.PersonalityId : null;
        }

        private Conversation CreateConversation(Session session)
        {
            Conversation conversation = new Conversation(_database, session, _tools, _inbox);
            conversation.MessageStarted += StartMessage;
            conversation.MessageFinished += FinishMessage;
            conversation.StatusChanged += ShowNotice;
            return conversation;
        }

        private void RenameToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using RenameForm form = new RenameForm(_conversation!.Session.Title);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _conversation.Session.Title = form.NewName;
                _database.SaveSession(_conversation.Session);
                ShowSessions();
            }
        }

        private void DeleteToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            Session session = _conversation!.Session;
            DialogResult answer = MessageBox.Show(this, $"Delete \"{session.Title}\"? This can't be undone.",
                "Delete chat", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer == DialogResult.Yes)
            {
                _database.DeleteSession(session.Id);
                _conversation = null;
                ShowSessions();
                OpenSession(null);
            }
        }

        // ---------------------------------------------------------------- Speaking

        // The microphone is only on while the button is held down. Then the words go into the message box.

        private void toolStripButtonSpeakCommand_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ShowStatus("Listening...");
                _startListening = Task.Run(_listener.Start);
            }
        }

        /// <summary>
        /// The mouse button was let go. The MouseUp of the speak button would miss that if the mouse is
        /// no longer on it, and then the microphone would stay on.
        /// </summary>
        private async void toolStrip1_MouseCaptureChanged(object? sender, EventArgs e)
        {
            if (_startListening == null || toolStrip1.Capture)
            {
                return;
            }

            Task startListening = _startListening;
            _startListening = null;
            toolStripButtonSpeakCommand.Enabled = false;
            ShowStatus(SpeechModel.IsDownloaded ? "Thinking about what you said..." : "Downloading the speech model...");
            try
            {
                await startListening;
                AddSpokenText(await Task.Run(_listener.Stop));
            }
            catch (CozmoException exception)
            {
                ShowNotice(exception.Message);
            }
            toolStripButtonSpeakCommand.Enabled = true;
        }

        /// <summary>Adds it to what is already there, so that you can check it before you send it.</summary>
        private void AddSpokenText(string text)
        {
            if (text == "")
            {
                ShowStatus("I did not hear anything.");
                return;
            }

            string typed = messageTextBox.Text.TrimEnd();
            messageTextBox.Text = typed == "" ? text : $"{typed} {text}";
            messageTextBox.SelectionStart = messageTextBox.TextLength;
            messageTextBox.Focus();

            if (IsReplying)
            {
                ShowStatus(_busyText);
            }
            else
            {
                ShowTokenCount();
            }
        }

        // ---------------------------------------------------------------- Chatting

        private void MessageTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            // Enter sends the message, and Shift+Enter starts a new line.
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                if (IsReplying)
                {
                    SendToInbox();
                }
                else
                {
                    StartSending();
                }
            }
        }

        private void SendButton_Click(object? sender, EventArgs e)
        {
            if (IsReplying)
            {
                StopReply();
            }
            else
            {
                StartSending();
            }
        }

        /// <summary>Stops Cozmo right away, and then the model.</summary>
        private void StopReply()
        {
            _robot.Stop();
            _stopReply?.Cancel();
        }

        /// <summary>He is busy, so he gets it as soon as he is done with the current step.</summary>
        private void SendToInbox()
        {
            string text = messageTextBox.Text.Trim();
            if (text != "")
            {
                _inbox.Add(text);
                messageTextBox.Clear();
                ShowStatus("He reads it after this step.");
            }
        }

        private void StartSending()
        {
            string text = messageTextBox.Text.Trim();
            if (text == "")
            {
                return;
            }

            ModelSettings settings = _database.GetModelSettings();
            if (!settings.IsComplete)
            {
                ShowStatus("Click Settings to choose your model server first.");
                return;
            }
            if (_conversation == null)
            {
                // Not asked yet if there was no chat to open, or if the last one was deleted.
                _newPersonalityId ??= AskPersonality();
                if (_newPersonalityId == null)
                {
                    return;
                }
                ShowPersonality();
            }
            _sending = SendAsync(text, settings);
        }

        private async Task SendAsync(string text, ModelSettings settings)
        {
            _conversation ??= CreateConversation(_database.AddSession(MakeTitle(text), _newPersonalityId!.Value));
            ChatMessage? lastMessage = _conversation.Messages.LastOrDefault();
            bool isAgent = toolStripMenuItemAgent.Checked;

            _stopReply = new CancellationTokenSource();
            SetControlsEnabled(false);
            messageTextBox.Clear();
            ShowSessions();
            _busyText = isAgent ? "Cozmo works on this until you press STOP." : "Cozmo is busy...";
            ShowStatus(_busyText);
            drawTimer.Start();

            _notice = "";
            try
            {
                using KeepAwake awake = new KeepAwake();
                using ModelServer server = new ModelServer(settings);
                await _conversation.SendAsync(text, isAgent, server, _stopReply.Token);
            }
            catch (OperationCanceledException)
            {
                _notice = "Stopped.";
            }
            catch (ModelException exception)
            {
                _notice = exception.Message;
            }

            drawTimer.Stop();
            _stopReply.Dispose();
            _stopReply = null;
            SetControlsEnabled(true);
            FinishSending(text, lastMessage);
            if (_notice != "")
            {
                ShowNotice(_notice);
            }
        }

        private void FinishSending(string text, ChatMessage? lastMessage)
        {
            // If nothing came back, the message isn't saved either. Give it back, to try again.
            List<string> unread = _inbox.TakeAll();
            if (_conversation!.Messages.LastOrDefault() == lastMessage)
            {
                unread.Insert(0, text);
                if (lastMessage == null)
                {
                    _database.DeleteSession(_conversation.Session.Id);
                    _conversation = null;
                }
                _page.Show(_conversation?.Messages ?? []);
            }
            if (unread.Count > 0)
            {
                unread.Add(messageTextBox.Text);  // what the user is typing right now
                messageTextBox.Text = string.Join(Environment.NewLine, unread).Trim();
            }

            ShowSessions();
            ShowTokenCount();
            messageTextBox.Focus();
        }

        /// <summary>The robot himself: his connection, battery and hazards.</summary>
        private void ShowCozmoStatus(string message)
        {
            toolStripStatusLabelRobotLabel.Text = "Cozmo: " + message;
        }

        /// <summary>Something the user should not miss. It comes back when the reply is done. Empty takes it away.</summary>
        private void ShowNotice(string message)
        {
            _notice = message;
            if (message == "")
            {
                ShowStatus(_busyText);
                return;
            }
            toolStripStatusLabel.Text = "Notice: " + message;
        }

        /// <summary>What is going on right now. The next status or notice replaces it.</summary>
        private void ShowStatus(string message)
        {
            toolStripStatusLabel.Text = "Status: " + message;
        }

        private void StartMessage(ChatMessage message)
        {
            _page.Add(message);
            bool isGrowing = message.Role == ChatMessage.Assistant || message.Role == ChatMessage.Tool;
            _unfinished = isGrowing ? message : null;

            // He goes on, so an earlier problem is over.
            _notice = "";
            ShowStatus(_busyText);
        }

        private void FinishMessage(ChatMessage message)
        {
            _unfinished = null;
            bool isCutOff = !message.IsComplete && message.Text != "";
            _page.UpdateLast(message, isCutOff ? "(not finished)" : "");
        }

        /// <summary>Ten times a second is smooth enough, and much less work than drawing every word.</summary>
        private void DrawTimer_Tick(object? sender, EventArgs e)
        {
            if (_unfinished != null)
            {
                string waiting = _unfinished.Role == ChatMessage.Tool ? "Working..." : "Thinking...";
                _page.UpdateLast(_unfinished, _unfinished.Text == "" ? waiting : "");
            }
        }

        /// <summary>While Cozmo is busy, you can still stop him, write to him, and connect him.</summary>
        private void SetControlsEnabled(bool enabled)
        {
            toolStripButtonNewChat.Enabled = enabled;
            sessionList.Enabled = enabled;
            toolStripMenuItemAgent.Enabled = enabled;
            messageTextBox.PlaceholderText = enabled ? "Say something to Cozmo" : "Press Enter to tell him something while he is busy";
            sendButton.Text = enabled ? "Send" : "STOP";
            sendButton.BackColor = enabled ? SystemColors.Control : Color.OrangeRed;
            sendButton.UseVisualStyleBackColor = enabled;
        }

        private void ShowTokenCount()
        {
            var count = (_conversation?.Session.TokenCount ?? 0) / 1000.0;
            string model = _database.GetModelSettings().ModelName;
            ShowStatus(count == 0 ? model : $"{model}, {count:N2}K tk");
        }

        private static string MakeTitle(string text)
        {
            string line = text.Split('\n')[0].Trim();
            return line.Length <= MaxTitleLength ? line : line[..MaxTitleLength] + "...";
        }


        private void ShowDisconnected()
        {
            ShowCozmoStatus("Not connected");
            cameraPicture.Image = null;
            _shownJpeg = null;
            listViewSensors.Items.Clear();

            toolStripButtonConnect.Enabled = true;
            toolStripButtonDisconnect.Enabled = false;
        }

        private async void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            robotTimer.Stop();
            await Task.Run(_robot.Disconnect);
            ShowDisconnected();
            this.Close();
        }

        private async void toolStripButtonConnect_Click(object sender, EventArgs e)
        {
            // Both can take a few seconds, so they run in the background to keep the window alive.
            toolStripButtonConnect.Enabled = false;
            toolStripButtonDisconnect.Enabled = false;

            ShowCozmoStatus("Connecting...");
            try
            {
                await Task.Run(_robot.Connect);
                robotTimer.Start();

                toolStripButtonDisconnect.Enabled = true;
            }
            catch (CozmoException exception)
            {
                ShowDisconnected();
                ShowNotice(exception.Message);
            }
        }

        private async void toolStripButtonDisconnect_Click(object sender, EventArgs e)
        {
            robotTimer.Stop();
            await Task.Run(_robot.Disconnect);
            ShowDisconnected();
        }

        private void toolStripButtonNewChat_Click(object sender, EventArgs e)
        {
            int? personalityId = AskPersonality();
            if (personalityId != null)
            {
                OpenSession(null);
                _newPersonalityId = personalityId;
                ShowPersonality();
            }
        }

        private void toolStripButtonSettings_Click(object sender, EventArgs e)
        {
            using SettingsForm form = new SettingsForm(
                _database.GetModelSettings(), _database.GetUtilityPrompts(), _appSettings.LocalModelsFolder);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                form.Prompts.ForEach(_database.SaveUtilityPrompt);
                _database.SaveModelSettings(form.Settings);
                _appSettings.LocalModelsFolder = form.LocalModelsFolder;
                _database.SaveAppSettings(_appSettings);
                ModelFile.Folder = form.LocalModelsFolder;
                ShowTokenCount();
            }
        }

        private void toolStripButtonPersonalities_Click(object sender, EventArgs e)
        {
            using PersonalitiesForm form = new PersonalitiesForm(_database);
            form.ShowDialog(this);

            // The personality of the open session may have been deleted, so read everything again.
            ShowSessions();
            OpenSession(sessionList.SelectedItem as Session);
        }

        private void toolStripMenuItemChat_Click(object sender, EventArgs e)
        {
            toolStripMenuItemChat.Checked = true;
            toolStripMenuItemAgent.Checked = false;
        }

        private void toolStripMenuItemAgent_Click(object sender, EventArgs e)
        {
            toolStripMenuItemChat.Checked = false;
            toolStripMenuItemAgent.Checked = true;
        }

        private void toolStripButtonToggleSessionList_Click(object sender, EventArgs e)
        {
            splitContainer1.Panel1Collapsed = !splitContainer1.Panel1Collapsed;
        }

        private void toolStripButtonToggleSensors_Click(object sender, EventArgs e)
        {
            splitContainer2.Panel2Collapsed = !splitContainer2.Panel2Collapsed;
        }

        private void toolStripProgressBarVolume_Click(object sender, EventArgs e)
        {
            using var form = new FormVolume(_robot.VolumePercent);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                toolStripProgressBarVolume.Value = Math.Clamp(form.Volume, toolStripProgressBarVolume.Minimum, toolStripProgressBarVolume.Maximum);
                SetVolume();
            }
        }

        private void toolStripLabelVolume_Click(object sender, EventArgs e)
        {
            using var form = new FormVolume(_robot.VolumePercent);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                toolStripProgressBarVolume.Value = Math.Clamp(form.Volume, toolStripProgressBarVolume.Minimum, toolStripProgressBarVolume.Maximum);
                SetVolume();
            }
        }
    }
}
