using Cozmos.Agent.Storage;
using NTDLS.WinFormsHelpers;

namespace Cozmos.Chat
{
    /// <summary>Asks for the personality of a new chat.</summary>
    public partial class FormNewSession : Form
    {
        public FormNewSession(List<Personality> personalities)
        {
            InitializeComponent();
            Theming.InitializeForm(this);

            personalityComboBox.DisplayMember = nameof(Personality.Name);
            personalityComboBox.ValueMember = nameof(Personality.Id);
            personalityComboBox.DataSource = personalities;
        }

        public int PersonalityId => (int)personalityComboBox.SelectedValue!;
    }
}
