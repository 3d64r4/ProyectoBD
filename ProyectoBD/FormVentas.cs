using System.Data;
using System.Data.SqlClient;

namespace ProyectoBD
{
    public partial class FormVentas : Form
    {
        // Cadena de conexion
        string cadenaConexion = Conexion.ObtenerCadena();

        public FormVentas()
        {
            InitializeComponent();
        }

        // Al abrir el formulario se cargan las listas y las ventas
        private void FormVentas_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarProductos();
            MostrarVentas();
            Limpiar();
        }

        // Llena la lista de clientes
        private void CargarClientes()
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                SqlDataAdapter adaptador = new SqlDataAdapter("SELECT idcliente, nombre FROM clientes ORDER BY nombre", conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                cboCliente.DisplayMember = "nombre";      // lo que se ve en la lista
                cboCliente.ValueMember = "idcliente";     // el valor que se guarda
                cboCliente.DataSource = tabla;
            }
        }

        // Llena la lista de productos
        private void CargarProductos()
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                SqlDataAdapter adaptador = new SqlDataAdapter("SELECT idproducto, producto, precio, cantidad FROM productos ORDER BY producto", conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                cboProducto.DisplayMember = "producto";
                cboProducto.ValueMember = "idproducto";
                cboProducto.DataSource = tabla;
            }
        }

        // MOSTRAR: llena la tabla con las ventas y los nombres del cliente y del producto
        private void MostrarVentas()
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                string sql = "SELECT v.idventa, v.fecha, c.nombre AS cliente, p.producto, v.cantidad, v.precio, v.total " +
                             "FROM ventas v " +
                             "INNER JOIN clientes c ON v.idcliente = c.idcliente " +
                             "INNER JOIN productos p ON v.idproducto = p.idproducto " +
                             "ORDER BY v.idventa DESC";
                SqlDataAdapter adaptador = new SqlDataAdapter(sql, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dgvVentas.DataSource = tabla;
            }
        }

        // Al elegir un producto se muestra su precio y su existencia
        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProducto.SelectedIndex >= 0)
            {
                DataRowView fila = (DataRowView)cboProducto.SelectedItem;
                txtPrecio.Text = fila["precio"].ToString();
                lblExistencia.Text = "Existencia: " + fila["cantidad"].ToString();
                CalcularTotal();
            }
        }

        // Cada vez que cambia la cantidad se recalcula el total
        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        // Total = cantidad x precio
        private void CalcularTotal()
        {
            int cantidad;
            decimal precio;

            if (int.TryParse(txtCantidad.Text, out cantidad) && decimal.TryParse(txtPrecio.Text, out precio))
            {
                txtTotal.Text = (cantidad * precio).ToString("0.00");
            }
            else
            {
                txtTotal.Text = "";
            }
        }

        // AGREGAR: registra la venta y descuenta la cantidad del producto
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cboCliente.SelectedIndex < 0 || cboProducto.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona un cliente y un producto");
                return;
            }
            if (txtCantidad.Text == "" || txtTotal.Text == "")
            {
                MessageBox.Show("Escribe una cantidad valida");
                return;
            }

            int cantidad = Convert.ToInt32(txtCantidad.Text);
            DataRowView producto = (DataRowView)cboProducto.SelectedItem;
            int existencia = Convert.ToInt32(producto["cantidad"]);

            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero");
                return;
            }
            if (cantidad > existencia)
            {
                MessageBox.Show("No hay suficiente existencia. Disponibles: " + existencia);
                return;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    conexion.Open();

                    // 1. Guardar la venta
                    string sql = "INSERT INTO ventas (fecha, idcliente, idproducto, cantidad, precio, total) " +
                                 "VALUES (@fecha, @idcliente, @idproducto, @cantidad, @precio, @total)";
                    SqlCommand comando = new SqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@fecha", dtpFecha.Value.Date);
                    comando.Parameters.AddWithValue("@idcliente", cboCliente.SelectedValue);
                    comando.Parameters.AddWithValue("@idproducto", cboProducto.SelectedValue);
                    comando.Parameters.AddWithValue("@cantidad", cantidad);
                    comando.Parameters.AddWithValue("@precio", Convert.ToDecimal(txtPrecio.Text));
                    comando.Parameters.AddWithValue("@total", Convert.ToDecimal(txtTotal.Text));
                    comando.ExecuteNonQuery();

                    // 2. Descontar la cantidad vendida del producto
                    SqlCommand descontar = new SqlCommand("UPDATE productos SET cantidad = cantidad - @cantidad WHERE idproducto = @idproducto", conexion);
                    descontar.Parameters.AddWithValue("@cantidad", cantidad);
                    descontar.Parameters.AddWithValue("@idproducto", cboProducto.SelectedValue);
                    descontar.ExecuteNonQuery();
                }

                MessageBox.Show("Venta registrada");
                CargarProductos();   // para actualizar la existencia
                MostrarVentas();
                Limpiar();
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
            dtpFecha.Value = DateTime.Today;
            cboCliente.SelectedIndex = -1;
            cboProducto.SelectedIndex = -1;
            txtPrecio.Text = "";
            txtCantidad.Text = "";
            txtTotal.Text = "";
            lblExistencia.Text = "Existencia: -";
        }
    }
}