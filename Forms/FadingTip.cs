using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaEscolarModerno.Forms
{
    public sealed class FadingTip : Form
    {
        private readonly Label _label;
        private readonly System.Windows.Forms.Timer _lifeTimer;
        private readonly System.Windows.Forms.Timer _fadeTimer;

        public FadingTip(string text)
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            Opacity = 0.98;
            BackColor = Color.FromArgb(36, 38, 50);

            _label = new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(220, 225, 235),
                Font = new Font("Segoe UI", 9.5f),
                AutoSize = true,
                MaximumSize = new Size(320, 0),
                Padding = new Padding(10),
                BackColor = Color.Transparent
            };

            var container = new Panel
            {
                BackColor = Color.FromArgb(36, 38, 50),
                Padding = new Padding(6),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            container.Controls.Add(_label);
            Controls.Add(container);
            AutoSize = true;

            // Borde sutil
            Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(65, 70, 90));
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            };

            _lifeTimer = new System.Windows.Forms.Timer { Interval = 2000 };
            _lifeTimer.Tick += (s, e) =>
            {
                _lifeTimer.Stop();
                _fadeTimer.Start();
            };

            _fadeTimer = new System.Windows.Forms.Timer { Interval = 50 };
            _fadeTimer.Tick += (s, e) =>
            {
                Opacity -= 0.08;
                if (Opacity <= 0.02)
                {
                    _fadeTimer.Stop();
                    Close();
                }
            };
        }

        public void ShowNear(Control anchor)
        {
            var screenPoint = anchor.PointToScreen(new Point(0, anchor.Height + 6));
            Location = screenPoint;
            Show();
            _lifeTimer.Start();
        }
    }
}
