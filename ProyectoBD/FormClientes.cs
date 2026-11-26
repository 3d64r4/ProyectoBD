using System.Data;
using System.Data.SqlClient;

namespace ProyectoBD
{
    public partial class FormClientes : Form
    {
        // Cadena de conexion
        string cadenaConexion = Conexion.ObtenerCadena();

        public FormClientes()
        {
            InitializeComponent();
        }

        // Al abrir el formulario se muestran los clientes
        private void FormClientes_Load(object sender, EventArgs e)
        {
            MostrarClientes();
        }

        // MOSTRAR: llena el DataGridView con los clientes
        private void MostrarClientes()
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                SqlDataAdapter adaptador = new SqlDataAdapter("SELECT * FROM clientes", conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dgvClientes.DataSource = tabla;
            }
        }

        // AGREGAR un cliente
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("El nombre del cliente es obligatorio");
                return;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string sql = "INSERT INTO clientes (nombre, domicilio, telefono, correo) VALUES (@nombre, @domicilio, @telefono, @correo)";
                    SqlCommand comando = new SqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@nombre", txtNombre.Text);
                    comando.Parameters.AddWithValue("@domicilio", txtDomicilio.Text);
                    comando.Parameters.AddWithValue("@telefono", txtTelefono.Text);
                    comando.Parameters.AddWithValue("@correo", txtCorreo.Text);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Cliente agregado");
                Limpiar();
                MostrarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ACTUALIZAR el cliente seleccionado
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Selecciona un cliente de la tabla");
                return;
            }
            if (txtNombre.Text == "")
            {
                MessageBox.Show("El nombre del cliente es obligatorio");
                return;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string sql = "UPDATE clientes SET nombre = @nombre, domicilio = @domicilio, telefono = @telefono, correo = @correo WHERE idcliente = @id";
                    SqlCommand comando = new SqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@nombre", txtNombre.Text);
                    comando.Parameters.AddWithValue("@domicilio", txtDomicilio.Text);
                    comando.Parameters.AddWithValue("@telefono", txtTelefono.Text);
                    comando.Parameters.AddWithValue("@correo", txtCorreo.Text);
                    comando.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Cliente actualizado");
                Limpiar();
                MostrarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // BORRAR el cliente seleccionado
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Selecciona un cliente de la tabla");
                return;
            }

            if (MessageBox.Show("¿Deseas eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    SqlCommand comando = new SqlCommand("DELETE FROM clientes WHERE idcliente = @id", conexion);
                    comando.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Cliente eliminado");
                Limpiar();
                MostrarClientes();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                // 547 = el cliente tiene ventas registradas (llave foranea)
                MessageBox.Show("No se puede eliminar el cliente porque tiene ventas registradas");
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
            txtNombre.Text = "";
            txtDomicilio.Text = "";
            txtTelefono.Text = "";
            txtCorreo.Text = "";
        }

        // Al dar clic en una fila, sus datos pasan a los TextBox
        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
                txtId.Text = fila.Cells[0].Value.ToString();
                txtNombre.Text = fila.Cells[1].Value.ToString();
                txtDomicilio.Text = fila.Cells[2].Value.ToString();
                txtTelefono.Text = fila.Cells[3].Value.ToString();
                txtCorreo.Text = fila.Cells[4].Value.ToString();
            }
        }
    }
}