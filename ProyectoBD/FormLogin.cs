using System.Data.SqlClient;

namespace ProyectoBD
{
    public partial class FormLogin : Form
    {
        // Cadena de conexion
        string cadenaConexion = Conexion.ObtenerCadena();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        // Verificando usuario y contraseña
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "" || txtContrasena.Text == "")
            {
                MessageBox.Show("Escribe el usuario y la contraseña");
                return;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string sql = "SELECT COUNT(*) FROM usuarios WHERE usuario = @usuario AND contrasena = @contrasena";
                    SqlCommand comando = new SqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@usuario", txtUsuario.Text);
                    comando.Parameters.AddWithValue("@contrasena", txtContrasena.Text);

                    conexion.Open();
                    int existe = (int)comando.ExecuteScalar();

                    if (existe > 0)
                    {
                        // Datos correctos: se cierra el login y se entra al sistema
                        DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos");
                        txtContrasena.Text = "";
                        txtContrasena.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Cierra el programa
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}