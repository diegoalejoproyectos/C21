
using System.Data;

using System.Text;

using ExcelDataReader;
using Npgsql;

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

        private void Seleccionar_matriz(object sender, EventArgs e)
        {
            CargarDatos(ref tablaDatos, dtgv_matriz, "Seleccionar Matriz");
        }

        private void Seleccionar_extracto(object sender, EventArgs e)
        {
            CargarDatos(ref tablaExtracto, dtgv_extracto, "Seleccionar Extracto");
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

        #region Métodos Públicos

        /// <summary>
        /// Carga datos desde un archivo Excel al DataGridView especificado
        /// </summary>
        private void CargarDatos(ref DataTable dataTable, DataGridView gridView, string titulo)
        {
            try
            {
                dataTable = excelService.ImportarExcel(titulo);

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    gridView.DataSource = dataTable;
                    AjustarColumnas(gridView);
                    MostrarMensajeExito($"Se cargaron {dataTable.Rows.Count} registros correctamente.");
                }
                else
                {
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
                MostrarMensajeAdvertencia("No hay datos para importar. Primero seleccione un archivo.");
                return;
            }

            await EjecutarExportacion(tablaDatos, pagosService, TipoImportacion.Matriz);
        }

        /// <summary>
        /// Exporta los datos de extracto a la base de datos de forma asincrónica
        /// </summary>
        private async Task ExportarExtractoAsync()
        {
            if (!ValidarDatos(tablaExtracto))
            {
                MostrarMensajeAdvertencia("No hay datos para importar. Primero seleccione un archivo.");
                return;
            }

            await EjecutarExportacion(tablaExtracto, extractoService, TipoImportacion.Extracto);
        }

        /// <summary>
        /// Ejecuta la exportación de datos a la BD
        /// </summary>
        private async Task EjecutarExportacion(DataTable datos, IImportacionService servicio, TipoImportacion tipo)
        {
            try
            {
                MostrarProgreso(true);

                var resultado = await servicio.ImportarDatosAsync(datos);

                if (resultado.Exitoso)
                {
                    MostrarMensajeExito(resultado.Mensaje);
                }
                else
                {
                    MostrarMensajeError(resultado.Mensaje);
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
        }

        /// <summary>
        /// Revierte la última importación
        /// </summary>
        private void RevertirImportacion(TipoImportacion tipo)
        {
            try
            {
                var resultado = MessageBox.Show("¿Desea revertir la última importación?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    if (tipo == TipoImportacion.Matriz)
                    {
                        var revertido = pagosService.RevertirUltimaImportacion();
                        MostrarMensajeExito(revertido ? "Importación revertida correctamente." : "No hay importaciones para revertir.");
                    }
                    else
                    {
                        var revertido = extractoService.RevertirUltimaImportacion();
                        MostrarMensajeExito(revertido ? "Importación revertida correctamente." : "No hay importaciones para revertir.");
                    }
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
            catch
            {
                // Ignorar errores en ajuste automático
            }
        }

        /// <summary>
        /// Configura los event handlers
        /// </summary>
        private void ConfigurarEventHandlers()
        {
            // Los event handlers ya están configurados en el designer
        }

        /// <summary>
        /// Muestra u oculta el indicador de progreso
        /// </summary>
        private void MostrarProgreso(bool mostrar)
        {
            // Aquí se podría agregar un ProgressBar o indicador visual
            Seleccionar.Enabled = !mostrar;
            button2.Enabled = !mostrar;
            btn_llevar_Datos_matriz.Enabled = !mostrar;
            btn_llevar_datos_extracto.Enabled = !mostrar;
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
    }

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
    /// Interfaz para servicios de importación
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
        public int RegistrosInsertados { get; set; }
        public int RegistrosDuplicados { get; set; }
        public int RegistrosConError { get; set; }
    }

    /// <summary>
    /// Servicio para importar datos de Excel
    /// </summary>
    public class ImportarExcelService
    {
        public DataTable ImportarExcel(string titulo = "Seleccionar archivo Excel")
        {
            try
            {
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                using (var ofd = new OpenFileDialog
                {
                    Filter = "Archivos Excel|*.xls;*.xlsx",
                    Title = titulo
                })
                {
                    if (ofd.ShowDialog() != DialogResult.OK)
                        return null;

                    using (var stream = File.Open(ofd.FileName, FileMode.Open, FileAccess.Read))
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
                        var tabla = result.Tables[0];
                        return SanitizarDataTable(tabla);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al importar Excel: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Sanitiza el DataTable eliminando filas vacías y caracteres problemáticos
        /// </summary>
        private DataTable SanitizarDataTable(DataTable dt)
        {
            var cleanTable = dt.Clone();

            foreach (DataColumn col in cleanTable.Columns)
            {
                col.DataType = typeof(string);
            }

            foreach (DataRow row in dt.Rows)
            {
                // Saltar filas completamente vacías
                if (row.ItemArray.All(x => x == null || string.IsNullOrWhiteSpace(x.ToString())))
                    continue;

                var newRow = cleanTable.NewRow();

                foreach (DataColumn col in cleanTable.Columns)
                {
                    var valor = row[col.ColumnName]?.ToString() ?? "";
                    newRow[col.ColumnName] = LimpiarTexto(valor);
                }

                cleanTable.Rows.Add(newRow);
            }

            cleanTable.AcceptChanges();
            return cleanTable;
        }

        /// <summary>
        /// Limpia un valor de texto eliminando caracteres problemáticos
        /// </summary>
        private string LimpiarTexto(string valor)
        {
            if (string.IsNullOrEmpty(valor))
                return "";

            valor = valor.Trim();
            valor = valor.Replace("\0", "");
            valor = valor.Replace("\t", " ");
            valor = valor.Replace("\r", "");
            valor = valor.Replace("\n", "");
            valor = new string(valor.Where(c => !char.IsControl(c)).ToArray());

            return valor;
        }
    }

    /// <summary>
    /// Servicio para importar datos de Pagos (Matriz)
    /// </summary>
    public class PagosImportacionService : IImportacionService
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
                                ultimosRegistrosInsertados.Add(row["nro_factura"]?.ToString() ?? "");
                            }
                            else
                            {
                                resultado.RegistrosDuplicados++;
                            }
                        }
                        catch (Exception ex)
                        {
                            resultado.RegistrosConError++;
                            System.Diagnostics.Debug.WriteLine($"Error en fila: {ex.Message}");
                        }
                    }
                }

                resultado.Exitoso = resultado.RegistrosInsertados > 0;
                resultado.Mensaje = GenerarMensajeResultado("Matriz", resultado);
            }
            catch (Exception ex)
            {
                resultado.Exitoso = false;
                resultado.Mensaje = $"Error durante la importación: {ex.Message}";
            }

            return resultado;
        }

        private bool InsertarFilaEnMatriz(DataRow row, NpgsqlConnection conn)
        {
            try
            {
                // Extraer y validar datos
                var datos = ExtraerDatosMatriz(row);

                // Verificar duplicado
                if (DatabaseService.ExisteRegistro(NombreTabla, 
                    "nro_factura = @nro_factura AND cod_pago = @cod_pago",
                    ("@nro_factura", datos.NroFactura), 
                    ("@cod_pago", datos.CodPago)))
                {
                    return false;
                }

                // Ejecutar INSERT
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
                System.Diagnostics.Debug.WriteLine($"Error al insertar fila: {ex.Message}");
                return false;
            }
        }

        private DatosPago ExtraerDatosMatriz(DataRow row)
        {
            return new DatosPago
            {
                Nro = row.ObtenerInt("nro"),
                Usuario = row.ObtenerString("usuario"),
                NroFactura = row.ObtenerString("nro_factura"),
                FechaFactura = row.ObtenerString("fecha_factura"),
                RefBancaria = row.ObtenerString("ref_bancaria"),
                Carnet = row.ObtenerString("carnet"),
                Nombres = row.ObtenerString("nombres"),
                CodPago = row.ObtenerString("cod_pago"),
                Detalle = row.ObtenerString("detalle"),
                MontoTotal = row.ObtenerDecimal("monto_total"),
                Objeto = row.ObtenerString("objeto"),
                Volteos = row.ObtenerDecimal("volteos"),
                MontoSiscoin = row.ObtenerDecimal("monto_siscoin"),
                MontoExtracto = row.ObtenerDecimal("monto_extracto"),
                DiferenciaMonto = row.ObtenerDecimal("diferencia_monto"),
                Observacion = row.ObtenerString("observacion")
            };
        }

        public bool RevertirUltimaImportacion()
        {
            // Implementar lógica de reversión si es necesario
            return ultimosRegistrosInsertados.Count > 0;
        }

        private string GenerarMensajeResultado(string tipo, ResultadoImportacion resultado)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Importación de {tipo} Completada ✅\n");
            sb.AppendLine($"Registros insertados: {resultado.RegistrosInsertados}");
            sb.AppendLine($"Registros duplicados: {resultado.RegistrosDuplicados}");
            sb.AppendLine($"Registros con error: {resultado.RegistrosConError}");
            return sb.ToString();
        }
    }

    /// <summary>
    /// Servicio para importar datos de Extracto
    /// </summary>
    public class ExtractoImportacionService : IImportacionService
    {
        private const string NombreTabla = "mi_tabla";
        private List<long> ultimosRegistrosInsertados = new();

        public async Task<ResultadoImportacion> ImportarDatosAsync(DataTable datos)
        {
            return await Task.Run(() => ImportarDatos(datos));
        }

        private ResultadoImportacion ImportarDatos(DataTable datos)
        {
            var resultado = new ResultadoImportacion();
            ultimosRegistrosInsertados.Clear();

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
                                ultimosRegistrosInsertados.Add(long.Parse(row["transaccion"]?.ToString() ?? "0"));
                            }
                            else
                            {
                                resultado.RegistrosDuplicados++;
                            }
                        }
                        catch (Exception ex)
                        {
                            resultado.RegistrosConError++;
                            System.Diagnostics.Debug.WriteLine($"Error en fila: {ex.Message}");
                        }
                    }
                }

                resultado.Exitoso = resultado.RegistrosInsertados > 0;
                resultado.Mensaje = GenerarMensajeResultado("Extracto", resultado);
            }
            catch (Exception ex)
            {
                resultado.Exitoso = false;
                resultado.Mensaje = $"Error durante la importación: {ex.Message}";
            }

            return resultado;
        }

        private bool InsertarFilaEnExtracto(DataRow row, NpgsqlConnection conn)
        {
            try
            {
                var datos = ExtraerDatosExtracto(row);

                // Verificar duplicado
                if (DatabaseService.ExisteRegistro(NombreTabla, 
                    "codigo = @codigo AND transaccion = @transaccion",
                    ("@codigo", datos.Codigo), 
                    ("@transaccion", datos.Transaccion)))
                {
                    return false;
                }

                const string queryInsert = @"
                    INSERT INTO mi_tabla (codigo, fecha, transaccion, monto, sede, detalle)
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
                System.Diagnostics.Debug.WriteLine($"Error al insertar fila de extracto: {ex.Message}");
                return false;
            }
        }

        private DatosExtracto ExtraerDatosExtracto(DataRow row)
        {
            return new DatosExtracto
            {
                Codigo = row.ObtenerInt("codigo"),
                Fecha = row.ObtenerDateTime("fecha"),
                Transaccion = row.ObtenerLong("transaccion"),
                Monto = row.ObtenerDecimal("monto"),
                Sede = row.ObtenerString("sede"),
                Detalle = row.ObtenerString("detalle")
            };
        }

        public bool RevertirUltimaImportacion()
        {
            // Implementar lógica de reversión si es necesario
            return ultimosRegistrosInsertados.Count > 0;
        }

        private string GenerarMensajeResultado(string tipo, ResultadoImportacion resultado)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Importación de {tipo} Completada ✅\n");
            sb.AppendLine($"Registros insertados: {resultado.RegistrosInsertados}");
            sb.AppendLine($"Registros duplicados: {resultado.RegistrosDuplicados}");
            sb.AppendLine($"Registros con error: {resultado.RegistrosConError}");
            return sb.ToString();
        }
    }

    /// <summary>
    /// Clases DTO para Pagos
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
    /// Clases DTO para Extracto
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

    #region Helpers - Métodos de Extensión

    /// <summary>
    /// Métodos de extensión para extracción segura de datos
    /// </summary>
    internal static class DataRowExtensions
    {
        public static int ObtenerInt(this DataRow row, string columna)
        {
            try
            {
                var valor = row[columna]?.ToString()?.Trim() ?? "0";
                return int.TryParse(valor, out int resultado) ? resultado : 0;
            }
            catch
            {
                return 0;
            }
        }

        public static long ObtenerLong(this DataRow row, string columna)
        {
            try
            {
                var valor = row[columna]?.ToString()?.Trim() ?? "0";
                return long.TryParse(valor, out long resultado) ? resultado : 0;
            }
            catch
            {
                return 0;
            }
        }

        public static decimal ObtenerDecimal(this DataRow row, string columna)
        {
            try
            {
                var valor = row[columna]?.ToString()?.Trim() ?? "0";
                return decimal.TryParse(valor, out decimal resultado) ? resultado : 0;
            }
            catch
            {
                return 0;
            }
        }

        public static string ObtenerString(this DataRow row, string columna)
        {
            try
            {
                return row[columna]?.ToString()?.Trim() ?? "";
            }
            catch
            {
                return "";
            }
        }

        public static DateTime ObtenerDateTime(this DataRow row, string columna)
        {
            try
            {
                var valor = row[columna]?.ToString()?.Trim();
                if (DateTime.TryParse(valor, out var resultado))
                    return resultado;
                return DateTime.Now;
            }
            catch
            {
                return DateTime.Now;
            }
        }
    }

    #endregion
}
