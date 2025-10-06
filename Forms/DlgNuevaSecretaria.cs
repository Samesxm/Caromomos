using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using FontAwesome.Sharp;
// Evitar ambigüedad de Timer
using Timer = System.Windows.Forms.Timer;

namespace SistemaEscolarModerno.Forms
{
    public partial class DlgNuevaSecretaria : Form
    {
        // ===== Salida pública =====
        public string Usuario => _txtUsuario.Text.Trim();
        public string Nombre => _txtNombre.Text.Trim();
        public string Contrasena => _txtContrasena.Text;

        // Para que el padre sepa si era edición
        public bool IsEdit { get; }

        // ===== Controles (creados en BuildUI) =====
        private TextBox _txtUsuario = null!;
        private TextBox _txtNombre = null!;
        private TextBox _txtContrasena = null!;
        private Button _btnCrear = null!;
        private Button _btnCancelar = null!;
        private Button _btnModificar = null!;
        private IconButton _btnVer = null!;
        private Label _lblRequisitos = null!;
        private Timer _timerFade = null!;

        // ===== Reglas =====
        private const int MAX_USUARIO = 20;
        private const int MAX_NOMBRE = 60;
        private const int MIN_PWD = 8;
        private const int MAX_PWD = 20;

        private static readonly Regex RxUsuarioSolo = new(@"^[A-Za-z0-9_.-]{0,20}$");
        private static readonly Regex RxMayus = new("[A-Z]");
        private static readonly Regex RxMinus = new("[a-z]");
        private static readonly Regex RxNum = new("[0-9]");
        private static readonly Regex RxEsp = new("[^A-Za-z0-9]");

        private bool _passwordVisible = false;
        private bool _tipMostrado = false;

        // ===== Constructores =====
        public DlgNuevaSecretaria() : this(isEdit: false, usuarioInicial: null, nombreInicial: null, contraseniaInicial: null) { }

        public DlgNuevaSecretaria(bool isEdit, string? usuarioInicial, string? nombreInicial, string? contraseniaInicial)
        {
            InitializeComponent();
            IsEdit = isEdit;
            BuildUI();

            if (usuarioInicial is not null) _txtUsuario.Text = usuarioInicial;
            if (nombreInicial is not null) _txtNombre.Text = nombreInicial;
            if (contraseniaInicial is not null) _txtContrasena.Text = contraseniaInicial;

            // En edición, cambia textos
            if (IsEdit)
            {
                Text = "Modificar Secretaria";
                foreach (Control c in Controls)
                {
                    if (c is Label l && l.Text.StartsWith("Registrar"))
                        l.Text = "Modificar datos de secretaria";
                }
                _btnCrear.Text = "Guardar";
                _btnModificar.Visible = false; // ya estamos en modo edición
            }

            VerificarValidez();
        }

        // ====================== UI ======================
        private void BuildUI()
        {
            // Form
            Text = "Nueva Secretaria";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            ClientSize = new Size(520, 430);
            DoubleBuffered = true;

            // Título
            var lblTitulo = new Label
            {
                Text = "Registrar nueva secretaria",
                Font = new Font("Segoe UI Semibold", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 33, 45),
                AutoSize = true,
                Location = new Point(110, 22)
            };
            Controls.Add(lblTitulo);

            // ===== Usuario =====
            var lblUsuario = LabelMini("Usuario");
            lblUsuario.Location = new Point(60, 80);
            Controls.Add(lblUsuario);

            _txtUsuario = TextBoxBase();
            _txtUsuario.Location = new Point(60, 105);
            _txtUsuario.MaxLength = MAX_USUARIO;
            _txtUsuario.KeyPress += ValidarUsuario;           // filtra teclas
            _txtUsuario.TextChanged += (object? s, EventArgs e) =>
            {
                // sanea pegado + estado
                if (!RxUsuarioSolo.IsMatch(_txtUsuario.Text))
                {
                    int sel = _txtUsuario.SelectionStart;
                    _txtUsuario.Text = Regex.Replace(_txtUsuario.Text, @"[^A-Za-z0-9_.-]", "");
                    _txtUsuario.SelectionStart = Math.Min(sel, _txtUsuario.Text.Length);
                }
                VerificarValidez();
            };
            Controls.Add(_txtUsuario);

            // ===== Nombre =====
            var lblNombre = LabelMini("Nombre completo");
            lblNombre.Location = new Point(60, 150);
            Controls.Add(lblNombre);

            _txtNombre = TextBoxBase();
            _txtNombre.Location = new Point(60, 175);
            _txtNombre.MaxLength = MAX_NOMBRE;
            _txtNombre.KeyPress += ValidarNombre;             // letras y espacios
            _txtNombre.TextChanged += (object? s, EventArgs e) => VerificarValidez();
            Controls.Add(_txtNombre);

            // ===== Contraseña =====
            var lblContra = LabelMini("Contraseña");
            lblContra.Location = new Point(60, 220);
            Controls.Add(lblContra);

            _txtContrasena = TextBoxBase();
            _txtContrasena.Location = new Point(60, 245);
            _txtContrasena.MaxLength = MAX_PWD;
            _txtContrasena.UseSystemPasswordChar = true;
            _txtContrasena.TextChanged += (object? s, EventArgs e) => VerificarValidez();
            _txtContrasena.Enter += MostrarRequisitos;
            Controls.Add(_txtContrasena);

            _btnVer = new IconButton
            {
                IconChar = IconChar.EyeSlash,
                IconColor = Color.Gray,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(35, 30),
                Location = new Point(_txtContrasena.Right + 5, _txtContrasena.Top),
                Cursor = Cursors.Hand
            };
            _btnVer.FlatAppearance.BorderSize = 0;
            _btnVer.Click += TogglePasswordView;
            Controls.Add(_btnVer);

            // Requisitos (tip suave)
            _lblRequisitos = new Label
            {
                Text = "Debe tener: mayúscula, minúscula, número, símbolo y entre 8–20 caracteres.",
                ForeColor = Color.FromArgb(90, 90, 90),
                BackColor = Color.LightYellow,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9),
                Padding = new Padding(8),
                AutoSize = false,
                Width = 400,
                Height = 50,
                Location = new Point(60, 285),
                Visible = false
            };
            Controls.Add(_lblRequisitos);

            _timerFade = new Timer { Interval = 100 };
            _timerFade.Tick += (object? s, EventArgs e) =>
            {
                if (_lblRequisitos.Visible)
                {
                    var c = _lblRequisitos.ForeColor;
                    int nextA = Math.Max(0, c.A - 25);
                    _lblRequisitos.ForeColor = Color.FromArgb(nextA, c.R, c.G, c.B);
                    if (nextA == 0)
                    {
                        _lblRequisitos.Visible = false;
                        _timerFade.Stop();
                    }
                }
                else
                {
                    _timerFade.Stop();
                }
            };

            // ===== Botones =====
            _btnCrear = BotonPrimario(IsEdit ? "Guardar" : "Crear", new Point(70, 350));
            _btnCrear.Click += Crear_Click;
            Controls.Add(_btnCrear);


            _btnCancelar = BotonPeligro("Cancelar", new Point(330, 350));
            _btnCancelar.Click += (object? s, EventArgs e) => Close();
            Controls.Add(_btnCancelar);
        }

        // ====================== Lógica ======================
        private void Crear_Click(object? sender, EventArgs e)
        {
            // Validación de credenciales y nombre real
            if (!ValidaTodo(out string? error))
            {
                MessageBox.Show(error ?? "Verifique los campos.", "Advertencia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void VerificarValidez()
        {
            bool valido = ValidaTodo(out _);
            _btnCrear.Enabled = valido;
            _btnCrear.BackColor = valido ? Color.FromArgb(35, 170, 100) : Color.LightGray;
        }

        private bool ValidaTodo(out string? error)
        {
            error = null;

            string usr = _txtUsuario.Text;
            string nom = _txtNombre.Text;
            string pwd = _txtContrasena.Text;

            // Usuario
            if (string.IsNullOrWhiteSpace(usr))
            {
                error = "El usuario es obligatorio.";
                return false;
            }
            if (usr.Length > MAX_USUARIO || !Regex.IsMatch(usr, @"^[A-Za-z0-9_.-]{1,20}$"))
            {
                error = "Usuario inválido: solo letras, números, _ . - y máx. 20 caracteres.";
                return false;
            }

            // Nombre real (heurístico)
            if (!RealNameValidator.IsLikelyRealSpanishName(nom, out string nameError))
            {
                error = nameError;
                return false;
            }
            if (nom.Length > MAX_NOMBRE)
            {
                error = $"Nombre demasiado largo (máx {MAX_NOMBRE}).";
                return false;
            }

            // Contraseña
            if (!(pwd.Length >= MIN_PWD && pwd.Length <= MAX_PWD
                  && RxMayus.IsMatch(pwd) && RxMinus.IsMatch(pwd)
                  && RxNum.IsMatch(pwd) && RxEsp.IsMatch(pwd)))
            {
                error = "La contraseña debe tener 8–20 caracteres, mayúscula, minúscula, número y símbolo.";
                return false;
            }

            return true;
        }

        private void MostrarRequisitos(object? sender, EventArgs e)
        {
            if (_tipMostrado) return;
            _tipMostrado = true;

            _lblRequisitos.ForeColor = Color.FromArgb(255, 90, 90, 90);
            _lblRequisitos.Visible = true;

            var temp = new Timer { Interval = 2000 };
            temp.Tick += (object? s, EventArgs _) =>
            {
                temp.Stop();
                _timerFade.Start();
                temp.Dispose();
            };
            temp.Start();
        }

        private void TogglePasswordView(object? sender, EventArgs e)
        {
            _passwordVisible = !_passwordVisible;
            _txtContrasena.UseSystemPasswordChar = !_passwordVisible;
            _btnVer.IconChar = _passwordVisible ? IconChar.Eye : IconChar.EyeSlash;
        }

        // ===== Filtros de entrada =====
        private void ValidarUsuario(object? sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            bool permitido = char.IsLetterOrDigit(e.KeyChar) || e.KeyChar is '_' or '.' or '-';
            if (!permitido || _txtUsuario.Text.Length >= MAX_USUARIO) e.Handled = true;
        }

        private void ValidarNombre(object? sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            // letras (incluye acentos) y espacios y guión/apóstrofe (para nombres reales como O’Connor, María-José)
            bool permitido = char.IsLetter(e.KeyChar) || char.IsWhiteSpace(e.KeyChar) || e.KeyChar is '-' or '’' or '\'';
            if (!permitido || _txtNombre.Text.Length >= MAX_NOMBRE) e.Handled = true;
        }

        // ====================== Helpers UI ======================
        private static Label LabelMini(string text) => new()
        {
            Text = text,
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(70, 80, 90),
            AutoSize = true
        };

        private static TextBox TextBoxBase() => new()
        {
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(247, 248, 250),
            ForeColor = Color.FromArgb(20, 25, 30),
            Width = 300
        };

        private static Button BotonPrimario(string text, Point loc) => new()
        {
            Text = text,
            Location = loc,
            Size = new Size(120, 36),
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(35, 170, 100),
            Font = new Font("Segoe UI Semibold", 10),
            UseVisualStyleBackColor = false,
            TabStop = true
        };

        private static Button BotonSecundario(string text, Point loc) => new()
        {
            Text = text,
            Location = loc,
            Size = new Size(120, 36),
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(70, 140, 200),
            Font = new Font("Segoe UI Semibold", 10),
            UseVisualStyleBackColor = false,
            TabStop = false
        };

        private static Button BotonPeligro(string text, Point loc) => new()
        {
            Text = text,
            Location = loc,
            Size = new Size(120, 36),
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(200, 70, 70),
            Font = new Font("Segoe UI Semibold", 10),
            UseVisualStyleBackColor = false,
            TabStop = false
        };
    }
}
