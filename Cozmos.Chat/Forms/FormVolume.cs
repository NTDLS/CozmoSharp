using NTDLS.WinFormsHelpers;

namespace Cozmos.Chat.Forms
{
    public partial class FormVolume : Form
    {
        internal int Volume => trackBarVolume.Value;

        public FormVolume(int volume)
        {
            InitializeComponent();
            Theming.InitializeForm(this);
            trackBarVolume.Value = volume;
        }

        public FormVolume()
        {
            InitializeComponent();
            Theming.InitializeForm(this);
        }


        private void buttonOk_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
