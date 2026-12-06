namespace RefugiodelLector.Forms
{
 partial class frmBitacora
 {
  private System.ComponentModel.IContainer components=null; private System.Windows.Forms.Label lblTitulo; private System.Windows.Forms.GroupBox grpFiltros; private System.Windows.Forms.DateTimePicker dtpDesde; private System.Windows.Forms.DateTimePicker dtpHasta; private System.Windows.Forms.ComboBox cmbUsuario; private System.Windows.Forms.ComboBox cmbModulo; private System.Windows.Forms.ComboBox cmbAccion; private System.Windows.Forms.Button btnFiltrar; private System.Windows.Forms.Button btnLimpiar; private System.Windows.Forms.DataGridView dgvBitacora;
  protected override void Dispose(bool disposing){ if(disposing&&(components!=null))components.Dispose(); base.Dispose(disposing);} 
  private void InitializeComponent(){ this.lblTitulo=new System.Windows.Forms.Label(); this.grpFiltros=new System.Windows.Forms.GroupBox(); this.dtpDesde=new System.Windows.Forms.DateTimePicker(); this.dtpHasta=new System.Windows.Forms.DateTimePicker(); this.cmbUsuario=new System.Windows.Forms.ComboBox(); this.cmbModulo=new System.Windows.Forms.ComboBox(); this.cmbAccion=new System.Windows.Forms.ComboBox(); this.btnFiltrar=new System.Windows.Forms.Button(); this.btnLimpiar=new System.Windows.Forms.Button(); this.dgvBitacora=new System.Windows.Forms.DataGridView(); this.grpFiltros.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvBitacora)).BeginInit(); this.SuspendLayout();
  this.BackColor=System.Drawing.Color.FromArgb(247,244,239); this.ClientSize=new System.Drawing.Size(1060,650); this.Font=new System.Drawing.Font("Segoe UI",9F); this.Text="Bitácora"; this.lblTitulo.AutoSize=true; this.lblTitulo.Font=new System.Drawing.Font("Segoe UI",22F,System.Drawing.FontStyle.Bold); this.lblTitulo.Location=new System.Drawing.Point(30,22); this.lblTitulo.Text="Bitácora";
  this.grpFiltros.BackColor=System.Drawing.Color.White; this.grpFiltros.Location=new System.Drawing.Point(34,92); this.grpFiltros.Size=new System.Drawing.Size(989,102); this.grpFiltros.Text="Filtros";
  this.grpFiltros.Controls.Add(new System.Windows.Forms.Label(){Text="Desde",Location=new System.Drawing.Point(20,30),AutoSize=true}); this.dtpDesde.Location=new System.Drawing.Point(23,51); this.dtpDesde.Size=new System.Drawing.Size(200,23); this.grpFiltros.Controls.Add(this.dtpDesde);
  this.grpFiltros.Controls.Add(new System.Windows.Forms.Label(){Text="Hasta",Location=new System.Drawing.Point(243,30),AutoSize=true}); this.dtpHasta.Location=new System.Drawing.Point(246,51); this.dtpHasta.Size=new System.Drawing.Size(200,23); this.grpFiltros.Controls.Add(this.dtpHasta);
  this.grpFiltros.Controls.Add(new System.Windows.Forms.Label(){Text="Usuario",Location=new System.Drawing.Point(469,30),AutoSize=true}); this.cmbUsuario.Location=new System.Drawing.Point(472,51); this.cmbUsuario.Size=new System.Drawing.Size(145,23);  this.grpFiltros.Controls.Add(this.cmbUsuario);
  this.grpFiltros.Controls.Add(new System.Windows.Forms.Label(){Text="Módulo",Location=new System.Drawing.Point(636,30),AutoSize=true}); this.cmbModulo.Location=new System.Drawing.Point(639,51); this.cmbModulo.Size=new System.Drawing.Size(145,23);  this.grpFiltros.Controls.Add(this.cmbModulo);
  this.grpFiltros.Controls.Add(new System.Windows.Forms.Label(){Text="Acción",Location=new System.Drawing.Point(806,30),AutoSize=true}); this.cmbAccion.Location=new System.Drawing.Point(809,51); this.cmbAccion.Size=new System.Drawing.Size(145,23);  this.grpFiltros.Controls.Add(this.cmbAccion);
  this.btnFiltrar.BackColor=System.Drawing.Color.FromArgb(165,106,67); this.btnFiltrar.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnFiltrar.ForeColor=System.Drawing.Color.White; this.btnFiltrar.Location=new System.Drawing.Point(739,212); this.btnFiltrar.Size=new System.Drawing.Size(130,36); this.btnFiltrar.Text="Filtrar";
  this.btnLimpiar.BackColor=System.Drawing.Color.FromArgb(232,222,211); this.btnLimpiar.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnLimpiar.Location=new System.Drawing.Point(893,212); this.btnLimpiar.Size=new System.Drawing.Size(130,36); this.btnLimpiar.Text="Limpiar filtros";
  this.dgvBitacora.BackgroundColor=System.Drawing.Color.White; this.dgvBitacora.ColumnHeadersHeightSizeMode=System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize; this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha.Name = "Fecha";
            this.colFecha.HeaderText = "Fecha";
            this.colUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsuario.Name = "Usuario";
            this.colUsuario.HeaderText = "Usuario";
            this.colModulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModulo.Name = "Modulo";
            this.colModulo.HeaderText = "Módulo";
            this.colAccion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAccion.Name = "Accion";
            this.colAccion.HeaderText = "Acción";
            this.colDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescripcion.Name = "Descripcion";
            this.colDescripcion.HeaderText = "Descripción";
            System.Windows.Forms.DataGridViewCellStyle colFechaEstilo = new System.Windows.Forms.DataGridViewCellStyle();
            colFechaEstilo.Format = "dd/MM/yyyy HH:mm:ss";
            this.colFecha.DefaultCellStyle = colFechaEstilo;
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.ShowCheckBox = true;
            this.dtpHasta.ShowCheckBox = true;
            this.cmbUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModulo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dgvBitacora.ReadOnly = true;
            this.dgvBitacora.AllowUserToAddRows = false;
            this.dgvBitacora.AllowUserToDeleteRows = false;
            this.dgvBitacora.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBitacora.AutoGenerateColumns = false;
            this.colFecha.DataPropertyName = "Fecha";
            this.colFecha.Width = 150;
            this.colUsuario.DataPropertyName = "Usuario";
            this.colModulo.DataPropertyName = "Modulo";
            this.colAccion.DataPropertyName = "Accion";
            this.colDescripcion.DataPropertyName = "Descripcion";
            this.colDescripcion.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvBitacora.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colFecha, this.colUsuario, this.colModulo, this.colAccion, this.colDescripcion });
            this.dgvBitacora.Location=new System.Drawing.Point(34,266); this.dgvBitacora.Size=new System.Drawing.Size(989,313);     
  this.Controls.Add(this.lblTitulo); this.Controls.Add(this.grpFiltros); this.Controls.Add(this.btnFiltrar); this.Controls.Add(this.btnLimpiar); this.Controls.Add(this.dgvBitacora); this.grpFiltros.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvBitacora)).EndInit(); this.Load += frmBitacora_Load;
            this.btnFiltrar.Click += btnFiltrar_Click;
            this.btnLimpiar.Click += btnLimpiar_Click;
            this.ResumeLayout(false); this.PerformLayout(); }
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescripcion;
 }
}
