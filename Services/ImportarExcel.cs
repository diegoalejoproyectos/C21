using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using ExcelDataReader;

public class ImportacionDeExcel
{
    public DataTable ImportarExcel()
    {
        // Habilita soporte para codificación (necesario para algunos archivos Excel)
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

        // Crear el cuadro de diálogo para seleccionar archivo
        using (OpenFileDialog ofd = new OpenFileDialog()
        {
            Filter = "Archivos Excel|*.xls;*.xlsx",
            Title = "Seleccionar archivo Excel"
        })
        {
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Abrir el archivo seleccionado
                using (var stream = File.Open(ofd.FileName, FileMode.Open, FileAccess.Read))
                {
                    // Crear el lector de Excel
                    using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        // Configuración: usar la primera fila como encabezado
                        var config = new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                            {
                                UseHeaderRow = true
                            }
                        };

                        // Leer el dataset completo
                        DataSet result = reader.AsDataSet(config);

                        // Retorna la primera hoja como DataTable
                        return result.Tables[0];
                    }
                }
            }
        }

        // Si el usuario cancela o no selecciona nada
        return null;
    }
}
