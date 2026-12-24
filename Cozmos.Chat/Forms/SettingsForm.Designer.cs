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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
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
            temperatureLabel = new Label();
            temperatureTextBox = new TextBox();
            contextLabel = new Label();
            contextNumber = new NumericUpDown();
            newTokensLabel = new Label();
            newTokensNumber = new NumericUpDown();
            compactionLabel = new Label();
            compactionNumber = new NumericUpDown();
            photosLabel = new Label();
            photosNumber = new NumericUpDown();
            localModelsLabel = new Label();
            localModelsTextBox = new TextBox();
            browseButton = new Button();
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
            serverLabel.Size = new Size(42, 15);
            serverLabel.TabIndex = 0;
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
            keyLabel.Size = new Size(49, 15);
            keyLabel.TabIndex = 1;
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
            modelLabel.Size = new Size(44, 15);
            modelLabel.TabIndex = 2;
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
            resultLabel.TabIndex = 4;
            // 
            // thinkingCheckBox
            // 
            thinkingCheckBox.AutoSize = true;
            thinkingCheckBox.Location = new Point(82, 172);
            thinkingCheckBox.Name = "thinkingCheckBox";
            thinkingCheckBox.Size = new Size(266, 19);
            thinkingCheckBox.TabIndex = 4;
            thinkingCheckBox.Text = "Let the model think before it answers (slower)";
            // 
            // effortLabel
            // 
            effortLabel.AutoSize = true;
            effortLabel.Location = new Point(12, 205);
            effortLabel.Name = "effortLabel";
            effortLabel.Size = new Size(255, 15);
            effortLabel.TabIndex = 5;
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
            // temperatureLabel
            // 
            temperatureLabel.AutoSize = true;
            temperatureLabel.Location = new Point(12, 238);
            temperatureLabel.Name = "temperatureLabel";
            temperatureLabel.Size = new Size(257, 15);
            temperatureLabel.TabIndex = 6;
            temperatureLabel.Text = "Temperature, 0 to 2 (empty: the server decides):";
            // 
            // temperatureTextBox
            // 
            temperatureTextBox.Location = new Point(292, 235);
            temperatureTextBox.Name = "temperatureTextBox";
            temperatureTextBox.Size = new Size(74, 23);
            temperatureTextBox.TabIndex = 6;
            // 
            // contextLabel
            // 
            contextLabel.AutoSize = true;
            contextLabel.Location = new Point(12, 271);
            contextLabel.Name = "contextLabel";
            contextLabel.Size = new Size(142, 15);
            contextLabel.TabIndex = 7;
            contextLabel.Text = "Context length, in tokens:";
            // 
            // contextNumber
            // 
            contextNumber.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            contextNumber.Location = new Point(246, 269);
            contextNumber.Maximum = new decimal(new int[] { 2000000, 0, 0, 0 });
            contextNumber.Minimum = new decimal(new int[] { 4000, 0, 0, 0 });
            contextNumber.Name = "contextNumber";
            contextNumber.Size = new Size(120, 23);
            contextNumber.TabIndex = 7;
            contextNumber.ThousandsSeparator = true;
            contextNumber.Value = new decimal(new int[] { 4000, 0, 0, 0 });
            // 
            // newTokensLabel
            // 
            newTokensLabel.AutoSize = true;
            newTokensLabel.Location = new Point(12, 302);
            newTokensLabel.Name = "newTokensLabel";
            newTokensLabel.Size = new Size(165, 15);
            newTokensLabel.TabIndex = 8;
            newTokensLabel.Text = "Most new tokens in one reply:";
            // 
            // newTokensNumber
            // 
            newTokensNumber.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            newTokensNumber.Location = new Point(246, 300);
            newTokensNumber.Maximum = new decimal(new int[] { 200000, 0, 0, 0 });
            newTokensNumber.Minimum = new decimal(new int[] { 500, 0, 0, 0 });
            newTokensNumber.Name = "newTokensNumber";
            newTokensNumber.Size = new Size(120, 23);
            newTokensNumber.TabIndex = 8;
            newTokensNumber.ThousandsSeparator = true;
            newTokensNumber.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // compactionLabel
            // 
            compactionLabel.AutoSize = true;
            compactionLabel.Location = new Point(12, 333);
            compactionLabel.Name = "compactionLabel";
            compactionLabel.Size = new Size(150, 15);
            compactionLabel.TabIndex = 9;
            compactionLabel.Text = "Summarize the chat above:";
            // 
            // compactionNumber
            // 
            compactionNumber.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            compactionNumber.Location = new Point(246, 331);
            compactionNumber.Maximum = new decimal(new int[] { 2000000, 0, 0, 0 });
            compactionNumber.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            compactionNumber.Name = "compactionNumber";
            compactionNumber.Size = new Size(120, 23);
            compactionNumber.TabIndex = 9;
            compactionNumber.ThousandsSeparator = true;
            compactionNumber.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // photosLabel
            // 
            photosLabel.AutoSize = true;
            photosLabel.Location = new Point(12, 364);
            photosLabel.Name = "photosLabel";
            photosLabel.Size = new Size(186, 15);
            photosLabel.TabIndex = 10;
            photosLabel.Text = "Newest photos to send each time:";
            // 
            // photosNumber
            // 
            photosNumber.Location = new Point(246, 362);
            photosNumber.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            photosNumber.Name = "photosNumber";
            photosNumber.Size = new Size(120, 23);
            photosNumber.TabIndex = 10;
            // 
            // localModelsLabel
            // 
            localModelsLabel.AutoSize = true;
            localModelsLabel.Location = new Point(12, 399);
            localModelsLabel.Name = "localModelsLabel";
            localModelsLabel.Size = new Size(80, 15);
            localModelsLabel.TabIndex = 11;
            localModelsLabel.Text = "Local Models:";
            // 
            // localModelsTextBox
            // 
            localModelsTextBox.Location = new Point(100, 396);
            localModelsTextBox.Name = "localModelsTextBox";
            localModelsTextBox.PlaceholderText = "C:\\AIModels";
            localModelsTextBox.Size = new Size(266, 23);
            localModelsTextBox.TabIndex = 11;
            // 
            // browseButton
            // 
            browseButton.Location = new Point(372, 391);
            browseButton.Name = "browseButton";
            browseButton.Size = new Size(100, 32);
            browseButton.TabIndex = 12;
            browseButton.Text = "Browse...";
            browseButton.UseVisualStyleBackColor = true;
            browseButton.Click += BrowseButton_Click;
            // 
            // promptLabel
            // 
            promptLabel.AutoSize = true;
            promptLabel.Location = new Point(12, 434);
            promptLabel.Name = "promptLabel";
            promptLabel.Size = new Size(161, 15);
            promptLabel.TabIndex = 13;
            promptLabel.Text = "Prompt of the program itself:";
            // 
            // promptList
            // 
            promptList.DropDownStyle = ComboBoxStyle.DropDownList;
            promptList.Location = new Point(246, 430);
            promptList.Name = "promptList";
            promptList.Size = new Size(120, 23);
            promptList.TabIndex = 13;
            promptList.SelectedIndexChanged += PromptList_SelectedIndexChanged;
            // 
            // promptTextBox
            // 
            promptTextBox.AcceptsReturn = true;
            promptTextBox.Location = new Point(12, 461);
            promptTextBox.Multiline = true;
            promptTextBox.Name = "promptTextBox";
            promptTextBox.ScrollBars = ScrollBars.Vertical;
            promptTextBox.Size = new Size(460, 145);
            promptTextBox.TabIndex = 14;
            promptTextBox.TextChanged += PromptTextBox_TextChanged;
            // 
            // okButton
            // 
            okButton.DialogResult = DialogResult.OK;
            okButton.Location = new Point(266, 618);
            okButton.Name = "okButton";
            okButton.Size = new Size(100, 32);
            okButton.TabIndex = 15;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(372, 618);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(100, 32);
            cancelButton.TabIndex = 16;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new Size(484, 662);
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
            Controls.Add(temperatureLabel);
            Controls.Add(temperatureTextBox);
            Controls.Add(contextLabel);
            Controls.Add(contextNumber);
            Controls.Add(newTokensLabel);
            Controls.Add(newTokensNumber);
            Controls.Add(compactionLabel);
            Controls.Add(compactionNumber);
            Controls.Add(photosLabel);
            Controls.Add(photosNumber);
            Controls.Add(localModelsLabel);
            Controls.Add(localModelsTextBox);
            Controls.Add(browseButton);
            Controls.Add(promptLabel);
            Controls.Add(promptList);
            Controls.Add(promptTextBox);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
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
        private Label temperatureLabel;
        private TextBox temperatureTextBox;
        private Label contextLabel;
        private NumericUpDown contextNumber;
        private Label newTokensLabel;
        private NumericUpDown newTokensNumber;
        private Label compactionLabel;
        private NumericUpDown compactionNumber;
        private Label photosLabel;
        private NumericUpDown photosNumber;
        private Label localModelsLabel;
        private TextBox localModelsTextBox;
        private Button browseButton;
        private Label promptLabel;
        private ComboBox promptList;
        private TextBox promptTextBox;
        private Button okButton;
        private Button cancelButton;
    }
}
