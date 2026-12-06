using System.Windows.Forms;
using System;
using System.Data.SqlClient;

namespace RefugiodelLector.Forms
{
    public partial class frmCategorias : Form
    {
        private CategoriaBD categoriaBD = new CategoriaBD();
        private int idCategoria = 0;

        public frmCategorias()
        {
            InitializeComponent();
            LimpiarCampos();
        }

        // Se cargan los datos al abrir la pantalla.
        private void frmCategorias_Load(object sender, EventArgs e)
        {
            CargarCategorias();
        }

        // Se cargan los datos en la pantalla.
        private void CargarCategorias()
        {
            try
            {
                dgvCategorias.DataSource = categoriaBD.Listar(txtBuscar.Text.Trim());
                LimpiarCampos();
            }
            catch (SqlException ex)
            {
                MostrarError(ex);
            }
        }

        // Se limpian los campos y se restablecen los botones.
        private void LimpiarCampos()
        {
            idCategoria = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            dgvCategorias.ClearSelection();
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        // Se pasan los datos de los campos al objeto.
        private Categoria LeerFormulario()
        {
            Categoria c = new Categoria();
            c.IdCategoria = idCategoria;
            c.Nombre = txtNombre.Text.Trim();
            c.Descripcion = txtDescripcion.Text.Trim();
            return c;
        }

        // Se validan los campos antes de guardar.
        private bool ValidarCampos()
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Escriba el nombre de la categoría.");
                txtNombre.Focus();
                return false;
            }
            if (txtNombre.Text.Trim().Length > 50 || txtDescripcion.Text.Trim().Length > 200)
            {
                MessageBox.Show("El nombre admite 50 caracteres y la descripción 200.");
                return false;
            }
            return true;
        }

        // Se validan los datos y se llama al método para guardar.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            try
            {
                if (categoriaBD.Insertar(LeerFormulario()))
                {
                    MessageBox.Show("Categoría guardada.");
                    CargarCategorias();
                }
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se carga el registro seleccionado para editarlo.
        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Se ignora el clic en el encabezado de la tabla.
            DataGridViewRow fila = dgvCategorias.Rows[e.RowIndex];
            idCategoria = Convert.ToInt32(fila.Cells[dataGridViewTextBoxColumn1.Index].Value); // Se guarda el ID de la fila seleccionada.
            txtNombre.Text = Convert.ToString(fila.Cells[dataGridViewTextBoxColumn2.Index].Value);
            txtDescripcion.Text = Convert.ToString(fila.Cells[dataGridViewTextBoxColumn3.Index].Value);
            btnGuardar.Enabled = false;
            btnEditar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        // Se guardan los cambios del registro seleccionado.
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idCategoria == 0 || !ValidarCampos()) return;
            try
            {
                if (categoriaBD.Actualizar(LeerFormulario()))
                {
                    MessageBox.Show("Categoría actualizada.");
                    CargarCategorias();
                }
                else MessageBox.Show("La categoría ya no existe. Actualice el listado.");
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se pide confirmación antes de eliminar.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idCategoria == 0) return;
            DialogResult respuesta = MessageBox.Show("¿Eliminar la categoría seleccionada?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;
            try
            {
                if (categoriaBD.Eliminar(idCategoria))
                {
                    MessageBox.Show("Categoría eliminada.");
                    CargarCategorias();
                }
                else MessageBox.Show("La categoría ya no existe. Actualice el listado.");
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se limpian los campos o filtros.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }

        // Se actualiza la búsqueda al escribir.
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarCategorias();
        }

        // Se muestra el mensaje del error de la base de datos.
        private void MostrarError(SqlException ex)
        {
            if (ex.Number == 2601 || ex.Number == 2627)
                MessageBox.Show("Ya existe una categoría con ese nombre.");
            else if (ex.Number == 547)
                MessageBox.Show("No puede eliminar esta categoría porque tiene productos asociados.");
            else
                MessageBox.Show("No se pudo completar la operación. Revise la conexión a la base de datos.");
        }
    }
}

