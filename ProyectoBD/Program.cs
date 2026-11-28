//using ProyectoBD.ProyectoBD;

namespace ProyectoBD
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Crea la base de datos y las tablas si no existen
            try
            {
                Conexion.PrepararBaseDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo preparar la base de datos: " + ex.Message);
                return;
            }

            // Primero se muestra el login
            FormLogin login = new FormLogin();

            // Si el usuario entro correctamente, se abre el menu principal
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new FormPrincipal());
            }
        }
    }
}