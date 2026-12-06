namespace RefugiodelLector.Forms
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlIzquierdo;
        private System.Windows.Forms.Panel pnlDerecho;
        private System.Windows.Forms.Label lblIniciales;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblSubMarca;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblContrasena;
        private System.Windows.Forms.TextBox txtContrasena;
        private System.Windows.Forms.CheckBox chkMostrarContrasena;
        private System.Windows.Forms.Button btnIniciarSesion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlIzquierdo = new System.Windows.Forms.Panel();
            this.lblSubMarca = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblIniciales = new System.Windows.Forms.Label();
            this.pnlDerecho = new System.Windows.Forms.Panel();
            this.btnIniciarSesion = new System.Windows.Forms.Button();
            this.chkMostrarContrasena = new System.Windows.Forms.CheckBox();
            this.txtContrasena = new System.Windows.Forms.TextBox();
            this.lblContrasena = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlIzquierdo.SuspendLayout();
            this.pnlDerecho.SuspendLayout();
            this.SuspendLayout();
            this.pnlIzquierdo.BackColor = System.Drawing.Color.FromArgb(47, 62, 52);
            this.pnlIzquierdo.Controls.Add(this.lblSubMarca);
            this.pnlIzquierdo.Controls.Add(this.lblMarca);
            this.pnlIzquierdo.Controls.Add(this.lblIniciales);
            this.pnlIzquierdo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlIzquierdo.Location = new System.Drawing.Point(0, 0);
            this.pnlIzquierdo.Name = "pnlIzquierdo";
            this.pnlIzquierdo.Size = new System.Drawing.Size(380, 620);
            this.pnlIzquierdo.TabIndex = 0;
            this.lblSubMarca.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubMarca.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSubMarca.Location = new System.Drawing.Point(64, 352);
            this.lblSubMarca.Name = "lblSubMarca";
            this.lblSubMarca.Size = new System.Drawing.Size(249, 47);
            this.lblSubMarca.TabIndex = 2;
            this.lblSubMarca.Text = "Sistema de administración\r\nLibrería y papelería";
            this.lblMarca.Font = new System.Drawing.Font("Georgia", 24F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.White;
            this.lblMarca.Location = new System.Drawing.Point(59, 266);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(270, 71);
            this.lblMarca.TabIndex = 1;
            this.lblMarca.Text = "Refugio del\r\nLector";
            this.lblIniciales.BackColor = System.Drawing.Color.FromArgb(165, 106, 67);
            this.lblIniciales.Font = new System.Drawing.Font("Georgia", 26F, System.Drawing.FontStyle.Bold);
            this.lblIniciales.ForeColor = System.Drawing.Color.White;
            this.lblIniciales.Location = new System.Drawing.Point(64, 172);
            this.lblIniciales.Name = "lblIniciales";
            this.lblIniciales.Size = new System.Drawing.Size(86, 82);
            this.lblIniciales.TabIndex = 0;
            this.lblIniciales.Text = "RL";
            this.lblIniciales.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlDerecho.BackColor = System.Drawing.Color.FromArgb(247, 244, 239);
            this.pnlDerecho.Controls.Add(this.btnIniciarSesion);
            this.pnlDerecho.Controls.Add(this.chkMostrarContrasena);
            this.pnlDerecho.Controls.Add(this.txtContrasena);
            this.pnlDerecho.Controls.Add(this.lblContrasena);
            this.pnlDerecho.Controls.Add(this.txtUsuario);
            this.pnlDerecho.Controls.Add(this.lblUsuario);
            this.pnlDerecho.Controls.Add(this.lblTitulo);
            this.pnlDerecho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDerecho.Location = new System.Drawing.Point(380, 0);
            this.pnlDerecho.Name = "pnlDerecho";
            this.pnlDerecho.Size = new System.Drawing.Size(540, 620);
            this.pnlDerecho.TabIndex = 1;
            this.btnIniciarSesion.BackColor = System.Drawing.Color.FromArgb(165, 106, 67);
            this.btnIniciarSesion.FlatAppearance.BorderSize = 0;
            this.btnIniciarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciarSesion.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnIniciarSesion.ForeColor = System.Drawing.Color.White;
            this.btnIniciarSesion.Location = new System.Drawing.Point(77, 425);
            this.btnIniciarSesion.Name = "btnIniciarSesion";
            this.btnIniciarSesion.Size = new System.Drawing.Size(381, 41);
            this.btnIniciarSesion.TabIndex = 6;
            this.btnIniciarSesion.Text = "INICIAR SESIÓN";
            this.btnIniciarSesion.UseVisualStyleBackColor = false;
            this.btnIniciarSesion.Click += new System.EventHandler(this.btnIniciarSesion_Click);
            this.chkMostrarContrasena.AutoSize = true;
            this.chkMostrarContrasena.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkMostrarContrasena.Location = new System.Drawing.Point(77, 390);
            this.chkMostrarContrasena.Name = "chkMostrarContrasena";
            this.chkMostrarContrasena.Size = new System.Drawing.Size(139, 19);
            this.chkMostrarContrasena.TabIndex = 5;
            this.chkMostrarContrasena.Text = "Mostrar contraseña";
            this.chkMostrarContrasena.UseVisualStyleBackColor = true;
            this.chkMostrarContrasena.CheckedChanged += new System.EventHandler(this.chkMostrarContrasena_CheckedChanged);
            this.txtContrasena.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtContrasena.Location = new System.Drawing.Point(77, 347);
            this.txtContrasena.Name = "txtContrasena";
            this.txtContrasena.Size = new System.Drawing.Size(381, 27);
            this.txtContrasena.TabIndex = 4;
            this.txtContrasena.UseSystemPasswordChar = true;
            this.lblContrasena.AutoSize = true;
            this.lblContrasena.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblContrasena.Location = new System.Drawing.Point(74, 321);
            this.lblContrasena.Name = "lblContrasena";
            this.lblContrasena.Size = new System.Drawing.Size(78, 17);
            this.lblContrasena.TabIndex = 3;
            this.lblContrasena.Text = "Contraseña";
            this.txtUsuario.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUsuario.Location = new System.Drawing.Point(77, 259);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(381, 27);
            this.txtUsuario.TabIndex = 2;
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblUsuario.Location = new System.Drawing.Point(74, 233);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(54, 17);
            this.lblUsuario.TabIndex = 1;
            this.lblUsuario.Text = "Usuario";
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(43, 43, 43);
            this.lblTitulo.Location = new System.Drawing.Point(69, 145);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(242, 45);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Iniciar sesión";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 620);
            this.Controls.Add(this.pnlDerecho);
            this.Controls.Add(this.pnlIzquierdo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Refugio del Lector - Login";
            this.pnlIzquierdo.ResumeLayout(false);
            this.pnlDerecho.ResumeLayout(false);
            this.pnlDerecho.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
