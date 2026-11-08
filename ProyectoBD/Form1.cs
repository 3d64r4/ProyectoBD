using System.Data;
using System.Data.SqlClient;

namespace ProyectoBD
{
    public partial class Form1 : Form
    {
        // Pega aquí la cadena de conexión de tu base de datos
        string cadenaConexion =
    @"Data Source=(LocalDB)\MSSQLLocalDB;
      AttachDbFilename=C:\Users\G4r04\Documents\Programacion aplicada\ProyectoBD\ProyectoBD\ProyectoBD\Productos.mdf;
      Integrated Security=True";


        public Form1()
        {
            InitializeComponent();
        }

        // Al abrir la ventana, se cargan los productos
        private void Form1_Load(object? sender, EventArgs e)
        {
            MostrarProductos();
        }

        // ================= MOSTRAR (READ) =================
        private void MostrarProductos()
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string sql = "SELECT idproducto, producto, descripcion, cantidad, precio " +
                                 "FROM productos ORDER BY idproducto";

                    SqlDataAdapter adaptador = new SqlDataAdapter(sql, conexion);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    dgvProductos.DataSource = tabla;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar productos:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= AGREGAR (CREATE) =================
        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            int cantidad;
            decimal precio;
            if (!ValidarCampos(out cantidad, out precio)) return;

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string sql = "INSERT INTO productos (producto, descripcion, cantidad, precio) " +
                                 "VALUES (@producto, @descripcion, @cantidad, @precio)";

                    SqlCommand comando = new SqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@producto", txtProducto.Text.Trim());
                    comando.Parameters.AddWithValue("@descripcion", txtDescripcion.Text.Trim());
                    comando.Parameters.AddWithValue("@cantidad", cantidad);
                    comando.Parameters.AddWithValue("@precio", precio);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Producto agregado correctamente",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                MostrarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= ACTUALIZAR (UPDATE) =================
        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Selecciona un producto de la tabla",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidad;
            decimal precio;
            if (!ValidarCampos(out cantidad, out precio)) return;

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string sql = "UPDATE productos SET producto = @producto, descripcion = @descripcion, " +
                                 "cantidad = @cantidad, precio = @precio WHERE idproducto = @id";

                    SqlCommand comando = new SqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@producto", txtProducto.Text.Trim());
                    comando.Parameters.AddWithValue("@descripcion", txtDescripcion.Text.Trim());
                    comando.Parameters.AddWithValue("@cantidad", cantidad);
                    comando.Parameters.AddWithValue("@precio", precio);
                    comando.Parameters.AddWithValue("@id", int.Parse(txtId.Text));

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Producto actualizado correctamente",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                MostrarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= BORRAR (DELETE) =================
        private void btnBorrar_Click(object? sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Selecciona un producto de la tabla",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas eliminar \"" + txtProducto.Text + "\"?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string sql = "DELETE FROM productos WHERE idproducto = @id";

                    SqlCommand comando = new SqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@id", int.Parse(txtId.Text));

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Producto eliminado correctamente",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                MostrarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= LIMPIAR =================
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // ================= CLIC EN UNA FILA DE LA TABLA =================
        private void dgvProductos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // clic en el encabezado

            DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];
            txtId.Text = Convert.ToString(fila.Cells["idproducto"].Value);
            txtProducto.Text = Convert.ToString(fila.Cells["producto"].Value);
            txtDescripcion.Text = Convert.ToString(fila.Cells["descripcion"].Value);
            txtCantidad.Text = Convert.ToString(fila.Cells["cantidad"].Value);
            txtPrecio.Text = Convert.ToString(fila.Cells["precio"].Value);
        }

        // ================= MÉTODOS DE APOYO =================
        private bool ValidarCampos(out int cantidad, out decimal precio)
        {
            cantidad = 0;
            precio = 0;

            if (txtProducto.Text.Trim() == "")
            {
                MessageBox.Show("El nombre del producto es obligatorio",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProducto.Focus();
                return false;
            }
            if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad < 0)
            {
                MessageBox.Show("La cantidad debe ser un número entero (0 o mayor)",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidad.Focus();
                return false;
            }
            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0)
            {
                MessageBox.Show("El precio debe ser un número válido (ej. 149.90)",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return false;
            }
            return true;
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtProducto.Clear();
            txtDescripcion.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();
            txtProducto.Focus();
        }
    }
}