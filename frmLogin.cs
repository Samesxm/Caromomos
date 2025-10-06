using System;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SistemaEscolarModerno
{
    public partial class frmLogin : Form
    {
        private readonly string _cs;

        public frmLogin()
        {
            InitializeComponent();
            _cs = ConfigurationManager.ConnectionStrings["InstitutoAurora"]?.ConnectionString
                  ?? throw new InvalidOperationException("Falta la cadena de conexión 'InstitutoAurora'.");
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string pwd = txtContrasena.Text.Trim();

            // Internamente se verifican las reglas, pero no se muestran al usuario
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pwd))
            {
                MostrarMensajeAccesoDenegado();
                return;
            }

            try
            {
                bool ok = Autenticar(user, pwd, out string rol, out int idUsuario, out bool migrada);

                if (ok)
                {
                    // Si se migró la contraseña a hash, se hace en silencio
                    var menu = new frmPrincipal(rol);
                    menu.Show();
                    this.Hide();
                }
                else
                {
                    MostrarMensajeAccesoDenegado();
                }
            }
            catch (Exception)
            {
                MostrarMensajeAccesoDenegado();
            }
        }

        private void MostrarMensajeAccesoDenegado()
        {
            var r = MessageBox.Show("Datos incorrectos. ¿Desea volver a intentar?",
                                    "Acceso Denegado",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Warning);
            if (r == DialogResult.Yes)
            {
                txtContrasena.Clear();
                txtUsuario.Focus();
                txtUsuario.SelectAll();
            }
            else
            {
                Application.Exit();
            }
        }

        private bool Autenticar(string user, string pwd, out string rol, out int idUsuario, out bool migrada)
        {
            rol = "";
            idUsuario = 0;
            migrada = false;

            const string sql = @"
                SELECT TOP 1 u.id_usuario, u.[password], r.nombre_rol
                FROM dbo.[usuario] u
                JOIN dbo.rol r ON r.id_rol = u.id_rol
                WHERE UPPER(u.nombre_usuario) = UPPER(@user);";

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@user", user);

            con.Open();
            using var rd = cmd.ExecuteReader(CommandBehavior.SingleRow);

            if (!rd.Read()) return false; // Usuario no existe

            idUsuario = rd.GetInt32(0);
            string storedPwd = rd.GetString(1);
            rol = rd.GetString(2);

            // Verifica hash seguro (PBKDF2)
            if (Security.IsHashed(storedPwd))
            {
                return Security.VerifyPassword(pwd, storedPwd);
            }
            else
            {
                // Migración automática si la contraseña era texto plano
                if (storedPwd == pwd && Security.IsStrongPassword(pwd))
                {
                    rd.Close();
                    string nuevoHash = Security.HashPassword(pwd);
                    using var upd = new SqlCommand(
                        "UPDATE dbo.[usuario] SET [password] = @nuevo WHERE id_usuario = @id;", con);
                    upd.Parameters.AddWithValue("@nuevo", nuevoHash);
                    upd.Parameters.AddWithValue("@id", idUsuario);
                    upd.ExecuteNonQuery();
                    migrada = true;
                    return true;
                }
                return false;
            }
        }

        private void iconVerContrasena_Click(object sender, EventArgs e)
        {
            if (txtContrasena.PasswordChar == '*')
            {
                txtContrasena.PasswordChar = '\0';
                iconVerContrasena.IconChar = FontAwesome.Sharp.IconChar.Eye;
            }
            else
            {
                txtContrasena.PasswordChar = '*';
                iconVerContrasena.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Evento vacío (solo para evitar error de diseñador)
        }
    }
}
