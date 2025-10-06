namespace SistemaEscolarModerno
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            panelMenu = new Panel();
            btnAyuda = new FontAwesome.Sharp.IconButton();
            btnBitacora = new FontAwesome.Sharp.IconButton();
            btnSalir = new FontAwesome.Sharp.IconButton();
            btnAdmin = new FontAwesome.Sharp.IconButton();
            btnEstadisticas = new FontAwesome.Sharp.IconButton();
            btnBoletas = new FontAwesome.Sharp.IconButton();
            btnCalificaciones = new FontAwesome.Sharp.IconButton();
            btnInscripcion = new FontAwesome.Sharp.IconButton();
            panelLogo = new Panel();
            btnHome = new PictureBox();
            panelTitleBar = new Panel();
            lblTitleChildForm = new Label();
            iconCurrentChildForm = new FontAwesome.Sharp.IconPictureBox();
            panelDesktop = new Panel();
            label1 = new Label();
            panelMenu.SuspendLayout();
            panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnHome).BeginInit();
            panelTitleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconCurrentChildForm).BeginInit();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(31, 30, 68);
            panelMenu.Controls.Add(btnAyuda);
            panelMenu.Controls.Add(btnBitacora);
            panelMenu.Controls.Add(btnSalir);
            panelMenu.Controls.Add(btnAdmin);
            panelMenu.Controls.Add(btnEstadisticas);
            panelMenu.Controls.Add(btnBoletas);
            panelMenu.Controls.Add(btnCalificaciones);
            panelMenu.Controls.Add(btnInscripcion);
            panelMenu.Controls.Add(panelLogo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(220, 653);
            panelMenu.TabIndex = 0;
            // 
            // btnAyuda
            // 
            btnAyuda.Dock = DockStyle.Top;
            btnAyuda.FlatAppearance.BorderSize = 0;
            btnAyuda.FlatStyle = FlatStyle.Flat;
            btnAyuda.ForeColor = Color.Gainsboro;
            btnAyuda.IconChar = FontAwesome.Sharp.IconChar.CircleQuestion;
            btnAyuda.IconColor = Color.Gainsboro;
            btnAyuda.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAyuda.IconSize = 32;
            btnAyuda.ImageAlign = ContentAlignment.MiddleLeft;
            btnAyuda.Location = new Point(0, 500);
            btnAyuda.Name = "btnAyuda";
            btnAyuda.Padding = new Padding(10, 0, 20, 0);
            btnAyuda.Size = new Size(220, 60);
            btnAyuda.TabIndex = 6;
            btnAyuda.Text = "Ayuda";
            btnAyuda.TextAlign = ContentAlignment.MiddleLeft;
            btnAyuda.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAyuda.UseVisualStyleBackColor = true;
            btnAyuda.Click += btnAyuda_Click;
            // 
            // btnBitacora
            // 
            btnBitacora.Dock = DockStyle.Top;
            btnBitacora.FlatAppearance.BorderSize = 0;
            btnBitacora.FlatStyle = FlatStyle.Flat;
            btnBitacora.ForeColor = Color.Gainsboro;
            btnBitacora.IconChar = FontAwesome.Sharp.IconChar.Book;
            btnBitacora.IconColor = Color.Gainsboro;
            btnBitacora.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnBitacora.IconSize = 32;
            btnBitacora.ImageAlign = ContentAlignment.MiddleLeft;
            btnBitacora.Location = new Point(0, 440);
            btnBitacora.Name = "btnBitacora";
            btnBitacora.Padding = new Padding(10, 0, 20, 0);
            btnBitacora.Size = new Size(220, 60);
            btnBitacora.TabIndex = 6;
            btnBitacora.Text = "Bitacora";
            btnBitacora.TextAlign = ContentAlignment.MiddleLeft;
            btnBitacora.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBitacora.UseVisualStyleBackColor = true;
            btnBitacora.Click += btnBitacora_Click;
            // 
            // btnSalir
            // 
            btnSalir.Dock = DockStyle.Bottom;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.ForeColor = Color.Gainsboro;
            btnSalir.IconChar = FontAwesome.Sharp.IconChar.SignOutAlt;
            btnSalir.IconColor = Color.Gainsboro;
            btnSalir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSalir.IconSize = 32;
            btnSalir.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalir.Location = new Point(0, 593);
            btnSalir.Name = "btnSalir";
            btnSalir.Padding = new Padding(10, 0, 20, 0);
            btnSalir.Size = new Size(220, 60);
            btnSalir.TabIndex = 7;
            btnSalir.Text = "Cerrar Sesión";
            btnSalir.TextAlign = ContentAlignment.MiddleLeft;
            btnSalir.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnAdmin
            // 
            btnAdmin.Dock = DockStyle.Top;
            btnAdmin.FlatAppearance.BorderSize = 0;
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.ForeColor = Color.Gainsboro;
            btnAdmin.IconChar = FontAwesome.Sharp.IconChar.UserShield;
            btnAdmin.IconColor = Color.Gainsboro;
            btnAdmin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAdmin.IconSize = 32;
            btnAdmin.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdmin.Location = new Point(0, 380);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Padding = new Padding(10, 0, 20, 0);
            btnAdmin.Size = new Size(220, 60);
            btnAdmin.TabIndex = 5;
            btnAdmin.Text = "Administración";
            btnAdmin.TextAlign = ContentAlignment.MiddleLeft;
            btnAdmin.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdmin.UseVisualStyleBackColor = true;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // btnEstadisticas
            // 
            btnEstadisticas.Dock = DockStyle.Top;
            btnEstadisticas.FlatAppearance.BorderSize = 0;
            btnEstadisticas.FlatStyle = FlatStyle.Flat;
            btnEstadisticas.ForeColor = Color.Gainsboro;
            btnEstadisticas.IconChar = FontAwesome.Sharp.IconChar.BarChart;
            btnEstadisticas.IconColor = Color.Gainsboro;
            btnEstadisticas.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnEstadisticas.IconSize = 32;
            btnEstadisticas.ImageAlign = ContentAlignment.MiddleLeft;
            btnEstadisticas.Location = new Point(0, 320);
            btnEstadisticas.Name = "btnEstadisticas";
            btnEstadisticas.Padding = new Padding(10, 0, 20, 0);
            btnEstadisticas.Size = new Size(220, 60);
            btnEstadisticas.TabIndex = 4;
            btnEstadisticas.Text = "Estadísticas";
            btnEstadisticas.TextAlign = ContentAlignment.MiddleLeft;
            btnEstadisticas.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEstadisticas.UseVisualStyleBackColor = true;
            btnEstadisticas.Click += btnEstadisticas_Click;
            // 
            // btnBoletas
            // 
            btnBoletas.Dock = DockStyle.Top;
            btnBoletas.FlatAppearance.BorderSize = 0;
            btnBoletas.FlatStyle = FlatStyle.Flat;
            btnBoletas.ForeColor = Color.Gainsboro;
            btnBoletas.IconChar = FontAwesome.Sharp.IconChar.FileInvoice;
            btnBoletas.IconColor = Color.Gainsboro;
            btnBoletas.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnBoletas.IconSize = 32;
            btnBoletas.ImageAlign = ContentAlignment.MiddleLeft;
            btnBoletas.Location = new Point(0, 260);
            btnBoletas.Name = "btnBoletas";
            btnBoletas.Padding = new Padding(10, 0, 20, 0);
            btnBoletas.Size = new Size(220, 60);
            btnBoletas.TabIndex = 3;
            btnBoletas.Text = "Lista Trimestral";
            btnBoletas.TextAlign = ContentAlignment.MiddleLeft;
            btnBoletas.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBoletas.UseVisualStyleBackColor = true;
            btnBoletas.Click += btnBoletas_Click;
            // 
            // btnCalificaciones
            // 
            btnCalificaciones.Dock = DockStyle.Top;
            btnCalificaciones.FlatAppearance.BorderSize = 0;
            btnCalificaciones.FlatStyle = FlatStyle.Flat;
            btnCalificaciones.ForeColor = Color.Gainsboro;
            btnCalificaciones.IconChar = FontAwesome.Sharp.IconChar.FileSignature;
            btnCalificaciones.IconColor = Color.Gainsboro;
            btnCalificaciones.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCalificaciones.IconSize = 32;
            btnCalificaciones.ImageAlign = ContentAlignment.MiddleLeft;
            btnCalificaciones.Location = new Point(0, 200);
            btnCalificaciones.Name = "btnCalificaciones";
            btnCalificaciones.Padding = new Padding(10, 0, 20, 0);
            btnCalificaciones.Size = new Size(220, 60);
            btnCalificaciones.TabIndex = 2;
            btnCalificaciones.Text = "Calificaciones";
            btnCalificaciones.TextAlign = ContentAlignment.MiddleLeft;
            btnCalificaciones.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCalificaciones.UseVisualStyleBackColor = true;
            btnCalificaciones.Click += btnCalificaciones_Click;
            // 
            // btnInscripcion
            // 
            btnInscripcion.Dock = DockStyle.Top;
            btnInscripcion.FlatAppearance.BorderSize = 0;
            btnInscripcion.FlatStyle = FlatStyle.Flat;
            btnInscripcion.ForeColor = Color.Gainsboro;
            btnInscripcion.IconChar = FontAwesome.Sharp.IconChar.UserGraduate;
            btnInscripcion.IconColor = Color.Gainsboro;
            btnInscripcion.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnInscripcion.IconSize = 32;
            btnInscripcion.ImageAlign = ContentAlignment.MiddleLeft;
            btnInscripcion.Location = new Point(0, 140);
            btnInscripcion.Name = "btnInscripcion";
            btnInscripcion.Padding = new Padding(10, 0, 20, 0);
            btnInscripcion.Size = new Size(220, 60);
            btnInscripcion.TabIndex = 1;
            btnInscripcion.Text = "Inscripción";
            btnInscripcion.TextAlign = ContentAlignment.MiddleLeft;
            btnInscripcion.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInscripcion.UseVisualStyleBackColor = true;
            btnInscripcion.Click += btnInscripcion_Click;
            // 
            // panelLogo
            // 
            panelLogo.Controls.Add(btnHome);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(220, 140);
            panelLogo.TabIndex = 0;
            // 
            // btnHome
            // 
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.Location = new Point(-33, -3);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(289, 155);
            btnHome.SizeMode = PictureBoxSizeMode.Zoom;
            btnHome.TabIndex = 0;
            btnHome.TabStop = false;
            btnHome.Click += btnHome_Click;
            // 
            // panelTitleBar
            // 
            panelTitleBar.BackColor = Color.FromArgb(26, 25, 62);
            panelTitleBar.Controls.Add(label1);
            panelTitleBar.Controls.Add(lblTitleChildForm);
            panelTitleBar.Controls.Add(iconCurrentChildForm);
            panelTitleBar.Dock = DockStyle.Top;
            panelTitleBar.Location = new Point(220, 0);
            panelTitleBar.Name = "panelTitleBar";
            panelTitleBar.Size = new Size(1062, 75);
            panelTitleBar.TabIndex = 1;
            // 
            // lblTitleChildForm
            // 
            lblTitleChildForm.AutoSize = true;
            lblTitleChildForm.ForeColor = Color.Gainsboro;
            lblTitleChildForm.Location = new Point(60, 30);
            lblTitleChildForm.Name = "lblTitleChildForm";
            lblTitleChildForm.Size = new Size(45, 20);
            lblTitleChildForm.TabIndex = 1;
            lblTitleChildForm.Text = "Inicio";
            // 
            // iconCurrentChildForm
            // 
            iconCurrentChildForm.BackColor = Color.FromArgb(26, 25, 62);
            iconCurrentChildForm.ForeColor = Color.MediumPurple;
            iconCurrentChildForm.IconChar = FontAwesome.Sharp.IconChar.House;
            iconCurrentChildForm.IconColor = Color.MediumPurple;
            iconCurrentChildForm.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconCurrentChildForm.IconSize = 40;
            iconCurrentChildForm.Location = new Point(15, 20);
            iconCurrentChildForm.Name = "iconCurrentChildForm";
            iconCurrentChildForm.Size = new Size(40, 40);
            iconCurrentChildForm.TabIndex = 0;
            iconCurrentChildForm.TabStop = false;
            // 
            // panelDesktop
            // 
            panelDesktop.BackColor = Color.FromArgb(34, 33, 74);
            panelDesktop.Dock = DockStyle.Fill;
            panelDesktop.Location = new Point(220, 75);
            panelDesktop.Name = "panelDesktop";
            panelDesktop.Size = new Size(1062, 578);
            panelDesktop.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.System;
            label1.Font = new Font("Segoe UI", 24F);
            label1.ForeColor = Color.Gainsboro;
            label1.Location = new Point(375, 9);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(0, 54);
            label1.TabIndex = 2;
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1282, 653);
            Controls.Add(panelDesktop);
            Controls.Add(panelTitleBar);
            Controls.Add(panelMenu);
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Gestión Escolar";
            Load += frmPrincipal_Load;
            panelMenu.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)btnHome).EndInit();
            panelTitleBar.ResumeLayout(false);
            panelTitleBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconCurrentChildForm).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelLogo;
        private FontAwesome.Sharp.IconButton btnInscripcion;
        private FontAwesome.Sharp.IconButton btnSalir;
        private FontAwesome.Sharp.IconButton btnAyuda;
        private FontAwesome.Sharp.IconButton btnAdmin;
        private FontAwesome.Sharp.IconButton btnEstadisticas;
        private FontAwesome.Sharp.IconButton btnBoletas;
        private FontAwesome.Sharp.IconButton btnCalificaciones;
        private System.Windows.Forms.PictureBox btnHome;
        private System.Windows.Forms.Panel panelTitleBar;
        private FontAwesome.Sharp.IconPictureBox iconCurrentChildForm;
        private System.Windows.Forms.Label lblTitleChildForm;
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnBitacora;
        private Label label1;
    }
}