namespace Cozmos.WinForms
{
    partial class SensorForm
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
            components = new System.ComponentModel.Container();
            sensorList = new ListView();
            nameColumn = new ColumnHeader();
            valueColumn = new ColumnHeader();
            refreshTimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // sensorList
            // 
            sensorList.Columns.AddRange(new ColumnHeader[] { nameColumn, valueColumn });
            sensorList.Dock = DockStyle.Fill;
            sensorList.FullRowSelect = true;
            sensorList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            sensorList.Location = new Point(0, 0);
            sensorList.Name = "sensorList";
            sensorList.Size = new Size(344, 401);
            sensorList.TabIndex = 0;
            sensorList.UseCompatibleStateImageBehavior = false;
            sensorList.View = View.Details;
            // 
            // nameColumn
            // 
            nameColumn.Text = "Sensor";
            nameColumn.Width = 120;
            // 
            // valueColumn
            // 
            valueColumn.Text = "Value";
            valueColumn.Width = 200;
            // 
            // refreshTimer
            // 
            refreshTimer.Tick += RefreshTimer_Tick;
            // 
            // SensorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 401);
            Controls.Add(sensorList);
            Name = "SensorForm";
            Text = "Cozmo's sensors";
            ResumeLayout(false);
        }

        #endregion

        private ListView sensorList;
        private ColumnHeader nameColumn;
        private ColumnHeader valueColumn;
        private System.Windows.Forms.Timer refreshTimer;
    }
}
