using System.Data;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;

namespace ProyectoBD.Reportes
{
    public partial class FormReporteProductos : Form
    {
        // Cadena de conexion
        //string cadenaConexion = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\G4r04\Documents\Programacion aplicada\ProyectoBD\ProyectoBD\ProyectoBD\Productos.mdf;Integrated Security=True";
        //se reemplaco la cadena de conexion por la funcion ObtenerCadena() de la clase Conexion

        string cadenaConexion = Conexion.ObtenerCadena();

        // Visor del reporte
        ReportViewer reportViewer1 = new ReportViewer();

        public FormReporteProductos()
        {
            InitializeComponent();
            reportViewer1.Dock = DockStyle.Fill;
            Controls.Add(reportViewer1);
            reportViewer1.BringToFront();
        }

        private void FormReporteProductos_Load(object sender, EventArgs e)
        {
        }

        // Genera el reporte filtrando por cantidad
        private void btnReporte_Click(object sender, EventArgs e)
        {
            if (txtCantidadMin.Text == "" || txtCantidadMax.Text == "")
            {
                MessageBox.Show("Escribe la cantidad minima y maxima");
                return;
            }

            try
            {
                int minimo = Convert.ToInt32(txtCantidadMin.Text);
                int maximo = Convert.ToInt32(txtCantidadMax.Text);

                // Consulta con el filtro
                DataTable tabla = new DataTable();
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    SqlDataAdapter adaptador = new SqlDataAdapter("SELECT * FROM productos WHERE cantidad BETWEEN @minimo AND @maximo", conexion);
                    adaptador.SelectCommand.Parameters.AddWithValue("@minimo", minimo);
                    adaptador.SelectCommand.Parameters.AddWithValue("@maximo", maximo);
                    adaptador.Fill(tabla);
                }

                // Cargar el reporte
                reportViewer1.LocalReport.ReportPath = Path.Combine(Application.StartupPath, "Reportes", "ReporteProductos.rdlc");
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetProductos", tabla));
                reportViewer1.LocalReport.SetParameters(new ReportParameter("Filtro", "Cantidad entre " + minimo + " y " + maximo));
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                // Muestra el error completo, incluyendo la causa real
                string mensaje = ex.Message;
                Exception interno = ex.InnerException;
                while (interno != null)
                {
                    mensaje = mensaje + "\n\n" + interno.Message;
                    interno = interno.InnerException;
                }
                MessageBox.Show("Error: " + mensaje);
            }
        }
    }
}