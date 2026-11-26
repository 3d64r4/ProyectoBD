namespace ProyectoBD
{
    // Con esta clase se obtiene la cadena de conexión a la base de datos
    public static class Conexion
    {
        public static string ObtenerCadena()
        {
            // genera la ruta a la BD en la carpeta appdata del usuario

            string carpeta = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\ProyectoBD";
            string rutaBD = carpeta + "\\Productos.mdf";

            // Si no existe se crea

            if (!File.Exists(rutaBD))
            {
                Directory.CreateDirectory(carpeta);
                File.Copy(Application.StartupPath + "\\Productos.mdf", rutaBD);
            }

            return @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + rutaBD + ";Integrated Security=True";
        }
    }
}