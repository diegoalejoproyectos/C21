// Dependencias de terceros
using ExcelDataReader;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


// Namespace simulado de la aplicación
namespace C21.vistas
{
    public partial class importar_menu : UserControl
    {
        #region Fields

        private DataTable tablaDatos;
        private DataTable tablaExtracto;
        private readonly ImportarExcelService excelService;
        private readonly PagosImportacionService pagosService;
        private readonly ExtractoImportacionService extractoService;

        /// <summary>
        /// Almacena el último resultado de importación (Matriz o Extracto) para el botón "Ver Error"
        /// </summary>
        private ResultadoImportacion ultimoResultadoMatriz;
        private ResultadoImportacion ultimoResultadoExtracto;

        #endregion

        #region Constructor

        public importar_menu()
        {
            InitializeComponent();
            excelService = new ImportarExcelService();
            pagosService = new PagosImportacionService();
            extractoService = new ExtractoImportacionService();
            ConfigurarEventHandlers();
        }

        #endregion

        #region Event Handlers

        private void ConfigurarEventHandlers()
        {
            // Conecta los eventos a los métodos (esto generalmente se hace en el Designer)
            // Si los controles existen en el Designer, no necesitas hacer esto aquí
        }

        private void Seleccionar_matriz(object sender, EventArgs e)
        {
            CargarDatos(ref tablaDatos, dtgv_matriz, "Seleccionar Archivo Matriz (Pagos)");
        }

        private void Seleccionar_extracto(object sender, EventArgs e)
        {
            CargarDatos(ref tablaExtracto, dtgv_extracto, "Seleccionar Archivo Extracto");
        }

        private async void btn_llevar_Datos_matriz_Click(object sender, EventArgs e)
        {
            await ExportarMatrizAsync();
        }

        private async void btn_llevar_datos_extracto_Click(object sender, EventArgs e)
        {
            await ExportarExtractoAsync();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Botón Revertir Imp. Matriz
            RevertirImportacion(TipoImportacion.Matriz);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Botón Revertir Imp. Extracto
            RevertirImportacion(TipoImportacion.Extracto);
        }

        #endregion

        #region Métodos de Importación/Exportación

        /// <summary>
        /// Carga datos desde un archivo Excel/CSV al DataGridView especificado
        /// </summary>
        private void CargarDatos(ref DataTable dataTable, DataGridView gridView, string titulo)
        {
            try
            {
                dataTable = excelService.ImportarExcel(titulo);

                if (ValidarDatos(dataTable))
                {
                    gridView.DataSource = dataTable;
                    AjustarColumnas(gridView);
                    MostrarMensajeExito($"Se cargaron {dataTable.Rows.Count} registros correctamente.");
                }
                else
                {
                    dataTable = null;
                    MostrarMensajeAdvertencia("No se seleccionó ningún archivo o el archivo está vacío.");
                }
            }
            catch (Exception ex)
            {
                MostrarMensajeError($"Error al cargar datos: {ex.Message}");
            }
        }

        /// <summary>
        /// Exporta los datos de matriz a la base de datos de forma asincrónica
        /// </summary>
        private async Task ExportarMatrizAsync()
        {
            if (!ValidarDatos(tablaDatos))
            {
                MostrarMensajeAdvertencia("No hay datos de Matriz para importar. Primero seleccione un archivo.");
                return;
            }

            ultimoResultadoMatriz = await EjecutarExportacion(tablaDatos, pagosService, TipoImportacion.Matriz);
        }

        /// <summary>
        /// Exporta los datos de extracto a la base de datos de forma asincrónica
        /// </summary>
        private async Task ExportarExtractoAsync()
        {
            if (!ValidarDatos(tablaExtracto))
            {
                MostrarMensajeAdvertencia("No hay datos de Extracto para importar. Primero seleccione un archivo.");
                return;
            }

            ultimoResultadoExtracto = await EjecutarExportacion(tablaExtracto, extractoService, TipoImportacion.Extracto);
        }

        /// <summary>
        /// Ejecuta la exportación de datos a la BD y gestiona errores/CSV
        /// </summary>
        private async Task<ResultadoImportacion> EjecutarExportacion(DataTable datos, IImportacionService servicio, TipoImportacion tipo)
        {
            ResultadoImportacion resultado = null;
            try
            {
                MostrarProgreso(true);

                resultado = await servicio.ImportarDatosAsync(datos);

                if (resultado.Exitoso)
                {
                    MostrarMensajeExito(resultado.Mensaje);
                }
                else
                {
                    if (resultado.RegistrosInsertados == 0 && resultado.RegistrosDuplicados == 0 && resultado.RegistrosConError > 0)
                    {
                        MostrarMensajeError(resultado.Mensaje);
                    }
                    else
                    {
                        MostrarMensajeAdvertencia(resultado.Mensaje);
                    }
                }

                // Si hay errores, ofrecer guardar CSV automáticamente
                if (resultado.Errores != null && resultado.Errores.Count > 0)
                {
                    OfrecerGuardarCSVErrores(resultado, tipo);
                }
            }
            catch (Exception ex)
            {
                MostrarMensajeError($"Error durante la importación: {ex.Message}");
            }
            finally
            {
                MostrarProgreso(false);
            }

            return resultado;
        }

        /// <summary>
        /// Ofrece al usuario guardar los errores en un archivo CSV
        /// </summary>
        private void OfrecerGuardarCSVErrores(ResultadoImportacion resultado, TipoImportacion tipo)
        {
            string tipoStr = tipo == TipoImportacion.Matriz ? "Matriz" : "Extracto";
            int totalErrores = resultado.Errores.Count;

            var respuesta = MessageBox.Show(
                $"Se encontraron {totalErrores} registros con problemas durante la importación de {tipoStr}.\n\n" +
                $"• Duplicados: {resultado.RegistrosDuplicados}\n" +
                $"• Con error: {resultado.RegistrosConError}\n\n" +
                $"¿Desea guardar un reporte CSV con los detalles?",
                "Registros No Importados",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                GuardarCSVConDialogo(resultado.Errores, tipoStr);
            }
        }

        /// <summary>
        /// Abre un SaveFileDialog y guarda los errores en CSV
        /// </summary>
        private void GuardarCSVConDialogo(List<RegistroError> errores, string tipoSugerido)
        {
            string fechaStr = DateTime.Now.ToString("yyyy-MM-dd_HHmmss");
            string nombreSugerido = $"Errores_{tipoSugerido}_{fechaStr}.csv";

            using (var sfd = new SaveFileDialog()
            {
                Filter = "Archivo CSV|*.csv",
                Title = "Guardar Reporte de Errores",
                FileName = nombreSugerido,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ImportacionServiceBase.GenerarReporteErroresCSV(sfd.FileName, errores);
                        MostrarMensajeExito($"Reporte guardado exitosamente en:\n{sfd.FileName}");

                        // Abrir el archivo automáticamente
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        MostrarMensajeError($"Error al guardar el reporte: {ex.Message}");
                    }
                }
            }
        }

        /// <summary>
        /// Revierte la última importación
        /// </summary>
        private void RevertirImportacion(TipoImportacion tipo)
        {
            try
            {
                string tipoStr = tipo == TipoImportacion.Matriz ? "Matriz" : "Extracto";
                var resultado = MessageBox.Show($"¿Desea revertir la última importación de {tipoStr}? Esta operación es irreversible.", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    IImportacionService servicio = tipo == TipoImportacion.Matriz ? (IImportacionService)pagosService : extractoService;

                    var revertido = servicio.RevertirUltimaImportacion();
                    MostrarMensajeExito(revertido ? $"Importación de {tipoStr} revertida correctamente." : $"No hay una importación reciente de {tipoStr} para revertir o la reversión falló.");
                }
            }
            catch (Exception ex)
            {
                MostrarMensajeError($"Error al revertir: {ex.Message}");
            }
        }

        #endregion

        #region Métodos Privados - Utilidades

        /// <summary>
        /// Valida que el DataTable tenga datos
        /// </summary>
        private bool ValidarDatos(DataTable datos)
        {
            return datos != null && datos.Rows.Count > 0;
        }

        /// <summary>
        /// Ajusta automáticamente el ancho de las columnas
        /// </summary>
        private void AjustarColumnas(DataGridView gridView)
        {
            try
            {
                gridView.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al ajustar columnas: {ex.Message}");
            }
        }

        /// <summary>
        /// Muestra u oculta el indicador de progreso (Habilita/Deshabilita botones)
        /// </summary>
        private void MostrarProgreso(bool mostrar)
        {
            // Asegúrate de que estos controles existen en tu formulario
            if (Seleccionar != null) Seleccionar.Enabled = !mostrar;
            if (button2 != null) button2.Enabled = !mostrar;
            if (btn_llevar_Datos_matriz != null) btn_llevar_Datos_matriz.Enabled = !mostrar;
            if (btn_llevar_datos_extracto != null) btn_llevar_datos_extracto.Enabled = !mostrar;

            Application.DoEvents();
        }

        #endregion

        #region Métodos Privados - Mensajes

        private void MostrarMensajeExito(string mensaje)
        {
            MessageBox.Show(mensaje, "Éxito ✅", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MostrarMensajeAdvertencia(string mensaje)
        {
            MessageBox.Show(mensaje, "Advertencia ⚠️", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void MostrarMensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error ❌", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }


        #endregion

        /// <summary>
        /// Botón "Ver Error": Genera un CSV combinado con los errores de AMBOS servicios
        /// </summary>
        private void btn_ver_error_Click(object sender, EventArgs e)
        {
            var todosLosErrores = new List<RegistroError>();

            if (ultimoResultadoMatriz?.Errores != null && ultimoResultadoMatriz.Errores.Count > 0)
                todosLosErrores.AddRange(ultimoResultadoMatriz.Errores);

            if (ultimoResultadoExtracto?.Errores != null && ultimoResultadoExtracto.Errores.Count > 0)
                todosLosErrores.AddRange(ultimoResultadoExtracto.Errores);

            if (todosLosErrores.Count == 0)
            {
                MostrarMensajeAdvertencia("No hay errores registrados de la última importación.\nRealice una importación primero.");
                return;
            }

            GuardarCSVConDialogo(todosLosErrores, "Combinado");
        }

        // -------------------------------------------------------------------------
        // --- CLASES Y SERVICIOS COMPLEMENTARIOS (FUERA DEL USERCONTROL) ---
        // -------------------------------------------------------------------------

        #region Enums

        /// <summary>
        /// Tipos de importación disponibles
        /// </summary>
        public enum TipoImportacion
        {
            Matriz,
            Extracto
        }

        #endregion

        #region Interfaces y Servicios

        /// <summary>
        /// Interfaz para servicios de importación a la BD
        /// </summary>
        public interface IImportacionService
        {
            Task<ResultadoImportacion> ImportarDatosAsync(DataTable datos);
            bool RevertirUltimaImportacion();
        }

        /// <summary>
        /// Resultado de una operación de importación
        /// </summary>
        public class ResultadoImportacion
        {
            public bool Exitoso { get; set; }
            public string Mensaje { get; set; }
            public int RegistrosInsertados { get; set; } = 0;
            public int RegistrosDuplicados { get; set; } = 0;
            public int RegistrosConError { get; set; } = 0;

            /// <summary>
            /// Lista detallada de registros que no se pudieron importar
            /// </summary>
            public List<RegistroError> Errores { get; set; } = new List<RegistroError>();
        }

        /// <summary>
        /// Detalle de un registro que no se pudo importar
        /// </summary>
        public class RegistroError
        {
            public string TipoArchivo { get; set; } // "MATRIZ" o "EXTRACTO"
            public string FilaId { get; set; }
            public string Motivo { get; set; }
            public string DatosOriginales { get; set; }
        }

        /// <summary>
        /// Servicio de Conexión a Base de Datos
        /// </summary>
        public static class DatabaseService
        {
            private const string ConnectionString = "Host=localhost;Username=postgres;Password=diegoalejo726;Database=postgres";

            /// <summary>
            /// Obtiene una conexión abierta a PostgreSQL.
            /// </summary>
            public static NpgsqlConnection ObtenerConexion()
            {
                var conn = new NpgsqlConnection(ConnectionString);
                conn.Open();
                return conn;
            }

            /// <summary>
            /// Verifica si un registro existe en una tabla.
            /// </summary>
            public static bool ExisteRegistro(string tabla, string condicion, params (string nombre, object valor)[] parametros)
            {
                string finalQuery = $"SELECT COUNT(*) FROM {tabla} WHERE {condicion}";

                try
                {
                    using (var conn = ObtenerConexion())
                    using (var cmd = new NpgsqlCommand(finalQuery, conn))
                    {
                        foreach (var p in parametros)
                        {
                            cmd.Parameters.AddWithValue(p.nombre, p.valor ?? DBNull.Value);
                        }
                        long count = (long)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al verificar existencia en {tabla}: {ex.Message}");
                    throw new ApplicationException($"Error de BD en ExisteRegistro: {ex.Message}");
                }
            }

            /// <summary>
            /// Ejecuta un INSERT dentro de una transacción simple.
            /// </summary>
            public static void EjecutarInsertEnTransaccion(NpgsqlConnection conn, string query, params (string nombre, object valor)[] parametros)
            {
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    foreach (var p in parametros)
                    {
                        cmd.Parameters.AddWithValue(p.nombre, p.valor ?? DBNull.Value);
                    }
                    cmd.ExecuteNonQuery();
                }
            }

            /// <summary>
            /// Ejecuta un DELETE simple por lista de IDs.
            /// </summary>
            public static int EjecutarDelete(string tabla, string columnaID, List<object> ids)
            {
                if (ids == null || ids.Count == 0) return 0;

                var parameterNames = ids.Select((_, i) => $"@p{i}").ToList();
                var placeholders = string.Join(", ", parameterNames);

                var query = $"DELETE FROM {tabla} WHERE {columnaID} IN ({placeholders})";

                try
                {
                    using (var conn = ObtenerConexion())
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        for (int i = 0; i < ids.Count; i++)
                        {
                            cmd.Parameters.AddWithValue(parameterNames[i], ids[i]);
                        }
                        return cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al ejecutar DELETE en {tabla}: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Servicio para importar datos de Excel/CSV a DataTable
        /// </summary>
        public class ImportarExcelService
        {
            public DataTable ImportarExcel(string titulo = "Seleccionar archivo Excel o CSV")
            {
                try
                {
                    using (var ofd = new OpenFileDialog()
                    {
                        Filter = "Archivos Excel o CSV|*.xls;*.xlsx;*.csv",
                        Title = titulo,
                        Multiselect = false
                    })
                    {
                        if (ofd.ShowDialog() != DialogResult.OK)
                            return null;

                        string path = ofd.FileName;
                        string ext = Path.GetExtension(path).ToLower();

                        if (ext == ".csv")
                            return ImportarCSV(path);
                        else if (ext == ".xls" || ext == ".xlsx")
                            return ImportarExcelInterno(path);
                        else
                            throw new NotSupportedException("Formato de archivo no compatible.");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al importar archivo: {ex.Message}", ex);
                }
            }

            private DataTable ImportarCSV(string path)
            {
                var dt = new DataTable();

                using (var reader = new StreamReader(path, Encoding.Default))
                {
                    bool firstLine = true;
                    char delimiter = DetectarDelimitador(path);

                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();

                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        var values = ParseCSVLine(line, delimiter);

                        if (firstLine)
                        {
                            foreach (var col in values)
                                dt.Columns.Add(col.Trim());

                            firstLine = false;
                        }
                        else
                        {
                            if (values.Count == dt.Columns.Count)
                            {
                                dt.Rows.Add(values.Select(v => v.Trim()).ToArray());
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"Fila ignorada por conteo de columnas inconsistente: {line}");
                            }
                        }
                    }
                }

                return SanitizarDataTable(dt);
            }

            private DataTable ImportarExcelInterno(string path)
            {
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                using (var stream = File.Open(path, FileMode.Open, FileAccess.Read))
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var config = new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = true
                        }
                    };

                    var result = reader.AsDataSet(config);

                    if (result.Tables.Count == 0)
                        return new DataTable();

                    return SanitizarDataTable(result.Tables[0]);
                }
            }

            private char DetectarDelimitador(string path)
            {
                try
                {
                    var lines = File.ReadLines(path, Encoding.Default).Take(5).ToList();
                    int commaCount = lines.Sum(line => line.Count(c => c == ','));
                    int semicolonCount = lines.Sum(line => line.Count(c => c == ';'));

                    if (semicolonCount > commaCount && semicolonCount > 0)
                        return ';';
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al detectar delimitador, usando coma por defecto: {ex.Message}");
                }
                return ',';
            }

            private List<string> ParseCSVLine(string line, char delimiter)
            {
                var result = new List<string>();
                bool insideQuotes = false;
                var value = new System.Text.StringBuilder();

                for (int i = 0; i < line.Length; i++)
                {
                    char c = line[i];

                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            value.Append('"');
                            i++;
                        }
                        else
                        {
                            insideQuotes = !insideQuotes;
                        }
                        continue;
                    }

                    if (c == delimiter && !insideQuotes)
                    {
                        result.Add(value.ToString());
                        value.Clear();
                    }
                    else
                    {
                        value.Append(c);
                    }
                }

                result.Add(value.ToString());
                return result;
            }

            private DataTable SanitizarDataTable(DataTable dt)
            {
                if (dt == null) return new DataTable();

                var cleanTable = dt.Clone();

                foreach (DataColumn col in cleanTable.Columns)
                {
                    col.DataType = typeof(string);
                }

                foreach (DataColumn col in dt.Columns)
                {
                    if (!cleanTable.Columns.Contains(col.ColumnName))
                    {
                        cleanTable.Columns.Add(col.ColumnName, typeof(string));
                    }
                }

                foreach (DataRow row in dt.Rows)
                {
                    if (row.ItemArray.All(x => x == null || string.IsNullOrWhiteSpace(x.ToString())))
                        continue;

                    var newRow = cleanTable.NewRow();

                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        var colName = dt.Columns[i].ColumnName;

                        if (cleanTable.Columns.Contains(colName))
                        {
                            var valor = row[i]?.ToString() ?? "";
                            newRow[colName] = LimpiarTexto(valor);
                        }
                    }

                    cleanTable.Rows.Add(newRow);
                }

                cleanTable.AcceptChanges();
                return cleanTable;
            }

            private string LimpiarTexto(string valor)
            {
                if (string.IsNullOrEmpty(valor))
                    return "";

                valor = valor.Trim();
                valor = valor.Replace("\0", "");
                valor = valor.Replace("\t", " ");
                valor = valor.Replace("\r", "");
                valor = valor.Replace("\n", "");
                valor = new string(valor.Where(c => !char.IsControl(c) || c == ' ').ToArray());

                return valor;
            }
        }

        // =====================================================================
        //  CLASE BASE ABSTRACTA — Helpers compartidos entre Pagos y Extracto
        // =====================================================================

        /// <summary>
        /// Clase base con métodos helper compartidos entre PagosImportacionService y ExtractoImportacionService.
        /// Elimina la duplicación de ObtenerInt, ObtenerString, ObtenerDecimal, etc.
        /// </summary>
        public abstract class ImportacionServiceBase
        {
            protected List<RegistroError> erroresProcesamiento = new List<RegistroError>();

            #region Registro de Errores

            /// <summary>
            /// Registra un error de procesamiento con todos los detalles
            /// </summary>
            protected void RegistrarError(string tipoArchivo, string id, string motivo, string datos)
            {
                erroresProcesamiento.Add(new RegistroError
                {
                    TipoArchivo = tipoArchivo,
                    FilaId = id,
                    Motivo = motivo,
                    DatosOriginales = datos
                });
            }

            /// <summary>
            /// Genera un archivo CSV con los errores acumulados
            /// </summary>
            public static void GenerarReporteErroresCSV(string rutaArchivo, List<RegistroError> errores)
            {
                if (errores == null || errores.Count == 0) return;

                var csv = new StringBuilder();
                csv.AppendLine("Tipo;Factura/ID;Motivo;Datos de la Fila");

                foreach (var error in errores)
                {
                    // Escapar punto y coma en los datos para no romper el CSV
                    string datosEscapados = (error.DatosOriginales ?? "").Replace(";", ",");
                    string motivoEscapado = (error.Motivo ?? "").Replace(";", ",");
                    csv.AppendLine($"{error.TipoArchivo};{error.FilaId};{motivoEscapado};{datosEscapados}");
                }

                File.WriteAllText(rutaArchivo, csv.ToString(), Encoding.UTF8);
            }

            /// <summary>
            /// Genera el mensaje de resultado detallado
            /// </summary>
            protected string GenerarMensajeResultado(string tipo, ResultadoImportacion resultado)
            {
                var sb = new StringBuilder();
                sb.AppendLine($"Importación de {tipo} Completada ✅\n");
                sb.AppendLine($"Registros insertados: {resultado.RegistrosInsertados}");
                sb.AppendLine($"Registros duplicados: {resultado.RegistrosDuplicados}");
                sb.AppendLine($"Registros con error: {resultado.RegistrosConError}");

                if (resultado.Errores.Count > 0)
                {
                    sb.AppendLine($"\n📋 Puede ver los detalles de los errores guardando el reporte CSV.");
                }

                return sb.ToString();
            }

            #endregion

            #region Métodos Helper para extraer datos de DataRow

            /// <summary>
            /// Normaliza un nombre de columna para comparación flexible
            /// </summary>
            protected string Normalizar(string input)
            {
                if (input == null) return "";
                return input.Trim().ToUpper()
                    .Replace("Á", "A")
                    .Replace("É", "E")
                    .Replace("Í", "I")
                    .Replace("Ó", "O")
                    .Replace("Ú", "U")
                    .Replace(".", "")
                    .Replace("_", "")
                    .Replace("-", "")
                    .Replace(" ", "");
            }

            /// <summary>
            /// Busca una columna en el DataRow, probando múltiples nombres posibles con normalización
            /// </summary>
            protected string BuscarColumna(DataRow row, params string[] posiblesNombres)
            {
                var columnas = row.Table.Columns;

                foreach (var posible in posiblesNombres)
                {
                    string normalizadoBuscado = Normalizar(posible);

                    foreach (DataColumn col in columnas)
                    {
                        if (Normalizar(col.ColumnName) == normalizadoBuscado)
                            return col.ColumnName;
                    }
                }

                return null;
            }

            protected int ObtenerInt(DataRow row, params string[] nombresColumnas)
            {
                string col = BuscarColumna(row, nombresColumnas);
                if (col == null) return 0;

                var valor = row[col]?.ToString()?.Trim() ?? "0";
                return int.TryParse(valor, out int resultado) ? resultado : 0;
            }

            protected long ObtenerLong(DataRow row, params string[] nombresColumnas)
            {
                string col = BuscarColumna(row, nombresColumnas);
                if (col == null) return 0;

                var valor = row[col]?.ToString()?.Trim() ?? "0";
                return long.TryParse(valor, out long resultado) ? resultado : 0;
            }

            protected string ObtenerString(DataRow row, params string[] nombresColumnas)
            {
                string col = BuscarColumna(row, nombresColumnas);
                if (col == null) return "";

                return row[col]?.ToString()?.Trim() ?? "";
            }

            protected  decimal ObtenerDecimal(DataRow row, params string[] nombresColumnas)
            {
                foreach (var nombre in nombresColumnas)
                {
                    if (row.Table.Columns.Contains(nombre))
                    {
                        // 1. Limpiamos espacios, pero NO reemplazamos la coma manualmente
                        var valor = row[nombre]?.ToString()?.Trim() ?? "0";

                        // 2. Usamos CultureInfo.InvariantCulture porque detecta el "." como decimal 
                        // y entiende que la "," es un separador de miles.
                        if (decimal.TryParse(valor,
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out decimal resultado))
                        {
                            return resultado;
                        }
                    }
                }
                return 0;
            }




            protected string ObtenerValor(DataRow row, params string[] nombresColumnas)
            {
                return ObtenerString(row, nombresColumnas);
            }

            protected string ObtenerFechaString(DataRow row, params string[] posiblesNombres)
            {
                string col = BuscarColumna(row, posiblesNombres);
                if (col == null) return "";

                var valor = row[col]?.ToString()?.Trim();

                if (DateTime.TryParse(valor, out DateTime fecha))
                    return fecha.ToString("yyyy-MM-dd");

                return "";
            }

            protected DateTime ObtenerDateTime(DataRow row, params string[] nombresColumnas)
            {
                string col = BuscarColumna(row, nombresColumnas);
                if (col == null) return DateTime.MinValue;

                var valor = row[col]?.ToString()?.Trim();
                if (DateTime.TryParse(valor, out var resultado))
                    return resultado;

                if (double.TryParse(valor, out double excelDate) && excelDate > 0)
                    return DateTime.FromOADate(excelDate);

                return DateTime.MinValue;
            }

            #endregion
        }

        // =====================================================================
        //  SERVICIO DE IMPORTACIÓN — PAGOS (MATRIZ)
        // =====================================================================

        /// <summary>
        /// Servicio para importar datos de Pagos (Matriz) a la base de datos.
        /// Hereda helpers de ImportacionServiceBase.
        /// </summary>
        public class PagosImportacionService : ImportacionServiceBase, IImportacionService
        {
            private const string NombreTabla = "pagos";
            private List<string> ultimosRegistrosInsertados = new();

            public async Task<ResultadoImportacion> ImportarDatosAsync(DataTable datos)
            {
                return await Task.Run(() => ImportarDatos(datos));
            }

            private ResultadoImportacion ImportarDatos(DataTable datos)
            {
                var resultado = new ResultadoImportacion();
                ultimosRegistrosInsertados.Clear();
                erroresProcesamiento.Clear();

                try
                {
                    using (var conn = DatabaseService.ObtenerConexion())
                    {
                        foreach (DataRow row in datos.Rows)
                        {
                            try
                            {
                                if (InsertarFilaEnMatriz(row, conn))
                                {
                                    resultado.RegistrosInsertados++;
                                    string claveReversion = $"{ObtenerValor(row, "N° FACTURA", "N FACTURA", "Nro FACTURA")}|{ObtenerValor(row, "RUBRO", "COD. PAGO", "COD PAGO")}";
                                    ultimosRegistrosInsertados.Add(claveReversion);
                                }
                                else
                                {
                                    resultado.RegistrosDuplicados++;
                                }
                            }
                            catch (Exception ex)
                            {
                                resultado.RegistrosConError++;
                                System.Diagnostics.Debug.WriteLine($"Error al procesar fila de Matriz: {ex.Message}");
                            }
                        }
                    }

                    resultado.Exitoso = resultado.RegistrosConError == 0 && resultado.RegistrosInsertados > 0;
                    resultado.Errores = new List<RegistroError>(erroresProcesamiento);
                    resultado.Mensaje = GenerarMensajeResultado("Matriz", resultado);
                }
                catch (Exception ex)
                {
                    resultado.Exitoso = false;
                    resultado.Mensaje = $"Error Crítico durante la importación de Matriz: {ex.Message}";
                }

                return resultado;
            }

            private bool InsertarFilaEnMatriz(DataRow row, NpgsqlConnection conn)
            {
                var datos = ExtraerDatosMatriz(row);
                string identificador = datos.NroFactura ?? "S/N";
                string contenidoFila = string.Join("|", row.ItemArray);

                try
                {
                    // 1. Validar datos cruciales
                    if (string.IsNullOrWhiteSpace(datos.NroFactura) || datos.Nro <= 0 || string.IsNullOrWhiteSpace(datos.RefBancaria))
                    {
                        RegistrarError("MATRIZ", identificador, "Datos cruciales incompletos o Nro <= 0", contenidoFila);
                        return false;
                    }

                    // 2. Validar duplicados
                    string condicionDuplicado = "nro_factura = @nro_factura AND nro = @nro AND ref_bancaria = @ref_bancaria";
                    if (DatabaseService.ExisteRegistro(NombreTabla, condicionDuplicado,
                         ("@nro_factura", datos.NroFactura), ("@nro", datos.Nro), ("@ref_bancaria", datos.RefBancaria)))
                    {
                        RegistrarError("MATRIZ", identificador, "Registro DUPLICADO en base de datos", contenidoFila);
                        return false;
                    }

                    // 3. Intento de Inserción
                    const string queryInsert = @"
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

                    DatabaseService.EjecutarInsertEnTransaccion(conn, queryInsert,
                        ("@nro", datos.Nro),
                        ("@usuario", datos.Usuario),
                        ("@nro_factura", datos.NroFactura),
                        ("@fecha_factura", datos.FechaFactura),
                        ("@ref_bancaria", datos.RefBancaria),
                        ("@carnet", datos.Carnet),
                        ("@nombres", datos.Nombres),
                        ("@cod_pago", datos.CodPago),
                        ("@detalle", datos.Detalle),
                        ("@monto_total", datos.MontoTotal),
                        ("@objeto", datos.Objeto),
                        ("@volteos", datos.Volteos),
                        ("@monto_siscoin", datos.MontoSiscoin),
                        ("@monto_extracto", datos.MontoExtracto),
                        ("@diferencia_monto", datos.DiferenciaMonto),
                        ("@observacion", datos.Observacion)
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    RegistrarError("MATRIZ", identificador, $"ERROR TÉCNICO: {ex.Message}", contenidoFila);
                    return false;
                }
            }

            private DatosPago ExtraerDatosMatriz(DataRow row)
            {
                return new DatosPago
                {
                    Nro = ObtenerInt(row, "N°", "N", "NRO"),
                    Usuario = ObtenerString(row, "USUARIO"),
                    NroFactura = ObtenerString(row, "N° FACTURA", "N FACTURA", "NRO FACTURA", "FACTURA"),
                    FechaFactura = ObtenerFechaString(row, "FECHA FACTURA", "FECHA"),
                    RefBancaria = ObtenerString(row, "REF. BANCARIA", "REF BANCARIA", "REF_BANCARIA", "REFERENCIA"),
                    Carnet = ObtenerString(row, "CARNET", "CI"),
                    Nombres = ObtenerString(row, "NOMBRES", "NOMBRE"),
                    CodPago = ObtenerString(row, "RUBRO", "COD. PAGO", "COD PAGO", "COD_PAGO"),
                    Detalle = ObtenerString(row, "DETALLE", "DESCRIPCION"),
                    MontoTotal = ObtenerDecimal(row, "MONTO TOTAL"),
                    Objeto = ObtenerString(row, "OBJETO"),
                    Volteos = ObtenerDecimal(row, "VOLTEOS"),
                    MontoSiscoin = ObtenerDecimal(row, "MONTO SISCOIN", "MONTO SISCOIN "),
                    MontoExtracto = ObtenerDecimal(row, "MONTO EXTRACTO", "MONTO EXTRACTO "),
                    DiferenciaMonto = ObtenerDecimal(row, "DIFERENCIA MONTO", "DIFERENCIA"),
                    Observacion = ObtenerString(row, "OBSERVACION", "OBS.")
                };
            }

            /// <summary>
            /// Revierte la última importación de Matriz usando parámetros SQL (sin SQL injection)
            /// </summary>
            public bool RevertirUltimaImportacion()
            {
                if (ultimosRegistrosInsertados.Count == 0)
                {
                    return false;
                }

                try
                {
                    using (var conn = DatabaseService.ObtenerConexion())
                    {
                        int totalDeleted = 0;

                        for (int i = 0; i < ultimosRegistrosInsertados.Count; i++)
                        {
                            var partes = ultimosRegistrosInsertados[i].Split('|');
                            if (partes.Length < 2) continue;

                            string queryDelete = $"DELETE FROM {NombreTabla} WHERE nro_factura = @nro_factura AND cod_pago = @cod_pago";

                            using (var cmd = new NpgsqlCommand(queryDelete, conn))
                            {
                                cmd.Parameters.AddWithValue("@nro_factura", partes[0]);
                                cmd.Parameters.AddWithValue("@cod_pago", partes[1]);
                                totalDeleted += cmd.ExecuteNonQuery();
                            }
                        }

                        if (totalDeleted > 0)
                        {
                            ultimosRegistrosInsertados.Clear();
                            return true;
                        }
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al revertir Matriz: {ex.Message}");
                    return false;
                }
            }
        }

        // =====================================================================
        //  SERVICIO DE IMPORTACIÓN — EXTRACTO
        // =====================================================================

        /// <summary>
        /// Servicio para importar datos de Extracto a la base de datos.
        /// Hereda helpers de ImportacionServiceBase.
        /// </summary>
        public class ExtractoImportacionService : ImportacionServiceBase, IImportacionService
        {
            private const string NombreTabla = "extracto";
            private List<long> ultimosRegistrosInsertados = new();

            public async Task<ResultadoImportacion> ImportarDatosAsync(DataTable datos)
            {
                return await Task.Run(() => ImportarDatos(datos));
            }

            private ResultadoImportacion ImportarDatos(DataTable datos)
            {
                var resultado = new ResultadoImportacion();
                ultimosRegistrosInsertados.Clear();
                erroresProcesamiento.Clear();

                try
                {
                    using (var conn = DatabaseService.ObtenerConexion())
                    {
                        foreach (DataRow row in datos.Rows)
                        {
                            try
                            {
                                if (InsertarFilaEnExtracto(row, conn))
                                {
                                    resultado.RegistrosInsertados++;
                                    ultimosRegistrosInsertados.Add(ObtenerLong(row, "transaccion", "Transaccion", "TRANSACCION"));
                                }
                                else
                                {
                                    resultado.RegistrosDuplicados++;
                                }
                            }
                            catch (Exception ex)
                            {
                                resultado.RegistrosConError++;
                                System.Diagnostics.Debug.WriteLine($"Error al procesar fila de Extracto: {ex.Message}");
                            }
                        }
                    }

                    resultado.Exitoso = resultado.RegistrosConError == 0 && resultado.RegistrosInsertados > 0;
                    resultado.Errores = new List<RegistroError>(erroresProcesamiento);
                    resultado.Mensaje = GenerarMensajeResultado("Extracto", resultado);
                }
                catch (Exception ex)
                {
                    resultado.Exitoso = false;
                    resultado.Mensaje = $"Error Crítico durante la importación de Extracto: {ex.Message}";
                }

                return resultado;
            }

            private bool InsertarFilaEnExtracto(DataRow row, NpgsqlConnection conn)
            {
                var datos = ExtraerDatosExtracto(row);
                string identificador = $"Trans: {datos.Transaccion} - Cod: {datos.Codigo}";
                string contenidoFila = string.Join("|", row.ItemArray);

                try
                {
                    // 1. Validación de campos obligatorios
                    if (datos.Transaccion == 0 || datos.Codigo == 0)
                    {
                        RegistrarError("EXTRACTO", identificador, "Transacción o Código son 0 o inválidos", contenidoFila);
                        return false;
                    }

                    // 2. Validación de duplicados en la base de datos
                    if (DatabaseService.ExisteRegistro(NombreTabla,
                        "codigo = @codigo AND transaccion = @transaccion",
                        ("@codigo", datos.Codigo),
                        ("@transaccion", datos.Transaccion)))
                    {
                        RegistrarError("EXTRACTO", identificador, "Registro DUPLICADO (Ya existe en BD)", contenidoFila);
                        return false;
                    }

                    // 3. Inserción
                    const string queryInsert = @"
                    INSERT INTO extracto (codigo, fecha, transaccion, monto, sede, detalle)
                    VALUES (@codigo, @fecha, @transaccion, @monto, @sede, @detalle)";

                    DatabaseService.EjecutarInsertEnTransaccion(conn, queryInsert,
                        ("@codigo", datos.Codigo),
                        ("@fecha", datos.Fecha),
                        ("@transaccion", datos.Transaccion),
                        ("@monto", datos.Monto),
                        ("@sede", datos.Sede),
                        ("@detalle", datos.Detalle)
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    RegistrarError("EXTRACTO", identificador, $"Error técnico: {ex.Message}", contenidoFila);
                    return false;
                }
            }

            private DatosExtracto ExtraerDatosExtracto(DataRow row)
            {
                return new DatosExtracto
                {
                    Codigo = ObtenerInt(row, "codigo", "Codigo", "CODIGO"),
                    Fecha = ObtenerDateTime(row, "fecha", "Fecha", "FECHA"),
                    Transaccion = ObtenerLong(row, "transaccion", "Transaccion", "TRANSACCION", "ref_bancaria"),
                    Monto = ObtenerDecimal(row, "monto", "Monto", "MONTO"),
                    Sede = ObtenerString(row, "sede", "Sede", "SEDE", "depto"),
                    Detalle = ObtenerString(row, "detalle", "Detalle", "DETALLE")
                };
            }

            public bool RevertirUltimaImportacion()
            {
                if (ultimosRegistrosInsertados.Count == 0)
                {
                    return false;
                }

                try
                {
                    var ids = ultimosRegistrosInsertados.Cast<object>().ToList();
                    int rowsDeleted = DatabaseService.EjecutarDelete(NombreTabla, "transaccion", ids);

                    if (rowsDeleted > 0)
                    {
                        ultimosRegistrosInsertados.Clear();
                        return true;
                    }
                    return false;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al revertir Extracto: {ex.Message}");
                    return false;
                }
            }
        }

        // =====================================================================
        //  CLASES DTO (Data Transfer Objects)
        // =====================================================================

        /// <summary>
        /// DTO para datos de Pagos (Matriz)
        /// </summary>
        public class DatosPago
        {
            public int Nro { get; set; }
            public string Usuario { get; set; }
            public string NroFactura { get; set; }
            public string FechaFactura { get; set; }
            public string RefBancaria { get; set; }
            public string Carnet { get; set; }
            public string Nombres { get; set; }
            public string CodPago { get; set; }
            public string Detalle { get; set; }
            public decimal MontoTotal { get; set; }
            public string Objeto { get; set; }
            public decimal Volteos { get; set; }
            public decimal MontoSiscoin { get; set; }
            public decimal MontoExtracto { get; set; }
            public decimal DiferenciaMonto { get; set; }
            public string Observacion { get; set; }
        }

        /// <summary>
        /// DTO para datos de Extracto
        /// </summary>
        public class DatosExtracto
        {
            public int Codigo { get; set; }
            public DateTime Fecha { get; set; }
            public long Transaccion { get; set; }
            public decimal Monto { get; set; }
            public string Sede { get; set; }
            public string Detalle { get; set; }
        }

        #endregion
    }
}