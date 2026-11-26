using System.Data;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;

namespace ProyectoBD.Reportes
{
    public partial class FormReporteVentas : Form
    {
        // Cadena de conexion
        string cadenaConexion = Conexion.ObtenerCadena();

        // Visor del reporte
        ReportViewer reportViewer1 = new ReportViewer();

        public FormReporteVentas()
        {
            InitializeComponent();
            reportViewer1.Dock = DockStyle.Fill;
            Controls.Add(reportViewer1);
            reportViewer1.BringToFront();
        }

        // Al abrir, las fechas van del dia 1 del mes hasta hoy
        private void FormReporteVentas_Load(object sender, EventArgs e)
        {
            dtpInicio.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFin.Value = DateTime.Today;
        }

        // Genera el reporte con las ventas entre las dos fechas
        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (dtpInicio.Value.Date > dtpFin.Value.Date)
            {
                MessageBox.Show("La fecha inicial no puede ser mayor que la fecha final");
                return;
            }

            try
            {
                // Consulta con el filtro por fechas
                DataTable tabla = new DataTable();
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string sql = "SELECT v.idventa, v.fecha, c.nombre AS cliente, p.producto, v.cantidad, v.precio, v.total " +
                                 "FROM ventas v " +
                                 "INNER JOIN clientes c ON v.idcliente = c.idcliente " +
                                 "INNER JOIN productos p ON v.idproducto = p.idproducto " +
                                 "WHERE v.fecha BETWEEN @inicio AND @fin " +
                                 "ORDER BY v.fecha";
                    SqlDataAdapter adaptador = new SqlDataAdapter(sql, conexion);
                    adaptador.SelectCommand.Parameters.AddWithValue("@inicio", dtpInicio.Value.Date);
                    adaptador.SelectCommand.Parameters.AddWithValue("@fin", dtpFin.Value.Date);
                    adaptador.Fill(tabla);
                }

                // Cargar el reporte
                string periodo = "Del " + dtpInicio.Value.ToString("dd/MM/yyyy") + " al " + dtpFin.Value.ToString("dd/MM/yyyy");

                reportViewer1.LocalReport.ReportPath = Path.Combine(Application.StartupPath, "Reportes", "ReporteVentas.rdlc");
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetVentas", tabla));
                reportViewer1.LocalReport.SetParameters(new ReportParameter("Periodo", periodo));
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                // Muestra el error completo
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