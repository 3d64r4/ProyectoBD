namespace ProyectoBD
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Modulo en construccion");
        }

        // Abre el modulo de clientes (se hace en la fase 2)
        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormClientes clientes = new FormClientes();
            clientes.ShowDialog(); ;
        }

        // Abre el modulo de productos
        private void btnProductos_Click(object sender, EventArgs e)
        {
            FormProductos productos = new FormProductos();
            productos.ShowDialog();
        }

        // Abre el modulo de ventas (se hace en la fase 3)
        private void btnVentas_Click(object sender, EventArgs e)
        {
            FormVentas ventas = new FormVentas();
            ventas.ShowDialog();
        }

        // Abre el reporte de ventas (se hace en la fase 4)
        private void btnReporteVentas_Click(object sender, EventArgs e)
        {
            Reportes.FormReporteVentas reporte = new Reportes.FormReporteVentas();
            reporte.ShowDialog();
        }

        // Cierra el sistema
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnReporteProductos_Click(object sender, EventArgs e)
        {
            Reportes.FormReporteProductos reporte = new Reportes.FormReporteProductos();
            reporte.ShowDialog();
        }
    }
}