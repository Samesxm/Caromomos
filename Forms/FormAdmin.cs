using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SistemaEscolarModerno.Forms
{
    public partial class FormAdmin : Form
    {
        private FlowLayoutPanel flow = null!;
        private TextBox txtBuscar = null!;
        private Button btnAgregar = null!;

        private readonly string _cs;
        private int _idRolSecretaria;

        public FormAdmin()
        {
            InitializeComponent();

            _cs = ConfigurationManager.ConnectionStrings["InstitutoAurora"]?.ConnectionString
                  ?? throw new InvalidOperationException("Falta la cadena 'InstitutoAurora'.");

            Controls.Clear();
            BuildUI();

            this.Load += async (s, e) =>
            {
                await ObtenerIdRolSecretaria();
                await CargarSecretarias();
            };
        }

        private void BuildUI()
        {
            Text = "Administración de Secretarías";
            BackColor = Color.FromArgb(28, 31, 48);
            ForeColor = Color.White;
            Padding = new Padding(14);
            DoubleBuffered = true;

            var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(main);

            // Barra superior: Buscar + Agregar
            var bar = new Panel { Dock = DockStyle.Fill, Height = 56 };
            var lblBuscar = new Label
            {
                Text = "Buscar:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(0, 16)
            };
            txtBuscar = new TextBox
            {
                PlaceholderText = "Nombre o usuario…",
                Font = new Font("Segoe UI", 10f),
                Width = 260,
                Location = new Point(70, 12)
            };
            txtBuscar.TextChanged += (s, e) => FiltrarTarjetas();

            btnAgregar = new Button
            {
                Text = "Nueva secretaria",
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Height = 32,
                Width = 160,
                Location = new Point(350, 12)
            };
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.Click += async (s, e) => await AbrirDialogoYCrear();

            bar.Controls.Add(lblBuscar);
            bar.Controls.Add(txtBuscar);
            bar.Controls.Add(btnAgregar);
            main.Controls.Add(bar, 0, 0);

            // Flow de tarjetas
            flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, WrapContents = true };
            main.Controls.Add(flow, 0, 1);
        }

        // ====== DATA ======
        private async System.Threading.Tasks.Task ObtenerIdRolSecretaria()
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SELECT id_rol FROM dbo.rol WHERE nombre_rol = 'Secretaria';", con);
            await con.OpenAsync();
            var v = await cmd.ExecuteScalarAsync();
            if (v == null) throw new InvalidOperationException("No existe el rol 'Secretaria'.");
            _idRolSecretaria = Convert.ToInt32(v);
        }

        private async System.Threading.Tasks.Task CargarSecretarias()
        {
            flow.SuspendLayout();
            flow.Controls.Clear();

            const string sql = @"
                SELECT u.id_usuario, u.nombre_usuario, u.nombre_completo
                FROM dbo.[usuario] u
                WHERE u.id_rol = @rol
                ORDER BY u.nombre_completo;";

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@rol", _idRolSecretaria);
            await con.OpenAsync();

            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                int id = rd.GetInt32(0);
                string usr = rd.GetString(1);
                string nom = rd.GetString(2);

                var card = new SecretaryItemCard(id, usr, nom);
                card.DeleteRequested += async (s, idSel) => await EliminarSecretaria(idSel);
                flow.Controls.Add(card);
            }

            flow.ResumeLayout();
            FiltrarTarjetas();
        }

        private async System.Threading.Tasks.Task AbrirDialogoYCrear()
        {
            using var dlg = new DlgNuevaSecretaria();
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            string nombre = dlg.Nombre;
            string usuario = dlg.Usuario;
            string pwd = dlg.Contrasena;

            string hash = Security.HashPassword(pwd);

            const string insertSql = @"
                INSERT INTO dbo.[usuario] (nombre_usuario, [password], nombre_completo, id_rol)
                VALUES (@u, @p, @n, @rol);";

            try
            {
                using var con = new SqlConnection(_cs);
                using var cmd = new SqlCommand(insertSql, con);
                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@p", hash);
                cmd.Parameters.AddWithValue("@n", nombre);
                cmd.Parameters.AddWithValue("@rol", _idRolSecretaria);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                await CargarSecretarias();

                MessageBox.Show("Secretaria creada correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("El usuario ya existe. Elige otro nombre de usuario.",
                    "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear la secretaria:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task EliminarSecretaria(int idUsuario)
        {
            var r = MessageBox.Show("¿Eliminar esta secretaria? Esta acción no se puede deshacer.",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return;

            const string delSql = @"DELETE FROM dbo.[usuario]
                                    WHERE id_usuario = @id AND id_rol = @rol;";

            try
            {
                using var con = new SqlConnection(_cs);
                using var cmd = new SqlCommand(delSql, con);
                cmd.Parameters.AddWithValue("@id", idUsuario);
                cmd.Parameters.AddWithValue("@rol", _idRolSecretaria);

                await con.OpenAsync();
                int rows = await cmd.ExecuteNonQueryAsync();

                if (rows == 0)
                {
                    MessageBox.Show("No se pudo eliminar (¿no es secretaria o no existe?).",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await CargarSecretarias();
                MessageBox.Show("Secretaria eliminada.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo eliminar. Puede estar referenciada por otros registros.\n" +
                                "Sugerencia: baja lógica (campo 'activo') en lugar de borrado físico.\n\n" + ex.Message,
                                "Restricción de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarTarjetas()
        {
            string q = (txtBuscar.Text ?? "").Trim().ToUpperInvariant();
            foreach (Control c in flow.Controls)
            {
                if (c is SecretaryItemCard card)
                {
                    bool visible = card.Nombre.ToUpperInvariant().Contains(q) ||
                                   card.Usuario.ToUpperInvariant().Contains(q);
                    card.Visible = visible;
                }
            }
        }
    }
}
