using Cozmos.Agent.Model;
using Cozmos.Agent.Storage;
using NTDLS.WinFormsHelpers;

namespace Cozmos.Chat
{
    /// <summary>Lets the user choose the model server and the model, and how much it may write.</summary>
    public partial class SettingsForm : Form
    {
        /// <param name="settings">What to start with.</param>
        /// <param name="prompts">The prompts that the program itself uses. They change while the user types.</param>
        public SettingsForm(ModelSettings settings, List<UtilityPrompt> prompts)
        {
            InitializeComponent();
            Theming.InitializeForm(this);

            Prompts = prompts;
            serverTextBox.Text = settings.ServerUrl;
            keyTextBox.Text = settings.ApiKey;
            modelList.Text = settings.ModelName;
            thinkingCheckBox.Checked = settings.EnableThinking;
            effortList.Text = settings.ReasoningEffort;
            contextNumber.Value = Limit(contextNumber, settings.ContextLength);
            newTokensNumber.Value = Limit(newTokensNumber, settings.MaxNewTokens);
            compactionNumber.Value = Limit(compactionNumber, settings.CompactionTarget);
            photosNumber.Value = Limit(photosNumber, settings.MaxPhotos);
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
            ContextLength = (int)contextNumber.Value,
            MaxNewTokens = (int)newTokensNumber.Value,
            CompactionTarget = (int)compactionNumber.Value,
            MaxPhotos = (int)photosNumber.Value
        };

        public List<UtilityPrompt> Prompts { get; }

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

        private void SettingsForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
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
