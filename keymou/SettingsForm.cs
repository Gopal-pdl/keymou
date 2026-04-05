using System;
using System.Windows.Forms;

namespace keymou
{
    public partial class SettingsForm : Form
    {
        public int CursorSpeed { get; set; }
        public int MinSpeed { get; set; }
        public int MaxSpeed { get; set; }
        public int TimerInterval { get; set; }

        public SettingsForm(int cursorSpeed, int minSpeed, int maxSpeed, int timerInterval)
        {
            InitializeComponent();
            CursorSpeed = cursorSpeed;
            MinSpeed = minSpeed;
            MaxSpeed = maxSpeed;
            TimerInterval = timerInterval;
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            numericUpDownSpeed.Value = CursorSpeed;
            numericUpDownSpeed.Minimum = MinSpeed;
            numericUpDownSpeed.Maximum = MaxSpeed;

            numericUpDownMin.Value = MinSpeed;
            numericUpDownMax.Value = MaxSpeed;
            numericUpDownTimer.Value = TimerInterval;

            labelSpeedDisplay.Text = $"Current Speed: {CursorSpeed}";
        }

        private void numericUpDownSpeed_ValueChanged(object sender, EventArgs e)
        {
            CursorSpeed = (int)numericUpDownSpeed.Value;
            labelSpeedDisplay.Text = $"Current Speed: {CursorSpeed}";
        }

        private void numericUpDownMin_ValueChanged(object sender, EventArgs e)
        {
            MinSpeed = (int)numericUpDownMin.Value;
            numericUpDownSpeed.Minimum = MinSpeed;
            if (numericUpDownSpeed.Value < MinSpeed)
                numericUpDownSpeed.Value = MinSpeed;
        }

        private void numericUpDownMax_ValueChanged(object sender, EventArgs e)
        {
            MaxSpeed = (int)numericUpDownMax.Value;
            numericUpDownSpeed.Maximum = MaxSpeed;
            if (numericUpDownSpeed.Value > MaxSpeed)
                numericUpDownSpeed.Value = MaxSpeed;
        }

        private void numericUpDownTimer_ValueChanged(object sender, EventArgs e)
        {
            TimerInterval = (int)numericUpDownTimer.Value;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            numericUpDownSpeed.Value = 10;
            numericUpDownMin.Value = 1;
            numericUpDownMax.Value = 100;
            numericUpDownTimer.Value = 20;
            MessageBox.Show("Settings reset to defaults!", "Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
