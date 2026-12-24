using NTDLS.WinFormsHelpers;

namespace Cozmos.Chat
{
    /// <summary>Asks for a new name.</summary>
    public partial class RenameForm : Form
    {
        public RenameForm(string name)
        {
            InitializeComponent();
            Theming.InitializeForm(this);

            nameTextBox.Text = name;
        }

        public string NewName => nameTextBox.Text.Trim();

        private void NameTextBox_TextChanged(object? sender, EventArgs e)
        {
            okButton.Enabled = NewName != "";
        }
    }
}
