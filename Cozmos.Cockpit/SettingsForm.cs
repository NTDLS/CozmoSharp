using Cozmos.Library;

namespace Cozmos.Cockpit
{
    /// <summary>Lets the user choose where the AI models are.</summary>
    public partial class SettingsForm : Form
    {
        public SettingsForm(string localModelsFolder)
        {
            InitializeComponent();
            localModelsTextBox.Text = localModelsFolder;
        }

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

        private void SettingsForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK && !Path.IsPathFullyQualified(LocalModelsFolder))
            {
                MessageBox.Show(this, @"The folder for the local models must be a full path, such as C:\AIModels.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                localModelsTextBox.Focus();
                e.Cancel = true;
            }
        }
    }
}
