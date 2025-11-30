using ExcelDataReader;
using Npgsql;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

public class ImportacionDeExcel
{
    public DataTable ImportarExcel()
    {
        try
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using (OpenFileDialog ofd = new OpenFileDialog()
            {
                Filter = "Archivos Excel|*.xls;*.xlsx",
                Title = "Seleccionar archivo Excel"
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

                    DataSet result = reader.AsDataSet(config);
                    DataTable tabla = result.Tables[0];

                    // LIMPIAR Y SANITIZAR
                    tabla = SanitizarDataTable(tabla);

                    return tabla;
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al importar Excel: " + ex.Message);
            return null;
        }
    }

    private DataTable SanitizarDataTable(DataTable dt)
    {
        // Crear nueva tabla con copia segura
        DataTable cleanTable = dt.Clone();

        // Convertir todas las columnas a string para evitar errores de conversión
        foreach (DataColumn col in cleanTable.Columns)
        {
            col.DataType = typeof(string);
        }

        foreach (DataRow row in dt.Rows)
        {
            // Revisar si toda la fila está vacía
            bool filaVacia = row.ItemArray.All(x =>
                x == null ||
                string.IsNullOrWhiteSpace(x.ToString()));

            if (filaVacia) continue;

            DataRow newRow = cleanTable.NewRow();

            foreach (DataColumn col in cleanTable.Columns)
            {
                string valor = row[col.ColumnName]?.ToString() ?? "";

                // SANITIZAR TEXTO
                valor = valor.Trim();
                valor = valor.Replace("\0", "");      // Eliminar caracteres nulos
                valor = valor.Replace("\t", " ");     // Normalizar tabs
                valor = valor.Replace("\r", "");
                valor = valor.Replace("\n", "");

                // Opcional: eliminar caracteres no imprimibles
                valor = new string(valor.Where(c => !char.IsControl(c)).ToArray());

                // Evitar errores por celdas corruptas
                if (string.IsNullOrWhiteSpace(valor))
                    valor = "";

                newRow[col.ColumnName] = valor;
            }

            cleanTable.Rows.Add(newRow);
        }

        cleanTable.AcceptChanges();
        return cleanTable;
    }

}
