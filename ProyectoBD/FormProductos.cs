using System.Data;
using System.Data.SqlClient;

namespace ProyectoBD
{
    public partial class FormProductos : Form
    {
        // Cadena de conexion a la base de datos
        //se reemplaco la cadena de conexion por la funcion ObtenerCadena() de la clase Conexion
        //string cadenaConexion = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\G4r04\Documents\Programacion aplicada\ProyectoBD\ProyectoBD\ProyectoBD\Productos.mdf;Integrated Security=True";

        string cadenaConexion = Conexion.ObtenerCadena();

        public FormProductos()
        {
            InitializeComponent();
        }

        // Al abrir el formulario se muestran los productos
        private void Form1_Load(object sender, EventArgs e)
        {
            MostrarProductos();
        }

        // MOSTRAR: llena el DataGridView con los productos
        private void MostrarProductos()
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                SqlDataAdapter adaptador = new SqlDataAdapter("SELECT * FROM productos", conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dgvProductos.DataSource = tabla;
            }
        }

        // AGREGAR un producto
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtProducto.Text == "" || txtCantidad.Text == "" || txtPrecio.Text == "")
            {
                MessageBox.Show("Llena producto, cantidad y precio");
                return;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string sql = "INSERT INTO productos (producto, descripcion, cantidad, precio) VALUES (@producto, @descripcion, @cantidad, @precio)";
                    SqlCommand comando = new SqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@producto", txtProducto.Text);
                    comando.Parameters.AddWithValue("@descripcion", txtDescripcion.Text);
                    comando.Parameters.AddWithValue("@cantidad", Convert.ToInt32(txtCantidad.Text));
                    comando.Parameters.AddWithValue("@precio", Convert.ToDecimal(txtPrecio.Text));

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Producto agregado");
                Limpiar();
                MostrarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ACTUALIZAR el producto seleccionado
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Selecciona un producto de la tabla");
                return;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string sql = "UPDATE productos SET producto = @producto, descripcion = @descripcion, cantidad = @cantidad, precio = @precio WHERE idproducto = @id";
                    SqlCommand comando = new SqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@producto", txtProducto.Text);
                    comando.Parameters.AddWithValue("@descripcion", txtDescripcion.Text);
                    comando.Parameters.AddWithValue("@cantidad", Convert.ToInt32(txtCantidad.Text));
                    comando.Parameters.AddWithValue("@precio", Convert.ToDecimal(txtPrecio.Text));
                    comando.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Producto actualizado");
                Limpiar();
                MostrarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // BORRAR el producto seleccionado
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Selecciona el producto a eliminar");
                return;
            }

            if (MessageBox.Show("¿Deseas eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    SqlCommand comando = new SqlCommand("DELETE FROM productos WHERE idproducto = @id", conexion);
                    comando.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Producto eliminado");
                Limpiar();
                MostrarProductos();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("No se puede eliminar el producto porque tiene ventas registradas");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // LIMPIAR los campos
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            txtId.Text = "";
            txtProducto.Text = "";
            txtDescripcion.Text = "";
            txtCantidad.Text = "";
            txtPrecio.Text = "";
        }

        // Al dar clic en una fila, sus datos pasan a los TextBox
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];
                txtId.Text = fila.Cells[0].Value.ToString();
                txtProducto.Text = fila.Cells[1].Value.ToString();
                txtDescripcion.Text = fila.Cells[2].Value.ToString();
                txtCantidad.Text = fila.Cells[3].Value.ToString();
                txtPrecio.Text = fila.Cells[4].Value.ToString();
            }
        }
        // funcion temporal que abre el form de reporte de productos
        private void btnVerReporte_Click(object sender, EventArgs e)
        {
            Reportes.FormReporteProductos reporte = new Reportes.FormReporteProductos();
            reporte.ShowDialog();
        }
    }
}