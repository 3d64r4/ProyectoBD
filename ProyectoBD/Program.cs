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
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // abrir primero el login
            FormLogin login = new FormLogin();

            // si le atino abre menu principal, si no le atino no abre nada
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new FormPrincipal());
            }

        }
    }
}