namespace RefugiodelLector.Forms
{
    partial class frmReposicion
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpFiltros;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.ComboBox cmbProveedor;
        private System.Windows.Forms.Label lblUmbral;
        private System.Windows.Forms.NumericUpDown numUmbral;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.DataGridView dgvReposicion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProveedor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccion;

        protected override void Dispose(bool disposing){ if(disposing && (components!=null)) components.Dispose(); base.Dispose(disposing);}        
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpFiltros = new System.Windows.Forms.GroupBox();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.cmbProveedor = new System.Windows.Forms.ComboBox();
            this.lblUmbral = new System.Windows.Forms.Label();
            this.numUmbral = new System.Windows.Forms.NumericUpDown();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.lblResumen = new System.Windows.Forms.Label();
            this.dgvReposicion = new System.Windows.Forms.DataGridView();
            this.colProveedor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAccion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUmbral)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReposicion)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.lblTitulo.Location = new System.Drawing.Point(30, 22);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(374, 41);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Reposición de inventario";
            // 
            // grpFiltros
            // 
            this.grpFiltros.BackColor = System.Drawing.Color.White;
            this.grpFiltros.Controls.Add(this.lblProveedor);
            this.grpFiltros.Controls.Add(this.cmbProveedor);
            this.grpFiltros.Controls.Add(this.lblUmbral);
            this.grpFiltros.Controls.Add(this.numUmbral);
            this.grpFiltros.Controls.Add(this.btnActualizar);
            this.grpFiltros.Controls.Add(this.btnExportar);
            this.grpFiltros.Location = new System.Drawing.Point(33, 80);
            this.grpFiltros.Name = "grpFiltros";
            this.grpFiltros.Size = new System.Drawing.Size(341, 240);
            this.grpFiltros.TabIndex = 1;
            this.grpFiltros.TabStop = false;
            this.grpFiltros.Text = "Filtros y acciones";
            // 
            // lblProveedor
            // 
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Location = new System.Drawing.Point(21, 36);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Size = new System.Drawing.Size(66, 15);
            this.lblProveedor.TabIndex = 0;
            this.lblProveedor.Text = "Proveedor";
            // 
            // cmbProveedor
            // 
            this.cmbProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProveedor.Location = new System.Drawing.Point(21, 57);
            this.cmbProveedor.Name = "cmbProveedor";
            this.cmbProveedor.Size = new System.Drawing.Size(286, 23);
            this.cmbProveedor.TabIndex = 1;
            this.cmbProveedor.SelectedIndexChanged += new System.EventHandler(this.cmbProveedor_SelectedIndexChanged);
            // 
            // lblUmbral
            // 
            this.lblUmbral.AutoSize = true;
            this.lblUmbral.Location = new System.Drawing.Point(21, 97);
            this.lblUmbral.Name = "lblUmbral";
            this.lblUmbral.Size = new System.Drawing.Size(170, 15);
            this.lblUmbral.TabIndex = 2;
            this.lblUmbral.Text = "Stock mínimo para reponer";
            // 
            // numUmbral
            // 
            this.numUmbral.Location = new System.Drawing.Point(21, 118);
            this.numUmbral.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numUmbral.Name = "numUmbral";
            this.numUmbral.Size = new System.Drawing.Size(100, 23);
            this.numUmbral.TabIndex = 3;
            this.numUmbral.Value = new decimal(new int[] { 5, 0, 0, 0 });
            this.numUmbral.ValueChanged += new System.EventHandler(this.numUmbral_ValueChanged);
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(106)))), ((int)(((byte)(67)))));
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Location = new System.Drawing.Point(21, 166);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(131, 37);
            this.btnActualizar.TabIndex = 4;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(222)))), ((int)(((byte)(211)))));
            this.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportar.Location = new System.Drawing.Point(176, 166);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(131, 37);
            this.btnExportar.TabIndex = 5;
            this.btnExportar.Text = "Exportar CSV";
            this.btnExportar.UseVisualStyleBackColor = false;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // lblResumen
            // 
            this.lblResumen.Location = new System.Drawing.Point(33, 336);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(341, 90);
            this.lblResumen.TabIndex = 2;
            this.lblResumen.Text = "Consultando el inventario...";
            // 
            // dgvReposicion
            // 
            this.dgvReposicion.AllowUserToAddRows = false;
            this.dgvReposicion.AllowUserToDeleteRows = false;
            this.dgvReposicion.BackgroundColor = System.Drawing.Color.White;
            this.dgvReposicion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReposicion.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProveedor,
            this.colCodigo,
            this.colNombre,
            this.colCategoria,
            this.colStock,
            this.colAccion});
            this.dgvReposicion.Location = new System.Drawing.Point(397, 80);
            this.dgvReposicion.MultiSelect = false;
            this.dgvReposicion.Name = "dgvReposicion";
            this.dgvReposicion.ReadOnly = true;
            this.dgvReposicion.RowHeadersWidth = 51;
            this.dgvReposicion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReposicion.Size = new System.Drawing.Size(619, 510);
            this.dgvReposicion.TabIndex = 3;
            this.dgvReposicion.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvReposicion_CellFormatting);
            // 
            // colProveedor
            // 
            this.colProveedor.DataPropertyName = "Proveedor";
            this.colProveedor.HeaderText = "Proveedor";
            this.colProveedor.Name = "colProveedor";
            this.colProveedor.Width = 140;
            // 
            // colCodigo
            // 
            this.colCodigo.DataPropertyName = "Codigo";
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.Width = 80;
            // 
            // colNombre
            // 
            this.colNombre.DataPropertyName = "Nombre";
            this.colNombre.HeaderText = "Producto";
            this.colNombre.Name = "colNombre";
            this.colNombre.Width = 140;
            // 
            // colCategoria
            // 
            this.colCategoria.DataPropertyName = "Categoria";
            this.colCategoria.HeaderText = "Categoría";
            this.colCategoria.Name = "colCategoria";
            this.colCategoria.Width = 100;
            // 
            // colStock
            // 
            this.colStock.DataPropertyName = "Stock";
            this.colStock.HeaderText = "Stock";
            this.colStock.Name = "colStock";
            this.colStock.Width = 55;
            // 
            // colAccion
            // 
            this.colAccion.DataPropertyName = "Accion";
            this.colAccion.HeaderText = "Acción";
            this.colAccion.Name = "colAccion";
            this.colAccion.Width = 90;
            // 
            // frmReposicion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(1060, 650);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.grpFiltros);
            this.Controls.Add(this.lblResumen);
            this.Controls.Add(this.dgvReposicion);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmReposicion";
            this.Text = "Reposición";
            this.Load += new System.EventHandler(this.frmReposicion_Load);
            this.grpFiltros.ResumeLayout(false);
            this.grpFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUmbral)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReposicion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
