using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace keymou
{
    public partial class Form1 : Form
    {
        private MouseController _mouseController;
        private GlobalKeyboardHook _globalHook;
        private bool _isActive = false;
        private System.Windows.Forms.Timer _keyRepeatTimer;

        private HashSet<Keys> _pressedKeys = new HashSet<Keys>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _mouseController = new MouseController();
            _globalHook = new GlobalKeyboardHook();

            _globalHook.KeyDown += GlobalHook_KeyDown;
            _globalHook.KeyUp += GlobalHook_KeyUp;

            _keyRepeatTimer = new System.Windows.Forms.Timer();
            _keyRepeatTimer.Interval = 20;
            _keyRepeatTimer.Tick += KeyRepeatTimer_Tick;
            _keyRepeatTimer.Start();

            UpdateStatusLabel();
            UpdateSpeedLabel();
        }

        private void GlobalHook_KeyDown(object sender, Keys keyCode)
        {
            // Toggle activation with Ctrl+Alt+M
            if ((Control.ModifierKeys & Keys.Control) != 0 && (Control.ModifierKeys & Keys.Alt) != 0 && keyCode == Keys.M)
            {
                _isActive = !_isActive;
                UpdateStatusLabel();
                return;
            }

            // Open Settings with Ctrl+Alt+S
            if ((Control.ModifierKeys & Keys.Control) != 0 && (Control.ModifierKeys & Keys.Alt) != 0 && keyCode == Keys.S)
            {
                OpenSettings();
                return;
            }

            if (!_isActive)
                return;

            _pressedKeys.Add(keyCode);

            switch (keyCode)
            {
                case Keys.Z:
                    _mouseController.LeftClick();
                    break;
                case Keys.X:
                    _mouseController.RightClick();
                    break;
                case Keys.C:
                    _mouseController.MiddleClick();
                    break;
                case Keys.D:
                    _mouseController.DoubleClick();
                    break;
                case Keys.Up:
                case Keys.Down:
                case Keys.Left:
                case Keys.Right:
                    // Handled by timer for smooth movement
                    break;
                case Keys.W:
                    _mouseController.Scroll(1);
                    break;
                case Keys.S:
                    _mouseController.Scroll(-1);
                    break;
                case Keys.V:
                    _mouseController.LeftMouseDown();
                    break;
                case Keys.B:
                    _mouseController.LeftMouseUp();
                    break;
                case Keys.Add:
                    if (_mouseController.CursorSpeed < _mouseController.MaxSpeed)
                    {
                        _mouseController.CursorSpeed++;
                        UpdateSpeedLabel();
                    }
                    break;
                case Keys.Subtract:
                    if (_mouseController.CursorSpeed > _mouseController.MinSpeed)
                    {
                        _mouseController.CursorSpeed--;
                        UpdateSpeedLabel();
                    }
                    break;
            }
        }

        private void GlobalHook_KeyUp(object sender, Keys keyCode)
        {
            _pressedKeys.Remove(keyCode);
        }

        private void KeyRepeatTimer_Tick(object sender, EventArgs e)
        {
            if (!_isActive)
                return;

            int deltaX = 0;
            int deltaY = 0;

            if (_pressedKeys.Contains(Keys.Up))
                deltaY = -1;
            if (_pressedKeys.Contains(Keys.Down))
                deltaY = 1;
            if (_pressedKeys.Contains(Keys.Left))
                deltaX = -1;
            if (_pressedKeys.Contains(Keys.Right))
                deltaX = 1;

            if (deltaX != 0 || deltaY != 0)
            {
                _mouseController.MoveMouse(deltaX, deltaY);
            }
        }

        private void UpdateStatusLabel()
        {
            labelStatus.Text = _isActive ? "Status: ACTIVE" : "Status: INACTIVE";
            labelStatus.ForeColor = _isActive ? Color.Green : Color.Red;
        }

        private void UpdateSpeedLabel()
        {
            labelSpeed.Text = $"Speed: {_mouseController.CursorSpeed} ({_mouseController.MinSpeed}-{_mouseController.MaxSpeed})";
        }

        private void OpenSettings()
        {
            SettingsForm settingsForm = new SettingsForm(
                _mouseController.CursorSpeed,
                _mouseController.MinSpeed,
                _mouseController.MaxSpeed,
                _keyRepeatTimer.Interval
            );

            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                _mouseController.CursorSpeed = settingsForm.CursorSpeed;
                _mouseController.MinSpeed = settingsForm.MinSpeed;
                _mouseController.MaxSpeed = settingsForm.MaxSpeed;
                _keyRepeatTimer.Interval = settingsForm.TimerInterval;

                UpdateSpeedLabel();
                MessageBox.Show("Settings updated successfully!", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonSettings_Click(object sender, EventArgs e)
        {
            OpenSettings();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _keyRepeatTimer?.Stop();
            _globalHook?.Dispose();
        }
    }
}
