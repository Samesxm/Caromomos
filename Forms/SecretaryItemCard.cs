using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaEscolarModerno.Forms
{
    // ✅ Debe ser partial porque existe SecretaryItemCard.Designer.cs
    public partial class SecretaryItemCard : UserControl
    {
        public int IdUsuario { get; }
        public string Usuario { get; }
        public string Nombre { get; }

        public event EventHandler<int>? DeleteRequested;

        // Campos UI (se crean en BuildUI, por eso null-forgiving)
        private Button _btnEliminar = null!;
        private Label _lblNombre = null!;
        private Label _lblUsuario = null!;

        public SecretaryItemCard(int idUsuario, string usuario, string nombre)
        {
            InitializeComponent(); // ✅ existe en el .Designer.cs (aunque esté vacío)

            IdUsuario = idUsuario;
            Usuario = usuario ?? string.Empty;
            Nombre = nombre ?? string.Empty;

            BuildUI();            // construimos la interfaz por código
        }

        private void BuildUI()
        {
            // Si el diseñador puso algo, lo limpiamos para usar nuestra UI
            Controls.Clear();

            Height = 90;
            Width = 360;
            Margin = new Padding(8);
            BackColor = Color.FromArgb(36, 40, 60);
            ForeColor = Color.White;
            DoubleBuffered = true;

            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                BackColor = Color.FromArgb(42, 47, 70)
            };
            panel.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(65, 71, 100), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };

            _lblNombre = new Label
            {
                Text = Nombre,
                AutoSize = false,
                Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 26
            };

            _lblUsuario = new Label
            {
                Text = $"@{Usuario}",
                AutoSize = false,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(160, 170, 200),
                Dock = DockStyle.Top,
                Height = 22
            };

            _btnEliminar = new Button
            {
                Text = "Eliminar",
                Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
                BackColor = Color.FromArgb(220, 76, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 90,
                Height = 30
            };
            _btnEliminar.FlatAppearance.BorderSize = 0;
            _btnEliminar.Click += (s, e) => DeleteRequested?.Invoke(this, IdUsuario);

            panel.Resize += (s, e) =>
            {
                _btnEliminar.Location = new Point(panel.Width - _btnEliminar.Width - 16,
                                                  panel.Height - _btnEliminar.Height - 12);
            };
            // Posición inicial
            _btnEliminar.Location = new Point(panel.Width - 90 - 16, panel.Height - 30 - 12);

            panel.Controls.Add(_btnEliminar);
            panel.Controls.Add(_lblUsuario);
            panel.Controls.Add(_lblNombre);
            Controls.Add(panel);
        }
    }
}
