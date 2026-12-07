namespace RefugiodelLector.Forms
{
 partial class frmVentas
 {
        private System.Windows.Forms.TabPage tabReportes;
        private System.Windows.Forms.DataGridView dgvReporte;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReporteCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReporteProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReporteTipoProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportePrecioVenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReporteStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReporteCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReporteProveedor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReporteITBMS;
  private System.ComponentModel.IContainer components=null; private System.Windows.Forms.Label lblTitulo; private System.Windows.Forms.TabControl tabVentas; private System.Windows.Forms.TabPage tabNueva; private System.Windows.Forms.TabPage tabHistorial; private System.Windows.Forms.ComboBox cmbCliente; private System.Windows.Forms.ComboBox cmbProducto; private System.Windows.Forms.NumericUpDown nudCantidad; private System.Windows.Forms.NumericUpDown nudDescuento; private System.Windows.Forms.Button btnAgregar; private System.Windows.Forms.DataGridView dgvDetalle; private System.Windows.Forms.Label lblTotal; private System.Windows.Forms.Button btnRegistrar; private System.Windows.Forms.Button btnCancelar; private System.Windows.Forms.DataGridView dgvHistorial;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDetalleColProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDetalleColCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDetalleColPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDetalleColDescuento;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDetalleColSubtotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDetalleColImpuesto;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDetalleColTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvHistorialColNumeroFactura;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvHistorialColFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvHistorialColCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvHistorialColUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvHistorialColSubtotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvHistorialColImpuestoTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvHistorialColTotal;
  protected override void Dispose(bool disposing){ if(disposing&&(components!=null))components.Dispose(); base.Dispose(disposing);} 
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblDescuento;
  private void InitializeComponent(){            this.lblCliente = new System.Windows.Forms.Label();
            this.lblProducto = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.tabVentas = new System.Windows.Forms.TabControl();
            this.tabNueva = new System.Windows.Forms.TabPage();
            this.cmbCliente = new System.Windows.Forms.ComboBox();
            this.cmbProducto = new System.Windows.Forms.ComboBox();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.nudDescuento = new System.Windows.Forms.NumericUpDown();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            this.dgvDetalleColProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDetalleColCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDetalleColPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDetalleColDescuento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDetalleColSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDetalleColImpuesto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDetalleColTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.tabHistorial = new System.Windows.Forms.TabPage();
            this.dgvHistorial = new System.Windows.Forms.DataGridView();
            this.tabReportes = new System.Windows.Forms.TabPage();
            this.dgvReporte = new System.Windows.Forms.DataGridView();
            this.tabVentas.SuspendLayout();
            this.tabNueva.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDescuento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            this.tabHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).BeginInit();
            this.tabReportes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(30, 22);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(111, 41);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Ventas";
            // 
            // tabVentas
            // 
            this.tabVentas.Controls.Add(this.tabNueva);
            this.tabVentas.Controls.Add(this.tabHistorial);
            this.tabVentas.Controls.Add(this.tabReportes);
            this.tabVentas.Location = new System.Drawing.Point(34, 94);
            this.tabVentas.Name = "tabVentas";
            this.tabVentas.SelectedIndex = 0;
            this.tabVentas.Size = new System.Drawing.Size(989, 518);
            this.tabVentas.TabIndex = 1;
            this.tabVentas.SelectedIndexChanged += new System.EventHandler(this.tabVentas_SelectedIndexChanged);
            // 
            // tabNueva
            // 
            this.tabNueva.BackColor = System.Drawing.Color.White;
            this.tabNueva.Controls.Add(this.lblCliente);
            this.tabNueva.Controls.Add(this.lblProducto);
            this.tabNueva.Controls.Add(this.lblCantidad);
            this.tabNueva.Controls.Add(this.lblDescuento);
            this.tabNueva.Controls.Add(this.cmbCliente);
            this.tabNueva.Controls.Add(this.cmbProducto);
            this.tabNueva.Controls.Add(this.nudCantidad);
            this.tabNueva.Controls.Add(this.nudDescuento);
            this.tabNueva.Controls.Add(this.btnAgregar);
            this.tabNueva.Controls.Add(this.dgvDetalle);
            this.tabNueva.Controls.Add(this.lblTotal);
            this.tabNueva.Controls.Add(this.btnCancelar);
            this.tabNueva.Controls.Add(this.btnRegistrar);
            this.tabNueva.Location = new System.Drawing.Point(4, 24);
            this.tabNueva.Name = "tabNueva";
            this.tabNueva.Size = new System.Drawing.Size(981, 490);
            this.tabNueva.TabIndex = 0;
            this.tabNueva.Text = "Nueva venta";
            // 
            // cmbCliente
            // 
            this.cmbCliente.DisplayMember = "Nombre";
            this.cmbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCliente.Location = new System.Drawing.Point(26, 43);
            this.cmbCliente.Name = "cmbCliente";
            this.cmbCliente.Size = new System.Drawing.Size(300, 23);
            this.cmbCliente.TabIndex = 1;
            this.cmbCliente.ValueMember = "IdCliente";
            // 
            // cmbProducto
            // 
            this.cmbProducto.DisplayMember = "Producto";
            this.cmbProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProducto.Location = new System.Drawing.Point(26, 104);
            this.cmbProducto.Name = "cmbProducto";
            this.cmbProducto.Size = new System.Drawing.Size(300, 23);
            this.cmbProducto.TabIndex = 3;
            this.cmbProducto.ValueMember = "IdProducto";
            // 
            // nudCantidad
            // 
            this.nudCantidad.Location = new System.Drawing.Point(352, 43);
            this.nudCantidad.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.nudCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(120, 23);
            this.nudCantidad.TabIndex = 5;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudDescuento
            // 
            this.nudDescuento.DecimalPlaces = 2;
            this.nudDescuento.Location = new System.Drawing.Point(352, 104);
            this.nudDescuento.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudDescuento.Name = "nudDescuento";
            this.nudDescuento.Size = new System.Drawing.Size(120, 23);
            this.nudDescuento.TabIndex = 7;
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(106)))), ((int)(((byte)(67)))));
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.ForeColor = System.Drawing.Color.White;
            this.btnAgregar.Location = new System.Drawing.Point(511, 81);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(180, 46);
            this.btnAgregar.TabIndex = 8;
            this.btnAgregar.Text = "Agregar producto";
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // dgvDetalle
            // 
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.AllowUserToDeleteRows = false;
            this.dgvDetalle.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalle.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvDetalleColProducto,
            this.dgvDetalleColCantidad,
            this.dgvDetalleColPrecio,
            this.dgvDetalleColDescuento,
            this.dgvDetalleColSubtotal,
            this.dgvDetalleColImpuesto,
            this.dgvDetalleColTotal});
            this.dgvDetalle.Location = new System.Drawing.Point(26, 156);
            this.dgvDetalle.MultiSelect = false;
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalle.Size = new System.Drawing.Size(924, 243);
            this.dgvDetalle.TabIndex = 9;
            // 
            // dgvDetalleColProducto
            // 
            this.dgvDetalleColProducto.HeaderText = "Producto";
            this.dgvDetalleColProducto.Name = "dgvDetalleColProducto";
            this.dgvDetalleColProducto.ReadOnly = true;
            this.dgvDetalleColProducto.Width = 290;
            // 
            // dgvDetalleColCantidad
            // 
            this.dgvDetalleColCantidad.HeaderText = "Cantidad";
            this.dgvDetalleColCantidad.Name = "dgvDetalleColCantidad";
            this.dgvDetalleColCantidad.ReadOnly = true;
            this.dgvDetalleColCantidad.Width = 75;
            // 
            // dgvDetalleColPrecio
            // 
            this.dgvDetalleColPrecio.HeaderText = "Precio";
            this.dgvDetalleColPrecio.Name = "dgvDetalleColPrecio";
            this.dgvDetalleColPrecio.ReadOnly = true;
            this.dgvDetalleColPrecio.Width = 90;
            // 
            // dgvDetalleColDescuento
            // 
            this.dgvDetalleColDescuento.HeaderText = "Descuento";
            this.dgvDetalleColDescuento.Name = "dgvDetalleColDescuento";
            this.dgvDetalleColDescuento.ReadOnly = true;
            this.dgvDetalleColDescuento.Width = 95;
            // 
            // dgvDetalleColSubtotal
            // 
            this.dgvDetalleColSubtotal.HeaderText = "Subtotal";
            this.dgvDetalleColSubtotal.Name = "dgvDetalleColSubtotal";
            this.dgvDetalleColSubtotal.ReadOnly = true;
            // 
            // dgvDetalleColImpuesto
            // 
            this.dgvDetalleColImpuesto.HeaderText = "ITBMS";
            this.dgvDetalleColImpuesto.Name = "dgvDetalleColImpuesto";
            this.dgvDetalleColImpuesto.ReadOnly = true;
            this.dgvDetalleColImpuesto.Width = 90;
            // 
            // dgvDetalleColTotal
            // 
            this.dgvDetalleColTotal.HeaderText = "Total";
            this.dgvDetalleColTotal.Name = "dgvDetalleColTotal";
            this.dgvDetalleColTotal.ReadOnly = true;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(26, 414);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(924, 34);
            this.lblTotal.TabIndex = 10;
            this.lblTotal.Text = "Subtotal: $0.00   ITBMS: $0.00   Total: $0.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(222)))), ((int)(((byte)(211)))));
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Location = new System.Drawing.Point(651, 448);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(138, 35);
            this.btnCancelar.TabIndex = 11;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(106)))), ((int)(((byte)(67)))));
            this.btnRegistrar.Enabled = false;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(812, 448);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(138, 35);
            this.btnRegistrar.TabIndex = 12;
            this.btnRegistrar.Text = "Registrar venta";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // tabHistorial
            // 
            this.tabHistorial.BackColor = System.Drawing.Color.White;
            this.tabHistorial.Controls.Add(this.dgvHistorial);
            this.tabHistorial.Location = new System.Drawing.Point(4, 24);
            this.tabHistorial.Name = "tabHistorial";
            this.tabHistorial.Size = new System.Drawing.Size(981, 490);
            this.tabHistorial.TabIndex = 1;
            this.tabHistorial.Text = "Historial";
            // 
            // dgvHistorial
            // 
            this.dgvHistorial.AllowUserToAddRows = false;
            this.dgvHistorial.AllowUserToDeleteRows = false;
            this.dgvHistorial.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistorial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistorial.Location = new System.Drawing.Point(0, 0);
            this.dgvHistorial.MultiSelect = false;
            this.dgvHistorial.Name = "dgvHistorial";
            this.dgvHistorial.ReadOnly = true;
            this.dgvHistorial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistorial.Size = new System.Drawing.Size(981, 490);
            this.dgvHistorial.TabIndex = 0;
            // 
            // tabReportes
            // 
            this.tabReportes.BackColor = System.Drawing.Color.White;
            this.tabReportes.Controls.Add(this.dgvReporte);
            this.tabReportes.Location = new System.Drawing.Point(4, 24);
            this.tabReportes.Name = "tabReportes";
            this.tabReportes.Size = new System.Drawing.Size(981, 490);
            this.tabReportes.TabIndex = 2;
            this.tabReportes.Text = "Reportes";
            // 
            // dgvReporte
            // 
            this.dgvReporte.AllowUserToAddRows = false;
            this.dgvReporte.AllowUserToDeleteRows = false;
            this.dgvReporte.BackgroundColor = System.Drawing.Color.White;
            this.dgvReporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReporte.Location = new System.Drawing.Point(0, 0);
            this.dgvReporte.Name = "dgvReporte";
            this.dgvReporte.ReadOnly = true;
            this.dgvReporte.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReporte.Size = new System.Drawing.Size(981, 490);
            this.dgvReporte.TabIndex = 0;
            // 
            // frmVentas
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(1060, 650);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.tabVentas);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmVentas";
            this.Text = "Ventas";
            this.Load += new System.EventHandler(this.frmVentas_Load);
            this.tabVentas.ResumeLayout(false);
            // lblCliente
            this.lblCliente.AutoSize = true;
            this.lblCliente.ForeColor = System.Drawing.Color.Black;
            this.lblCliente.Location = new System.Drawing.Point(26, 20);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.TabStop = false;
            this.lblCliente.Text = "Cliente";
            // lblProducto
            this.lblProducto.AutoSize = true;
            this.lblProducto.ForeColor = System.Drawing.Color.Black;
            this.lblProducto.Location = new System.Drawing.Point(26, 81);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.TabStop = false;
            this.lblProducto.Text = "Producto";
            // lblCantidad
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.ForeColor = System.Drawing.Color.Black;
            this.lblCantidad.Location = new System.Drawing.Point(352, 20);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.TabStop = false;
            this.lblCantidad.Text = "Cantidad";
            // lblDescuento
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.ForeColor = System.Drawing.Color.Black;
            this.lblDescuento.Location = new System.Drawing.Point(352, 81);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.TabStop = false;
            this.lblDescuento.Text = "Descuento ($)";
            this.tabNueva.ResumeLayout(false);
            this.tabNueva.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDescuento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            this.tabHistorial.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).EndInit();
            this.tabReportes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

}
 }
}
