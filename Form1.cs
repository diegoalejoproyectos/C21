using System;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Reports;
using WinFormsApp1.Services;
using WinFormsApp1.Models;
using QuestPDF.Companion;
using QuestPDF.Fluent;
using MaterialSkin.Controls;

namespace WinFormsApp1.Forms
{
    public partial class Form1 : Form
    {
        private readonly PagoRepository pagoRepo = new();
        // Suponiendo que tienes una instancia de la clase que contiene el método.
        private List<DetallePago> listaDetallePagos;
        public Form1()
        {

            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Inicializaciones si son necesarias
            listaDetallePagos = pagoRepo.ObtenerDetalleMATRIZ();

            // Asignar la lista al DataGridView
            dataGridView1.DataSource = listaDetallePagos;
            dataGridView1.ReadOnly = true;
        }


        private void btnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                BackupHelper.RealizarBackupPostgres();
                MessageBox.Show("Backup realizado exitosamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al realizar backup: {ex.Message}");
            }
        }

        // Asignar la lista a la propiedad DataSource del DataGridView.
        // Esto llenará automáticamente las filas y columnas con los datos de la lista.

        private void btn_varios_Click(object sender, EventArgs e)
        {
            txtErrores.Clear();

            if (!int.TryParse(txtDesde.Text.Trim(), out int codigoDesde) ||
                !int.TryParse(txtHasta.Text.Trim(), out int codigoHasta))
            {
                txtErrores.Text = "Ingrese números válidos para los rangos Desde y Hasta.";
                return;
            }

            if (codigoDesde > codigoHasta)
            {
                txtErrores.Text = "El valor 'Desde' no puede ser mayor que 'Hasta'.";
                return;
            }

            try
            {
                var reporteMultiple = new ReportePagosMultiple();

                for (int codigo = codigoDesde; codigo <= codigoHasta; codigo++)
                {
                    var resumenPagos = pagoRepo.ObtenerResumenPagos(codigo);
                    var detallePagos = pagoRepo.ObtenerDetallePagos(codigo);
                    var datos_extracto = pagoRepo.ObtenerDatos_Extracto(codigo);

                    if (resumenPagos.Count > 0 || detallePagos.Count > 0 || datos_extracto.Count > 0)
                    {
                        reporteMultiple.AgregarReporte(codigo, resumenPagos, detallePagos, datos_extracto);
                    }
                }

                if (reporteMultiple.Reportes.Count == 0)
                {
                    txtErrores.Text = "No hay datos en el rango indicado.";
                    return;
                }

                string rutaDescargas = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                string rutaPdf = Path.Combine(rutaDescargas, $"ReportePagos_{codigoDesde}_a_{codigoHasta}.pdf");

                reporteMultiple.GeneratePdf(rutaPdf);

                txtErrores.Text = $"Reporte múltiple generado exitosamente en:\r\n{rutaPdf}";
            }
            catch (Exception ex)
            {
                txtErrores.Text = $"Error generando PDF:\r\n{ex.Message}\r\n{ex.StackTrace}";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 formCargaExcel = new Form2();
            formCargaExcel.ShowDialog(); // o .Show() si prefieres que no sea modal
        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {
            materialTabControl12.SelectedIndex = 1;
        }

        private void eXTRACTOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            materialTabControl12.SelectedTab = tabPage1;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtErrores.Clear();

            if (!int.TryParse(txtDesde.Text.Trim(), out int codigoDesde) ||
                !int.TryParse(txtHasta.Text.Trim(), out int codigoHasta))
            {
                txtErrores.Text = "Ingrese números válidos para los rangos Desde y Hasta.";
                return;
            }

            if (codigoDesde > codigoHasta)
            {
                txtErrores.Text = "El valor 'Desde' no puede ser mayor que 'Hasta'.";
                return;
            }

            try
            {
                // 🔹 Ahora usamos la clase de Excel
                var reporteMultiple = new ReporteExcelMasivo();

                for (int codigo = codigoDesde; codigo <= codigoHasta; codigo++)
                {
                    var resumenPagos = pagoRepo.ObtenerResumenPagos(codigo);
                    var detallePagos = pagoRepo.ObtenerDetallePagos(codigo);
                    var datos_extracto = pagoRepo.ObtenerDatos_Extracto(codigo);

                    if (resumenPagos.Count > 0 || detallePagos.Count > 0 || datos_extracto.Count > 0)
                    {
                        reporteMultiple.AgregarReporte(codigo, resumenPagos, detallePagos, datos_extracto);
                    }
                }

                if (reporteMultiple.Reportes.Count == 0)
                {
                    txtErrores.Text = "No hay datos en el rango indicado.";
                    return;
                }

                string rutaDescargas = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                string rutaExcel = Path.Combine(rutaDescargas, $"ReportePagos_{codigoDesde}_a_{codigoHasta}.xlsx");

                // 🔹 Generar el Excel
                reporteMultiple.GenerarExcel(rutaExcel);

                txtErrores.Text = $"Reporte múltiple generado exitosamente en:\r\n{rutaExcel}";
            }
            catch (Exception ex)
            {
                txtErrores.Text = $"Error generando Excel:\r\n{ex.Message}\r\n{ex.StackTrace}";
            }

        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                // 1️⃣ Leer el código que quieres buscar
                // Por ejemplo, desde un TextBox llamado txtCodigo
                if (!int.TryParse(txt_busqueda.Text.Trim(), out int codigo))
                {
                    MessageBox.Show("Ingrese un código válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2️⃣ Crear una instancia del repositorio
                var repo = new PagoRepository();

                // 3️⃣ Obtener los datos
                List<DetallePago> detallePagos = repo.ObtenerDetallePagos(codigo);
                List<ResumenPago> resumenPagos = repo.ObtenerResumenPagos(codigo);

                // 4️⃣ Mostrar en DataGridView (o cualquier control)
                // Suponiendo que tienes dos DataGridView: dgvDetalle y dgvResumen
                dataGridView1.DataSource = detallePagos;
                dataGridView1.DataSource = resumenPagos;

                // 5️⃣ Ajustes visuales opcionales
                dataGridView1.AutoResizeColumns();
                dataGridView1.AutoResizeColumns();

                // 6️⃣ Opcional: mensaje si no hay resultados
                if (detallePagos.Count == 0)
                {
                    MessageBox.Show("No se encontraron pagos para el código ingresado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar pagos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
