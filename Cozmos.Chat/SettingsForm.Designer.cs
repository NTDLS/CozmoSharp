namespace Cozmos.Chat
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
            serverLabel = new Label();
            serverTextBox = new TextBox();
            keyLabel = new Label();
            keyTextBox = new TextBox();
            modelLabel = new Label();
            modelList = new ComboBox();
            findModelsButton = new Button();
            resultLabel = new Label();
            thinkingCheckBox = new CheckBox();
            effortLabel = new Label();
            effortList = new ComboBox();
            contextLabel = new Label();
            contextNumber = new NumericUpDown();
            newTokensLabel = new Label();
            newTokensNumber = new NumericUpDown();
            compactionLabel = new Label();
            compactionNumber = new NumericUpDown();
            photosLabel = new Label();
            photosNumber = new NumericUpDown();
            promptLabel = new Label();
            promptList = new ComboBox();
            promptTextBox = new TextBox();
            okButton = new Button();
            cancelButton = new Button();
            ((System.ComponentModel.ISupportInitialize)contextNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)newTokensNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)compactionNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)photosNumber).BeginInit();
            SuspendLayout();
            // 
            // serverLabel
            // 
            serverLabel.AutoSize = true;
            serverLabel.Location = new Point(12, 17);
            serverLabel.Name = "serverLabel";
            serverLabel.Text = "Server:";
            // 
            // serverTextBox
            // 
            serverTextBox.Location = new Point(82, 14);
            serverTextBox.Name = "serverTextBox";
            serverTextBox.PlaceholderText = "http://192.168.1.50:8000";
            serverTextBox.Size = new Size(390, 23);
            serverTextBox.TabIndex = 0;
            // 
            // keyLabel
            // 
            keyLabel.AutoSize = true;
            keyLabel.Location = new Point(12, 51);
            keyLabel.Name = "keyLabel";
            keyLabel.Text = "API key:";
            // 
            // keyTextBox
            // 
            keyTextBox.Location = new Point(82, 48);
            keyTextBox.Name = "keyTextBox";
            keyTextBox.PlaceholderText = "Leave empty if the server has none";
            keyTextBox.Size = new Size(390, 23);
            keyTextBox.TabIndex = 1;
            keyTextBox.UseSystemPasswordChar = true;
            // 
            // modelLabel
            // 
            modelLabel.AutoSize = true;
            modelLabel.Location = new Point(12, 86);
            modelLabel.Name = "modelLabel";
            modelLabel.Text = "Model:";
            // 
            // modelList
            // 
            modelList.Location = new Point(82, 83);
            modelList.Name = "modelList";
            modelList.Size = new Size(284, 23);
            modelList.TabIndex = 2;
            // 
            // findModelsButton
            // 
            findModelsButton.Location = new Point(372, 78);
            findModelsButton.Name = "findModelsButton";
            findModelsButton.Size = new Size(100, 32);
            findModelsButton.TabIndex = 3;
            findModelsButton.Text = "Find models";
            findModelsButton.UseVisualStyleBackColor = true;
            findModelsButton.Click += FindModelsButton_Click;
            // 
            // resultLabel
            // 
            resultLabel.AutoEllipsis = true;
            resultLabel.Location = new Point(82, 114);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(390, 52);
            // 
            // thinkingCheckBox
            // 
            thinkingCheckBox.AutoSize = true;
            thinkingCheckBox.Location = new Point(82, 172);
            thinkingCheckBox.Name = "thinkingCheckBox";
            thinkingCheckBox.TabIndex = 4;
            thinkingCheckBox.Text = "Let the model think before it answers (slower)";
            // 
            // effortLabel
            // 
            effortLabel.AutoSize = true;
            effortLabel.Location = new Point(12, 205);
            effortLabel.Name = "effortLabel";
            effortLabel.Text = "How hard it thinks (empty: the model decides):";
            // 
            // effortList
            // 
            effortList.Items.AddRange(new object[] { "low", "medium", "high", "xhigh" });
            effortList.Location = new Point(292, 202);
            effortList.Name = "effortList";
            effortList.Size = new Size(74, 23);
            effortList.TabIndex = 5;
            // 
            // contextLabel
            // 
            contextLabel.AutoSize = true;
            contextLabel.Location = new Point(12, 238);
            contextLabel.Name = "contextLabel";
            contextLabel.Text = "Context length, in tokens:";
            // 
            // contextNumber
            // 
            contextNumber.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            contextNumber.Location = new Point(246, 236);
            contextNumber.Maximum = new decimal(new int[] { 2000000, 0, 0, 0 });
            contextNumber.Minimum = new decimal(new int[] { 4000, 0, 0, 0 });
            contextNumber.Name = "contextNumber";
            contextNumber.Size = new Size(120, 23);
            contextNumber.TabIndex = 6;
            contextNumber.ThousandsSeparator = true;
            contextNumber.Value = new decimal(new int[] { 4000, 0, 0, 0 });
            // 
            // newTokensLabel
            // 
            newTokensLabel.AutoSize = true;
            newTokensLabel.Location = new Point(12, 269);
            newTokensLabel.Name = "newTokensLabel";
            newTokensLabel.Text = "Most new tokens in one reply:";
            // 
            // newTokensNumber
            // 
            newTokensNumber.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            newTokensNumber.Location = new Point(246, 267);
            newTokensNumber.Maximum = new decimal(new int[] { 200000, 0, 0, 0 });
            newTokensNumber.Minimum = new decimal(new int[] { 500, 0, 0, 0 });
            newTokensNumber.Name = "newTokensNumber";
            newTokensNumber.Size = new Size(120, 23);
            newTokensNumber.TabIndex = 7;
            newTokensNumber.ThousandsSeparator = true;
            newTokensNumber.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // compactionLabel
            // 
            compactionLabel.AutoSize = true;
            compactionLabel.Location = new Point(12, 300);
            compactionLabel.Name = "compactionLabel";
            compactionLabel.Text = "Summarize the chat above:";
            // 
            // compactionNumber
            // 
            compactionNumber.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            compactionNumber.Location = new Point(246, 298);
            compactionNumber.Maximum = new decimal(new int[] { 2000000, 0, 0, 0 });
            compactionNumber.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            compactionNumber.Name = "compactionNumber";
            compactionNumber.Size = new Size(120, 23);
            compactionNumber.TabIndex = 8;
            compactionNumber.ThousandsSeparator = true;
            compactionNumber.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // photosLabel
            // 
            photosLabel.AutoSize = true;
            photosLabel.Location = new Point(12, 331);
            photosLabel.Name = "photosLabel";
            photosLabel.Text = "Newest photos to send each time:";
            // 
            // photosNumber
            // 
            photosNumber.Location = new Point(246, 329);
            photosNumber.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            photosNumber.Name = "photosNumber";
            photosNumber.Size = new Size(120, 23);
            photosNumber.TabIndex = 9;
            // 
            // promptLabel
            // 
            promptLabel.AutoSize = true;
            promptLabel.Location = new Point(12, 364);
            promptLabel.Name = "promptLabel";
            promptLabel.Text = "Prompt of the program itself:";
            // 
            // promptList
            // 
            promptList.DropDownStyle = ComboBoxStyle.DropDownList;
            promptList.Location = new Point(246, 360);
            promptList.Name = "promptList";
            promptList.Size = new Size(120, 23);
            promptList.TabIndex = 10;
            promptList.SelectedIndexChanged += PromptList_SelectedIndexChanged;
            // 
            // promptTextBox
            // 
            promptTextBox.AcceptsReturn = true;
            promptTextBox.Location = new Point(12, 391);
            promptTextBox.Multiline = true;
            promptTextBox.Name = "promptTextBox";
            promptTextBox.ScrollBars = ScrollBars.Vertical;
            promptTextBox.Size = new Size(460, 145);
            promptTextBox.TabIndex = 11;
            promptTextBox.TextChanged += PromptTextBox_TextChanged;
            // 
            // okButton
            // 
            okButton.Location = new Point(266, 548);
            okButton.Name = "okButton";
            okButton.Size = new Size(100, 32);
            okButton.TabIndex = 12;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.DialogResult = DialogResult.OK;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(372, 548);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(100, 32);
            cancelButton.TabIndex = 13;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.DialogResult = DialogResult.Cancel;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 592);
            AcceptButton = okButton;
            CancelButton = cancelButton;
            Controls.Add(serverLabel);
            Controls.Add(serverTextBox);
            Controls.Add(keyLabel);
            Controls.Add(keyTextBox);
            Controls.Add(modelLabel);
            Controls.Add(modelList);
            Controls.Add(findModelsButton);
            Controls.Add(resultLabel);
            Controls.Add(thinkingCheckBox);
            Controls.Add(effortLabel);
            Controls.Add(effortList);
            Controls.Add(contextLabel);
            Controls.Add(contextNumber);
            Controls.Add(newTokensLabel);
            Controls.Add(newTokensNumber);
            Controls.Add(compactionLabel);
            Controls.Add(compactionNumber);
            Controls.Add(photosLabel);
            Controls.Add(photosNumber);
            Controls.Add(promptLabel);
            Controls.Add(promptList);
            Controls.Add(promptTextBox);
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
            ((System.ComponentModel.ISupportInitialize)contextNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)newTokensNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)compactionNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)photosNumber).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label serverLabel;
        private TextBox serverTextBox;
        private Label keyLabel;
        private TextBox keyTextBox;
        private Label modelLabel;
        private ComboBox modelList;
        private Button findModelsButton;
        private Label resultLabel;
        private CheckBox thinkingCheckBox;
        private Label effortLabel;
        private ComboBox effortList;
        private Label contextLabel;
        private NumericUpDown contextNumber;
        private Label newTokensLabel;
        private NumericUpDown newTokensNumber;
        private Label compactionLabel;
        private NumericUpDown compactionNumber;
        private Label photosLabel;
        private NumericUpDown photosNumber;
        private Label promptLabel;
        private ComboBox promptList;
        private TextBox promptTextBox;
        private Button okButton;
        private Button cancelButton;
    }
}
