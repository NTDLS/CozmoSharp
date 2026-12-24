using Cozmos.Agent.Storage;
using NTDLS.WinFormsHelpers;

namespace Cozmos.Chat
{
    /// <summary>Lets the user write and change personalities. Every change is saved right away.</summary>
    public partial class PersonalitiesForm : Form
    {
        private readonly CozmoDatabase _database;
        private Personality? _personality;
        private bool _isFillingList;

        public PersonalitiesForm(CozmoDatabase database)
        {
            InitializeComponent();
            Theming.InitializeForm(this);

            _database = database;
            ShowPersonalities(null);
        }

        private void ShowPersonalities(int? selectedId)
        {
            _isFillingList = true;
            List<Personality> personalities = _database.GetPersonalities();
            personalityList.DisplayMember = nameof(Personality.Name);
            personalityList.DataSource = personalities;
            personalityList.SelectedIndex = Math.Max(0, personalities.FindIndex(item => item.Id == selectedId));
            _isFillingList = false;
            Open((Personality)personalityList.SelectedItem!);
        }

        private void Open(Personality personality)
        {
            _personality = null;  // so that filling the boxes isn't seen as a change
            nameTextBox.Text = personality.Name;
            promptTextBox.Text = personality.Prompt.ReplaceLineEndings();
            _personality = personality;
            deleteButton.Enabled = personalityList.Items.Count > 1;  // there must always be one left
        }

        private void PersonalityList_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isFillingList && personalityList.SelectedItem is Personality personality)
            {
                Save();
                ShowPersonalities(personality.Id);
            }
        }

        private void PersonalitiesForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            Save();
        }

        private void AddButton_Click(object? sender, EventArgs e)
        {
            Save();
            Personality added = _database.AddPersonality("New personality", _personality!.Prompt);
            ShowPersonalities(added.Id);
            nameTextBox.Focus();
            nameTextBox.SelectAll();
        }

        private void DeleteButton_Click(object? sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(this,
                $"Delete \"{_personality!.Name}\"? This can't be undone. Chats that use it get another personality.",
                "Delete personality", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer == DialogResult.Yes)
            {
                Personality replacement = _database.GetPersonalities().First(item => item.Id != _personality.Id);
                _database.DeletePersonality(_personality.Id, replacement.Id);
                ShowPersonalities(replacement.Id);
            }
        }

        private void Save()
        {
            if (_personality != null)
            {
                string name = nameTextBox.Text.Trim();
                _personality.Name = name == "" ? _personality.Name : name;
                _personality.Prompt = promptTextBox.Text.Trim();
                _database.SavePersonality(_personality);
            }
        }
    }
}
