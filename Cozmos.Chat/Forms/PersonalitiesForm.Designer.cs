namespace Cozmos.Chat
{
    partial class PersonalitiesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PersonalitiesForm));
            personalityList = new ListBox();
            addButton = new Button();
            deleteButton = new Button();
            nameLabel = new Label();
            nameTextBox = new TextBox();
            promptLabel = new Label();
            promptTextBox = new TextBox();
            closeButton = new Button();
            SuspendLayout();
            // 
            // personalityList
            // 
            personalityList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            personalityList.IntegralHeight = false;
            personalityList.Location = new Point(12, 12);
            personalityList.Name = "personalityList";
            personalityList.Size = new Size(206, 397);
            personalityList.TabIndex = 0;
            personalityList.SelectedIndexChanged += PersonalityList_SelectedIndexChanged;
            // 
            // addButton
            // 
            addButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addButton.Location = new Point(12, 417);
            addButton.Name = "addButton";
            addButton.Size = new Size(100, 32);
            addButton.TabIndex = 1;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += AddButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            deleteButton.Location = new Point(118, 417);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(100, 32);
            deleteButton.TabIndex = 2;
            deleteButton.Text = "Delete...";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += DeleteButton_Click;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(230, 15);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(42, 15);
            nameLabel.TabIndex = 3;
            nameLabel.Text = "Name:";
            // 
            // nameTextBox
            // 
            nameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nameTextBox.Location = new Point(281, 12);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(431, 23);
            nameTextBox.TabIndex = 3;
            // 
            // promptLabel
            // 
            promptLabel.AutoSize = true;
            promptLabel.Location = new Point(230, 46);
            promptLabel.Name = "promptLabel";
            promptLabel.Size = new Size(284, 15);
            promptLabel.TabIndex = 4;
            promptLabel.Text = "Who he is and how he behaves (the system prompt):";
            // 
            // promptTextBox
            // 
            promptTextBox.AcceptsReturn = true;
            promptTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            promptTextBox.Location = new Point(230, 68);
            promptTextBox.Multiline = true;
            promptTextBox.Name = "promptTextBox";
            promptTextBox.ScrollBars = ScrollBars.Vertical;
            promptTextBox.Size = new Size(482, 341);
            promptTextBox.TabIndex = 4;
            // 
            // closeButton
            // 
            closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            closeButton.DialogResult = DialogResult.OK;
            closeButton.Location = new Point(612, 417);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(100, 32);
            closeButton.TabIndex = 5;
            closeButton.Text = "Close";
            closeButton.UseVisualStyleBackColor = true;
            // 
            // PersonalitiesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(724, 461);
            Controls.Add(personalityList);
            Controls.Add(addButton);
            Controls.Add(deleteButton);
            Controls.Add(nameLabel);
            Controls.Add(nameTextBox);
            Controls.Add(promptLabel);
            Controls.Add(promptTextBox);
            Controls.Add(closeButton);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimizeBox = false;
            MinimumSize = new Size(560, 300);
            Name = "PersonalitiesForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Personalities";
            FormClosing += PersonalitiesForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox personalityList;
        private Button addButton;
        private Button deleteButton;
        private Label nameLabel;
        private TextBox nameTextBox;
        private Label promptLabel;
        private TextBox promptTextBox;
        private Button closeButton;
    }
}
