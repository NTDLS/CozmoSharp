using Cozmos.Library;

namespace Cozmos.WinForms
{
    /// <summary>A watch window that shows every sensor reading, ten times a second.</summary>
    public partial class SensorForm : Form
    {
        private readonly CozmoRobot _robot;

        public SensorForm(CozmoRobot robot)
        {
            InitializeComponent();
            _robot = robot;
            refreshTimer.Start();
        }

        private void RefreshTimer_Tick(object? sender, EventArgs e)
        {
            ShowValue("Connected", YesNo(_robot.IsConnected));

            SensorState? sensors = _robot.Sensors;
            if (sensors == null)
            {
                return;
            }

            ShowValue("Battery", $"{sensors.BatteryVolts:F2} V" + (_robot.IsBatteryLow ? " (low)" : ""));
            ShowValue("On charger", YesNo(sensors.IsOnCharger));
            ShowValue("Charging", YesNo(sensors.IsCharging));
            ShowValue("Edge detected", YesNo(sensors.IsEdgeDetected));
            ShowValue("Edge sensor", $"{sensors.EdgeSensor}");
            ShowValue("Picked up", YesNo(sensors.IsPickedUp));
            ShowValue("Falling", YesNo(sensors.IsFalling));
            ShowValue("Wheels moving", YesNo(sensors.AreWheelsMoving));
            ShowValue("Left wheel", $"{Format(sensors.LeftWheelSpeed, 0)} mm/s");
            ShowValue("Right wheel", $"{Format(sensors.RightWheelSpeed, 0)} mm/s");
            ShowValue("Head angle", $"{Format(sensors.HeadAngleDegrees, 1)}°");
            ShowValue("Arm height", $"{Format(sensors.ArmHeightMm, 0)} mm");
            ShowValue("Position", $"{Format(sensors.PositionXMm, 0)}, {Format(sensors.PositionYMm, 0)} mm");
            ShowValue("Heading", $"{Format(sensors.HeadingDegrees, 0)}°");
            ShowValue("Pitch", $"{Format(sensors.PitchDegrees, 0)}°");
            ShowValue("Acceleration", $"{Format(sensors.AccelerationX, 0)}, {Format(sensors.AccelerationY, 0)}, {Format(sensors.AccelerationZ, 0)} mm/s²");
            ShowValue("Total acceleration", $"{Format(sensors.TotalAcceleration, 0)} mm/s²");
            ShowValue("Gyro", $"{Format(sensors.GyroX, 2)}, {Format(sensors.GyroY, 2)}, {Format(sensors.GyroZ, 2)} rad/s");
        }

        /// <summary>Updates the row with this name, or adds it the first time.</summary>
        private void ShowValue(string name, string value)
        {
            ListViewItem? row = sensorList.Items[name];
            if (row == null)
            {
                row = new ListViewItem(name) { Name = name };
                row.SubItems.Add(value);
                sensorList.Items.Add(row);
            }
            else if (row.SubItems[1].Text != value)
            {
                row.SubItems[1].Text = value;
            }
        }

        private static string Format(float value, int decimals)
        {
            string text = value.ToString("F" + decimals);

            // A tiny negative number would otherwise show as "-0.00".
            return float.Parse(text) == 0 ? text.TrimStart('-') : text;
        }

        private static string YesNo(bool value)
        {
            return value ? "Yes" : "No";
        }
    }
}
