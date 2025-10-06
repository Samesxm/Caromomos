using System;
using System.Configuration;          
using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Microsoft.Data.SqlClient;       

namespace SistemaEscolarModerno
{
    public partial class frmPrincipal : Form
    {
        private FontAwesome.Sharp.IconButton? currentBtn;
        private Panel leftBorderBtn;
        private Form? currentChildForm;
        private readonly string usuarioLogueado;

        private readonly string _cs;

        public frmPrincipal(string tipoUsuario)
        {
            InitializeComponent();

            usuarioLogueado = tipoUsuario;

            _cs = ConfigurationManager.ConnectionStrings["InstitutoAurora"]?.ConnectionString
                  ?? throw new InvalidOperationException(
                      "No se encontró la cadena de conexión 'InstitutoAurora' en App.config.");

            leftBorderBtn = new Panel();
            leftBorderBtn.Size = new Size(7, 60);
            panelMenu.Controls.Add(leftBorderBtn);
        }

        private struct RGBColors
        {
            public static Color color1 = Color.FromArgb(172, 126, 241);
            public static Color color2 = Color.FromArgb(249, 118, 176);
            public static Color color3 = Color.FromArgb(253, 138, 114);
            public static Color color4 = Color.FromArgb(95, 77, 221);
            public static Color color5 = Color.FromArgb(24, 161, 251);
            public static Color color6 = Color.FromArgb(0, 255, 127);
        }

        private SqlConnection ObtenerConexion()
            => new SqlConnection(_cs);

        private void ProbarConexion()
        {
            using var con = ObtenerConexion();
            con.Open();  // si no lanza excepción, conectó bien
        }

        private void ActivateButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableButton();
                currentBtn = (IconButton)senderBtn;
                currentBtn.BackColor = Color.FromArgb(37, 36, 81);
                currentBtn.ForeColor = color;
                currentBtn.TextAlign = ContentAlignment.MiddleCenter;
                currentBtn.IconColor = color;
                currentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                currentBtn.ImageAlign = ContentAlignment.MiddleRight;
                leftBorderBtn.BackColor = color;
                leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                leftBorderBtn.Visible = true;
                leftBorderBtn.BringToFront();
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                lblTitleChildForm.Text = currentBtn.Text;
            }
        }

        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = Color.FromArgb(31, 30, 68);
                currentBtn.ForeColor = Color.Gainsboro;
                currentBtn.TextAlign = ContentAlignment.MiddleLeft;
                currentBtn.IconColor = Color.Gainsboro;
                currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
                currentChildForm.Close();

            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelDesktop.Controls.Add(childForm);
            panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void Reset()
        {
            DisableButton();
            leftBorderBtn.Visible = false;
            iconCurrentChildForm.IconChar = IconChar.Home;
            lblTitleChildForm.Text = "Inicio";
            if (currentChildForm != null)
                currentChildForm.Close();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            // Ocultar módulos según rol
            if (usuarioLogueado == "Secretaria")
            {
                btnAdmin.Visible = false;
                btnBitacora.Visible = false;
            }

            // ✅ Probar conexión al abrir el formulario
            try
            {
                ProbarConexion();
                // Muestra un aviso corto de éxito (puedes comentar si no quieres mensaje)
                MessageBox.Show("Conectado correctamente a la base de datos.",
                                "BD · Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar a la base de datos:\n" + ex.Message,
                                "BD · Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInscripcion_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new Forms.FormInscripcion());
        }

        private void btnCalificaciones_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color2);
            OpenChildForm(new Forms.FormCalificaciones());
        }

        private void btnBoletas_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color3);
            OpenChildForm(new Forms.FormBoletas());
        }

        private void btnEstadisticas_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color4);
            OpenChildForm(new Forms.FormEstadisticas());
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color5);
            OpenChildForm(new Forms.FormAdmin());
        }

        private void btnAyuda_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color6);
            OpenChildForm(new Forms.FormAyuda());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void btnBitacora_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, Color.FromArgb(255, 193, 7));
            OpenChildForm(new Forms.FormBitacora());
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // vacío
        }
    }
}
