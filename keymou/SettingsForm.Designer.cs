namespace keymou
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

        private void InitializeComponent()
        {
            this.groupBoxCursorSettings = new System.Windows.Forms.GroupBox();
            this.labelSpeedDisplay = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.numericUpDownSpeed = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDownMin = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.numericUpDownMax = new System.Windows.Forms.NumericUpDown();
            this.groupBoxTimerSettings = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDownTimer = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonReset = new System.Windows.Forms.Button();
            this.groupBoxCursorSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMax)).BeginInit();
            this.groupBoxTimerSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTimer)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxCursorSettings
            // 
            this.groupBoxCursorSettings.Controls.Add(this.labelSpeedDisplay);
            this.groupBoxCursorSettings.Controls.Add(this.label4);
            this.groupBoxCursorSettings.Controls.Add(this.numericUpDownSpeed);
            this.groupBoxCursorSettings.Controls.Add(this.label1);
            this.groupBoxCursorSettings.Controls.Add(this.label2);
            this.groupBoxCursorSettings.Controls.Add(this.numericUpDownMin);
            this.groupBoxCursorSettings.Controls.Add(this.label3);
            this.groupBoxCursorSettings.Controls.Add(this.numericUpDownMax);
            this.groupBoxCursorSettings.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCursorSettings.Name = "groupBoxCursorSettings";
            this.groupBoxCursorSettings.Size = new System.Drawing.Size(350, 180);
            this.groupBoxCursorSettings.TabIndex = 0;
            this.groupBoxCursorSettings.TabStop = false;
            this.groupBoxCursorSettings.Text = "Cursor Speed Settings";
            // 
            // labelSpeedDisplay
            // 
            this.labelSpeedDisplay.AutoSize = true;
            this.labelSpeedDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSpeedDisplay.ForeColor = System.Drawing.Color.Green;
            this.labelSpeedDisplay.Location = new System.Drawing.Point(6, 150);
            this.labelSpeedDisplay.Name = "labelSpeedDisplay";
            this.labelSpeedDisplay.Size = new System.Drawing.Size(130, 17);
            this.labelSpeedDisplay.TabIndex = 7;
            this.labelSpeedDisplay.Text = "Current Speed: 10";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Current Speed:";
            // 
            // numericUpDownSpeed
            // 
            this.numericUpDownSpeed.Location = new System.Drawing.Point(200, 27);
            this.numericUpDownSpeed.Name = "numericUpDownSpeed";
            this.numericUpDownSpeed.Size = new System.Drawing.Size(144, 20);
            this.numericUpDownSpeed.TabIndex = 1;
            this.numericUpDownSpeed.ValueChanged += new System.EventHandler(this.numericUpDownSpeed_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Minimum (1):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Maximum (100):";
            // 
            // numericUpDownMin
            // 
            this.numericUpDownMin.Location = new System.Drawing.Point(200, 59);
            this.numericUpDownMin.Name = "numericUpDownMin";
            this.numericUpDownMin.Size = new System.Drawing.Size(144, 20);
            this.numericUpDownMin.TabIndex = 3;
            this.numericUpDownMin.ValueChanged += new System.EventHandler(this.numericUpDownMin_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 130);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Minimum Range:";
            // 
            // numericUpDownMax
            // 
            this.numericUpDownMax.Location = new System.Drawing.Point(200, 97);
            this.numericUpDownMax.Name = "numericUpDownMax";
            this.numericUpDownMax.Size = new System.Drawing.Size(144, 20);
            this.numericUpDownMax.TabIndex = 5;
            this.numericUpDownMax.ValueChanged += new System.EventHandler(this.numericUpDownMax_ValueChanged);
            // 
            // groupBoxTimerSettings
            // 
            this.groupBoxTimerSettings.Controls.Add(this.label5);
            this.groupBoxTimerSettings.Controls.Add(this.numericUpDownTimer);
            this.groupBoxTimerSettings.Controls.Add(this.label6);
            this.groupBoxTimerSettings.Location = new System.Drawing.Point(12, 200);
            this.groupBoxTimerSettings.Name = "groupBoxTimerSettings";
            this.groupBoxTimerSettings.Size = new System.Drawing.Size(350, 80);
            this.groupBoxTimerSettings.TabIndex = 1;
            this.groupBoxTimerSettings.TabStop = false;
            this.groupBoxTimerSettings.Text = "Performance Settings";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Timer Interval (ms) (20):";
            // 
            // numericUpDownTimer
            // 
            this.numericUpDownTimer.Location = new System.Drawing.Point(200, 22);
            this.numericUpDownTimer.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numericUpDownTimer.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numericUpDownTimer.Name = "numericUpDownTimer";
            this.numericUpDownTimer.Size = new System.Drawing.Size(144, 20);
            this.numericUpDownTimer.TabIndex = 2;
            this.numericUpDownTimer.Value = new decimal(new int[] { 20, 0, 0, 0 });
            this.numericUpDownTimer.ValueChanged += new System.EventHandler(this.numericUpDownTimer_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 50);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(273, 13);
            this.label6.TabIndex = 3;
            this.label6.Text = "Lower = Faster (but higher CPU). Min: 5ms, Max: 100ms";
            // 
            // buttonOK
            // 
            this.buttonOK.Location = new System.Drawing.Point(50, 295);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(75, 23);
            this.buttonOK.TabIndex = 2;
            this.buttonOK.Text = "OK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(170, 295);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 3;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonReset
            // 
            this.buttonReset.Location = new System.Drawing.Point(260, 295);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(75, 23);
            this.buttonReset.TabIndex = 4;
            this.buttonReset.Text = "Reset";
            this.buttonReset.UseVisualStyleBackColor = true;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(374, 330);
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.groupBoxTimerSettings);
            this.Controls.Add(this.groupBoxCursorSettings);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Keyboard Mouse Controller - Settings";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            this.groupBoxCursorSettings.ResumeLayout(false);
            this.groupBoxCursorSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMax)).EndInit();
            this.groupBoxTimerSettings.ResumeLayout(false);
            this.groupBoxTimerSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTimer)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBoxCursorSettings;
        private System.Windows.Forms.Label labelSpeedDisplay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericUpDownSpeed;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDownMin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDownMax;
        private System.Windows.Forms.GroupBox groupBoxTimerSettings;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericUpDownTimer;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonReset;
    }
}
