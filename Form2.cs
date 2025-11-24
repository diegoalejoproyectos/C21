using C21;
using C21.vistas;
using Npgsql;
using OfficeOpenXml;
using System;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WinFormsApp1.Forms;
namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        // Cadena de conexión (puede ir en app.config)
        private const string ConnectionString = "Host=localhost;Port=5432;Username=postgres;Password=diegoalejo726;Database=postgres";

        public Form2()
        {
            InitializeComponent();
            ExcelPackage.License.SetNonCommercialPersonal("Diego");
        }

        // --- BOTONES ---
        private void btn_importar_matriz_Click(object sender, EventArgs e)
        {
            string rutaArchivo = SeleccionarArchivo("Selecciona el archivo de Excel");
            if (rutaArchivo == null) return;

            ProcesarExcel(rutaArchivo, InsertarPago);
        }

        private void btn_importar_extracto_Click(object sender, EventArgs e)
        {
            string rutaArchivo = SeleccionarArchivo("Selecciona el archivo de Extracto");
            if (rutaArchivo == null) return;

            ProcesarExcel(rutaArchivo, InsertarExtracto);
        }

        // --- MÉTODOS GENERALES ---
        private string SeleccionarArchivo(string titulo)
        {
            using (var ofd = new OpenFileDialog
            {
                Filter = "Archivos Excel (*.xlsx)|*.xlsx",
                Title = titulo
            })
            {
                return ofd.ShowDialog() == DialogResult.OK ? ofd.FileName : null;
            }
        }

        private void ProcesarExcel(string rutaArchivo, Action<ExcelWorksheet, int, NpgsqlConnection> procesarFila)
        {
            try
            {
                using (var package = new ExcelPackage(new FileInfo(rutaArchivo)))
                using (var conn = new NpgsqlConnection(ConnectionString))
                {
                    conn.Open();
                    ExcelWorksheet hoja = package.Workbook.Worksheets[0];
                    int filas = hoja.Dimension.Rows;

                    for (int fila = 2; fila <= filas; fila++) // Empieza en fila 2 (ignora encabezado)
                    {
                        procesarFila(hoja, fila, conn);
                    }

                    MessageBox.Show("Importación completada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al importar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- MÉTODOS ESPECÍFICOS ---
        private void InsertarPago(ExcelWorksheet hoja, int fila, NpgsqlConnection conn)
        {
            try
            {
                int nro = Convert.ToInt32(hoja.Cells[fila, 1].Text);
                string usuario = hoja.Cells[fila, 2].Text;
                string nro_factura = hoja.Cells[fila, 3].Text;
                string fecha_factura = hoja.Cells[fila, 4].Text;
                string ref_bancaria = hoja.Cells[fila, 5].Text;
                string carnet = hoja.Cells[fila, 6].Text;
                string nombres = hoja.Cells[fila, 7].Text;
                string cod_pago = hoja.Cells[fila, 8].Text;
                string detalle = hoja.Cells[fila, 9].Text;
                string monto_total = hoja.Cells[fila, 10].Text;
                string objeto = hoja.Cells[fila, 11].Text;

                string volteosString = hoja.Cells[fila, 12].Text.Trim();
                string volteos = decimal.TryParse(volteosString, out _) ? volteosString : "0";

                string monto_siscoin = hoja.Cells[fila, 13].Text;
                string monto_extracto = hoja.Cells[fila, 14].Text;
                string diferencia_monto = hoja.Cells[fila, 15].Text;
                string observacion = hoja.Cells[fila, 16].Text;

                if (!ExisteRegistro(conn, "pagos", "nro_factura = @nro_factura AND cod_pago = @cod_pago",
                    ("@nro_factura", nro_factura), ("@cod_pago", cod_pago)))
                {
                    string queryInsert = @"
                        INSERT INTO pagos (
                            nro, usuario, nro_factura, fecha_factura, ref_bancaria,
                            carnet, nombres, cod_pago, detalle, monto_total,
                            objeto, volteos, monto_siscoin, monto_extracto,
                            diferencia_monto, observacion
                        ) VALUES (
                            @nro, @usuario, @nro_factura, @fecha_factura, @ref_bancaria,
                            @carnet, @nombres, @cod_pago, @detalle, @monto_total,
                            @objeto, @volteos, @monto_siscoin, @monto_extracto,
                            @diferencia_monto, @observacion
                        )";

                    EjecutarInsert(conn, queryInsert,
                        ("@nro", nro), ("@usuario", usuario), ("@nro_factura", nro_factura),
                        ("@fecha_factura", fecha_factura), ("@ref_bancaria", ref_bancaria),
                        ("@carnet", carnet), ("@nombres", nombres), ("@cod_pago", cod_pago),
                        ("@detalle", detalle), ("@monto_total", monto_total), ("@objeto", objeto),
                        ("@volteos", volteos), ("@monto_siscoin", monto_siscoin),
                        ("@monto_extracto", monto_extracto), ("@diferencia_monto", diferencia_monto),
                        ("@observacion", observacion)
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en fila {fila}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void InsertarExtracto(ExcelWorksheet hoja, int fila, NpgsqlConnection conn)
        {
            try
            {
                int codigo = Convert.ToInt32(hoja.Cells[fila, 1].Text);
                DateTime fecha = DateTime.Parse(hoja.Cells[fila, 2].Text);
                long transaccion = long.Parse(hoja.Cells[fila, 3].Text);
                decimal monto = decimal.Parse(hoja.Cells[fila, 4].Text);
                string sede = hoja.Cells[fila, 5].Text;
                string detalle = hoja.Cells[fila, 6].Text;

                if (!ExisteRegistro(conn, "mi_tabla", "codigo = @codigo AND transaccion = @transaccion",
                    ("@codigo", codigo), ("@transaccion", transaccion)))
                {
                    string queryInsert = @"
                        INSERT INTO mi_tabla (codigo, fecha, transaccion, monto, sede, detalle)
                        VALUES (@codigo, @fecha, @transaccion, @monto, @sede, @detalle)";

                    EjecutarInsert(conn, queryInsert,
                        ("@codigo", codigo), ("@fecha", fecha), ("@transaccion", transaccion),
                        ("@monto", monto), ("@sede", sede), ("@detalle", detalle)
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en fila {fila}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // --- MÉTODOS AUXILIARES ---
        private bool ExisteRegistro(NpgsqlConnection conn, string tabla, string condicion, params (string, object)[] parametros)
        {
            string query = $"SELECT COUNT(*) FROM {tabla} WHERE {condicion}";
            using var cmd = new NpgsqlCommand(query, conn);

            foreach (var (nombre, valor) in parametros)
                cmd.Parameters.AddWithValue(nombre, valor);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        private void EjecutarInsert(NpgsqlConnection conn, string query, params (string, object)[] parametros)
        {
            using var cmd = new NpgsqlCommand(query, conn);
            foreach (var (nombre, valor) in parametros)
                cmd.Parameters.AddWithValue(nombre, valor);

            cmd.ExecuteNonQuery();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new Form1());
        }
        private void AbrirFormularioEnPanel(Form formularioHijo)
        {
            // Limpiar controles anteriores
            panelContenedor.Controls.Clear();

            // Configurar el formulario hijo
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

            // Agregar al PanelBox
            panelContenedor.Controls.Add(formularioHijo);
            panelContenedor.Tag = formularioHijo;

            // Mostrar formulario hijo
            formularioHijo.Show();
        }
        private void AbrirUserControlEnPanel(UserControl userControl)
        {
            // Limpiar controles anteriores
            panelContenedor.Controls.Clear();

            // Configurar el UserControl
            userControl.Dock = DockStyle.Fill;

            // Agregar al Panel
            panelContenedor.Controls.Add(userControl);
            panelContenedor.Tag = userControl;
        }
        private void btnSlide_Click(object sender, EventArgs e)
        {
            if (MenuVertical.Width == 250)
            {
                MenuVertical.Width = 58;
            }
            else
            {
                MenuVertical.Width = 250;

            }
        }

        private void BarraTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            AbrirUserControlEnPanel(new CHART());
        }


        private void btn_c21_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new Form1());
        }

        private void btn_desconciliaciones_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            AbrirUserControlEnPanel(new importar_menu());
        }

    }

}
