namespace Cozmos.Chat
{
    partial class FormNewSession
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
            personalityLabel = new Label();
            personalityComboBox = new ComboBox();
            okButton = new Button();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // personalityLabel
            // 
            personalityLabel.AutoSize = true;
            personalityLabel.Location = new Point(12, 12);
            personalityLabel.Name = "personalityLabel";
            personalityLabel.Size = new Size(68, 15);
            personalityLabel.TabIndex = 3;
            personalityLabel.Text = "Personality:";
            // 
            // personalityComboBox
            // 
            personalityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            personalityComboBox.Location = new Point(12, 30);
            personalityComboBox.Name = "personalityComboBox";
            personalityComboBox.Size = new Size(360, 23);
            personalityComboBox.TabIndex = 0;
            // 
            // okButton
            // 
            okButton.Location = new Point(166, 64);
            okButton.Name = "okButton";
            okButton.Size = new Size(100, 32);
            okButton.TabIndex = 1;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.DialogResult = DialogResult.OK;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(272, 64);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(100, 32);
            cancelButton.TabIndex = 2;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.DialogResult = DialogResult.Cancel;
            // 
            // FormNewSession
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 108);
            AcceptButton = okButton;
            CancelButton = cancelButton;
            Controls.Add(personalityLabel);
            Controls.Add(personalityComboBox);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormNewSession";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "New chat";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label personalityLabel;
        private ComboBox personalityComboBox;
        private Button okButton;
        private Button cancelButton;
    }
}
