using Cozmos.Agent.Model;
using Cozmos.Agent.Storage;
using Cozmos.Library;
using NTDLS.WinFormsHelpers;
using System.Globalization;

namespace Cozmos.Chat
{
    /// <summary>Lets the user choose the model server and the model, and how much it may write.</summary>
    public partial class SettingsForm : Form
    {
        /// <param name="settings">What to start with.</param>
        /// <param name="prompts">The prompts that the program itself uses. They change while the user types.</param>
        /// <param name="localModelsFolder">Where the AI models are that run on this PC.</param>
        public SettingsForm(ModelSettings settings, List<UtilityPrompt> prompts, string localModelsFolder)
        {
            InitializeComponent();
            Theming.InitializeForm(this);

            Prompts = prompts;
            serverTextBox.Text = settings.ServerUrl;
            keyTextBox.Text = settings.ApiKey;
            modelList.Text = settings.ModelName;
            thinkingCheckBox.Checked = settings.EnableThinking;
            effortList.Text = settings.ReasoningEffort;
            temperatureTextBox.Text = settings.Temperature?.ToString(CultureInfo.InvariantCulture);
            contextNumber.Value = Limit(contextNumber, settings.ContextLength);
            newTokensNumber.Value = Limit(newTokensNumber, settings.MaxNewTokens);
            compactionNumber.Value = Limit(compactionNumber, settings.CompactionTarget);
            photosNumber.Value = Limit(photosNumber, settings.MaxPhotos);
            localModelsTextBox.Text = localModelsFolder;
            promptList.DisplayMember = nameof(UtilityPrompt.Name);
            promptList.Items.AddRange(prompts.ToArray());
            promptList.SelectedIndex = 0;
        }

        /// <summary>What the user filled in.</summary>
        public ModelSettings Settings => new ModelSettings
        {
            ServerUrl = serverTextBox.Text.Trim(),
            ApiKey = keyTextBox.Text.Trim(),
            ModelName = modelList.Text.Trim(),
            EnableThinking = thinkingCheckBox.Checked,
            ReasoningEffort = effortList.Text.Trim(),
            Temperature = ReadTemperature(),
            ContextLength = (int)contextNumber.Value,
            MaxNewTokens = (int)newTokensNumber.Value,
            CompactionTarget = (int)compactionNumber.Value,
            MaxPhotos = (int)photosNumber.Value
        };

        public List<UtilityPrompt> Prompts { get; }

        /// <summary>The usual folder if the user left it empty.</summary>
        public string LocalModelsFolder =>
            localModelsTextBox.Text.Trim() == "" ? ModelFile.DefaultFolder : localModelsTextBox.Text.Trim();

        private void BrowseButton_Click(object? sender, EventArgs e)
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog
            {
                Description = "Choose the folder for the local models",
                UseDescriptionForTitle = true,
                SelectedPath = LocalModelsFolder
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                localModelsTextBox.Text = dialog.SelectedPath;
            }
        }

        private void PromptList_SelectedIndexChanged(object? sender, EventArgs e)
        {
            promptTextBox.Text = ((UtilityPrompt)promptList.SelectedItem!).Prompt.ReplaceLineEndings();
        }

        private void PromptTextBox_TextChanged(object? sender, EventArgs e)
        {
            ((UtilityPrompt)promptList.SelectedItem!).Prompt = promptTextBox.Text.Trim();
        }

        /// <summary>A NumericUpDown throws an exception for a number outside of its limits.</summary>
        private static decimal Limit(NumericUpDown box, int number)
        {
            return Math.Clamp(number, box.Minimum, box.Maximum);
        }

        /// <summary>Null if it is empty, or not a number from 0 to 2. "0.7" and "0,7" are the same.</summary>
        private decimal? ReadTemperature()
        {
            string text = temperatureTextBox.Text.Trim().Replace(',', '.');
            bool isNumber = decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal number);
            return isNumber && number <= 2 ? number : null;
        }

        private void SettingsForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK && temperatureTextBox.Text.Trim() != "" && ReadTemperature() == null)
            {
                MessageBox.Show(this, "The temperature must be a number from 0 to 2, such as 0.7, or empty.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                temperatureTextBox.Focus();
                e.Cancel = true;
                return;
            }

            if (DialogResult == DialogResult.OK && !Path.IsPathFullyQualified(LocalModelsFolder))
            {
                MessageBox.Show(this, @"The folder for the local models must be a full path, such as C:\AIModels.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                localModelsTextBox.Focus();
                e.Cancel = true;
                return;
            }

            // Otherwise a chat would be full before it is ever summarized.
            if (DialogResult == DialogResult.OK && compactionNumber.Value >= contextNumber.Value)
            {
                MessageBox.Show(this, "The number to summarize at must be lower than the context length.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private async void FindModelsButton_Click(object? sender, EventArgs e)
        {
            findModelsButton.Enabled = false;
            resultLabel.Text = "Asking the server...";
            string result;
            try
            {
                using ModelServer server = new ModelServer(Settings);
                using CancellationTokenSource timeLimit = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                result = ShowModels(await server.GetModelsAsync(timeLimit.Token));
            }
            catch (ModelException exception)
            {
                result = exception.Message;
            }
            catch (OperationCanceledException)
            {
                result = "The server doesn't answer.";
            }

            if (!IsDisposed)
            {
                resultLabel.Text = result;
                findModelsButton.Enabled = true;
            }
        }

        private string ShowModels(List<ModelInfo> models)
        {
            if (models.Count == 0)
            {
                return "The server works, but it has no models.";
            }

            string chosen = modelList.Text;
            modelList.Items.Clear();
            modelList.Items.AddRange(models.Select(model => model.Name).ToArray());
            ModelInfo selected = models.Find(model => model.Name == chosen) ?? models[0];
            modelList.Text = selected.Name;

            string size = selected.ContextSize == null ? "" : $" Room for {selected.ContextSize:N0} tokens.";
            return $"The server works. Models found: {models.Count}.{size}";
        }
    }
}
