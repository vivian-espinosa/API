namespace RefugiodelLector.Forms
{
 partial class frmUsuarios
 {
  private System.ComponentModel.IContainer components=null; private System.Windows.Forms.Label lblTitulo; private System.Windows.Forms.GroupBox grpDatos; private System.Windows.Forms.TextBox txtNombre; private System.Windows.Forms.TextBox txtUsuario; private System.Windows.Forms.TextBox txtContrasena; private System.Windows.Forms.ComboBox cmbRol; private System.Windows.Forms.CheckBox chkActivo; private System.Windows.Forms.Button btnGuardar; private System.Windows.Forms.Button btnEditar; private System.Windows.Forms.Button btnDesactivar; private System.Windows.Forms.Button btnLimpiar; private System.Windows.Forms.DataGridView dgvUsuarios; private System.Windows.Forms.Button btnReporte;
  protected override void Dispose(bool disposing){ if(disposing&&(components!=null))components.Dispose(); base.Dispose(disposing);} 
  private void InitializeComponent(){ this.btnReporte=new System.Windows.Forms.Button(); this.lblTitulo=new System.Windows.Forms.Label(); this.grpDatos=new System.Windows.Forms.GroupBox(); this.txtNombre=new System.Windows.Forms.TextBox(); this.txtUsuario=new System.Windows.Forms.TextBox(); this.txtContrasena=new System.Windows.Forms.TextBox(); this.cmbRol=new System.Windows.Forms.ComboBox(); this.chkActivo=new System.Windows.Forms.CheckBox(); this.btnGuardar=new System.Windows.Forms.Button(); this.btnEditar=new System.Windows.Forms.Button(); this.btnDesactivar=new System.Windows.Forms.Button(); this.btnLimpiar=new System.Windows.Forms.Button(); this.dgvUsuarios=new System.Windows.Forms.DataGridView(); this.grpDatos.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit(); this.SuspendLayout();
  this.BackColor=System.Drawing.Color.FromArgb(247,244,239); this.ClientSize=new System.Drawing.Size(1060,650); this.Font=new System.Drawing.Font("Segoe UI",9F); this.Text="Usuarios"; this.lblTitulo.AutoSize=true; this.lblTitulo.Font=new System.Drawing.Font("Segoe UI",22F,System.Drawing.FontStyle.Bold); this.lblTitulo.Location=new System.Drawing.Point(30,22); this.lblTitulo.Text="Usuarios";
  this.grpDatos.BackColor=System.Drawing.Color.White; this.grpDatos.Location=new System.Drawing.Point(34,102); this.grpDatos.Size=new System.Drawing.Size(350,430); this.grpDatos.Text="Datos del usuario";
  this.grpDatos.Controls.Add(new System.Windows.Forms.Label(){Text="Nombre completo",Location=new System.Drawing.Point(24,35),AutoSize=true}); this.txtNombre.Location=new System.Drawing.Point(27,56); this.txtNombre.Size=new System.Drawing.Size(295,23); this.grpDatos.Controls.Add(this.txtNombre);
  this.grpDatos.Controls.Add(new System.Windows.Forms.Label(){Text="Nombre de usuario",Location=new System.Drawing.Point(24,93),AutoSize=true}); this.txtUsuario.Location=new System.Drawing.Point(27,114); this.txtUsuario.Size=new System.Drawing.Size(295,23); this.grpDatos.Controls.Add(this.txtUsuario);
  this.grpDatos.Controls.Add(new System.Windows.Forms.Label(){Text="Contraseña",Location=new System.Drawing.Point(24,151),AutoSize=true}); this.txtContrasena.Location=new System.Drawing.Point(27,172); this.txtContrasena.Size=new System.Drawing.Size(295,23); this.grpDatos.Controls.Add(this.txtContrasena);
  this.grpDatos.Controls.Add(new System.Windows.Forms.Label(){Text="Rol",Location=new System.Drawing.Point(24,209),AutoSize=true}); this.cmbRol.Location=new System.Drawing.Point(27,230); this.cmbRol.Size=new System.Drawing.Size(295,23); this.cmbRol.Items.AddRange(new object[]{"Administrador","Vendedor"}); this.grpDatos.Controls.Add(this.cmbRol);
  this.chkActivo.AutoSize=true; this.chkActivo.Checked=true; this.chkActivo.Location=new System.Drawing.Point(27,272); this.chkActivo.Text="Usuario activo"; this.grpDatos.Controls.Add(this.chkActivo);
  this.btnGuardar.BackColor=System.Drawing.Color.FromArgb(165,106,67); this.btnGuardar.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnGuardar.ForeColor=System.Drawing.Color.White; this.btnGuardar.Location=new System.Drawing.Point(27,307); this.btnGuardar.Size=new System.Drawing.Size(136,37); this.btnGuardar.Text="Guardar"; this.grpDatos.Controls.Add(this.btnGuardar);
  this.btnEditar.BackColor=System.Drawing.Color.FromArgb(232,222,211); this.btnEditar.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnEditar.Location=new System.Drawing.Point(186,307); this.btnEditar.Size=new System.Drawing.Size(136,37); this.btnEditar.Text="Editar"; this.grpDatos.Controls.Add(this.btnEditar);
  this.btnDesactivar.BackColor=System.Drawing.Color.FromArgb(185,74,72); this.btnDesactivar.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnDesactivar.ForeColor=System.Drawing.Color.White; this.btnDesactivar.Location=new System.Drawing.Point(27,363); this.btnDesactivar.Size=new System.Drawing.Size(136,37); this.btnDesactivar.Text="Desactivar"; this.grpDatos.Controls.Add(this.btnDesactivar);
  this.btnLimpiar.BackColor=System.Drawing.Color.FromArgb(232,222,211); this.btnLimpiar.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnLimpiar.Location=new System.Drawing.Point(186,363); this.btnLimpiar.Size=new System.Drawing.Size(136,37); this.btnLimpiar.Text="Limpiar"; this.grpDatos.Controls.Add(this.btnLimpiar);
  this.dgvUsuarios.BackgroundColor=System.Drawing.Color.White; this.dgvUsuarios.ColumnHeadersHeightSizeMode=System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize; this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colId.Name = "Id";
            this.colId.HeaderText = "ID";
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre.Name = "Nombre";
            this.colNombre.HeaderText = "Nombre";
            this.colUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsuario.Name = "Usuario";
            this.colUsuario.HeaderText = "Usuario";
            this.colRol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRol.Name = "Rol";
            this.colRol.HeaderText = "Rol";
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado.Name = "Estado";
            this.colEstado.HeaderText = "Estado";
            this.txtNombre.MaxLength = 100;
            this.txtUsuario.MaxLength = 50;
            this.txtContrasena.MaxLength = 128;
            this.txtContrasena.UseSystemPasswordChar = true;
            this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dgvUsuarios.ReadOnly = true;
            this.dgvUsuarios.AllowUserToAddRows = false;
            this.dgvUsuarios.AllowUserToDeleteRows = false;
            this.dgvUsuarios.MultiSelect = false;
            this.dgvUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsuarios.AutoGenerateColumns = false;
            this.colId.DataPropertyName = "IdUsuario";
            this.colNombre.DataPropertyName = "NombreCompleto";
            this.colUsuario.DataPropertyName = "NombreUsuario";
            this.colRol.DataPropertyName = "Rol";
            this.colEstado.DataPropertyName = "Estado";
            this.dgvUsuarios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colId, this.colNombre, this.colUsuario, this.colRol, this.colEstado });
            this.dgvUsuarios.Location=new System.Drawing.Point(404,102); this.dgvUsuarios.Size=new System.Drawing.Size(619,430);     
  this.btnReporte.Text="Exportar usuarios por rol"; this.btnReporte.Location=new System.Drawing.Point(404,57); this.btnReporte.Size=new System.Drawing.Size(210,34); this.btnReporte.BackColor=System.Drawing.Color.FromArgb(165,106,67); this.btnReporte.ForeColor=System.Drawing.Color.White; this.btnReporte.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.Controls.Add(this.btnReporte); this.Controls.Add(this.lblTitulo); this.Controls.Add(this.grpDatos); this.Controls.Add(this.dgvUsuarios); this.grpDatos.ResumeLayout(false); this.grpDatos.PerformLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit(); this.Load += frmUsuarios_Load;
            this.btnGuardar.Click += btnGuardar_Click;
            this.btnEditar.Click += btnEditar_Click;
            this.btnDesactivar.Click += btnDesactivar_Click;
            this.btnLimpiar.Click += btnLimpiar_Click;
            this.dgvUsuarios.CellClick += dgvUsuarios_CellClick;
            this.ResumeLayout(false); this.PerformLayout(); }
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRol;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
 }
}
