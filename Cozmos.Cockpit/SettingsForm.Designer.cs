namespace Cozmos.Cockpit
{
    partial class SettingsForm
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
            localModelsLabel = new Label();
            localModelsTextBox = new TextBox();
            browseButton = new Button();
            okButton = new Button();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // localModelsLabel
            // 
            localModelsLabel.AutoSize = true;
            localModelsLabel.Location = new Point(12, 21);
            localModelsLabel.Name = "localModelsLabel";
            localModelsLabel.Size = new Size(80, 15);
            localModelsLabel.TabIndex = 0;
            localModelsLabel.Text = "Local Models:";
            // 
            // localModelsTextBox
            // 
            localModelsTextBox.Location = new Point(100, 18);
            localModelsTextBox.Name = "localModelsTextBox";
            localModelsTextBox.PlaceholderText = "C:\\AIModels";
            localModelsTextBox.Size = new Size(266, 23);
            localModelsTextBox.TabIndex = 0;
            // 
            // browseButton
            // 
            browseButton.Location = new Point(372, 13);
            browseButton.Name = "browseButton";
            browseButton.Size = new Size(100, 32);
            browseButton.TabIndex = 1;
            browseButton.Text = "Browse...";
            browseButton.UseVisualStyleBackColor = true;
            browseButton.Click += BrowseButton_Click;
            // 
            // okButton
            // 
            okButton.DialogResult = DialogResult.OK;
            okButton.Location = new Point(266, 60);
            okButton.Name = "okButton";
            okButton.Size = new Size(100, 32);
            okButton.TabIndex = 2;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(372, 60);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(100, 32);
            cancelButton.TabIndex = 3;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new Size(484, 104);
            Controls.Add(localModelsLabel);
            Controls.Add(localModelsTextBox);
            Controls.Add(browseButton);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Settings";
            FormClosing += SettingsForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label localModelsLabel;
        private TextBox localModelsTextBox;
        private Button browseButton;
        private Button okButton;
        private Button cancelButton;
    }
}
