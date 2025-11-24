using ClosedXML.Excel;
using WinFormsApp1.Models;

namespace WinFormsApp1.Reports
{
    public class ReporteExcelMasivo
    {
        public class ReporteIndividual
        {
            public int Codigo { get; set; }
            public List<ResumenPago> ResumenPagos { get; set; } = new();
            public List<DetallePago> DetallePagos { get; set; } = new();
            public List<DatosExtracto> DatosExtracto { get; set; } = new();
        }

        public List<ReporteIndividual> Reportes { get; private set; } = new();

        public void AgregarReporte(int codigo, List<ResumenPago> resumenPagos, List<DetallePago> detallePagos, List<DatosExtracto> datosExtracto)
        {
            Reportes.Add(new ReporteIndividual
            {
                Codigo = codigo,
                ResumenPagos = resumenPagos ?? new(),
                DetallePagos = detallePagos ?? new(),
                DatosExtracto = datosExtracto ?? new()
            });
        }

        public void GenerarExcel(string rutaArchivo)
        {
            using var wb = new XLWorkbook();

            foreach (var reporte in Reportes)
            {
                // 🔹 Cada reporte será una hoja en Excel
                var ws = wb.Worksheets.Add($"Reporte_{reporte.Codigo}");

                int fila = 1;

                // Encabezado
                ws.Cell(fila, 1).Value = $"Reporte C-21 N°: {reporte.Codigo}";
                ws.Range(fila, 1, fila, 5).Merge().Style
                    .Font.SetBold()
                    .Font.SetFontSize(14)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                fila += 2;

                // 🔹 Tabla Datos Extracto
                ws.Cell(fila, 1).Value = "Datos de Extracto";
                ws.Cell(fila, 1).Style.Font.SetBold();
                fila++;

                ws.Cell(fila, 1).Value = "Fecha";
                ws.Cell(fila, 2).Value = "Sede";
                ws.Cell(fila, 3).Value = "Detalle";
                ws.Cell(fila, 4).Value = "Transacción";
                ws.Cell(fila, 5).Value = "Monto";

                ws.Range(fila, 1, fila, 5).Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.LightGray);
                fila++;

                foreach (var item in reporte.DatosExtracto)
                {
                    ws.Cell(fila, 1).Value = item.fecha;
                    ws.Cell(fila, 2).Value = item.Sede;
                    ws.Cell(fila, 3).Value = item.Detalle;
                    ws.Cell(fila, 4).Value = item.Transaccion;
                    ws.Cell(fila, 5).Value = item.Monto;
                    fila++;
                }

                fila += 2;

                // 🔹 Tabla ResumenPagos
                ws.Cell(fila, 1).Value = "RUBROS";
                ws.Cell(fila, 1).Style.Font.SetBold();
                fila++;

                ws.Cell(fila, 1).Value = "Código Pago";
                ws.Cell(fila, 2).Value = "Monto Total";
                ws.Range(fila, 1, fila, 2).Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.LightGray);
                fila++;

                foreach (var item in reporte.ResumenPagos)
                {
                    ws.Cell(fila, 1).Value = item.CodPago;
                    ws.Cell(fila, 2).Value = item.TotalMonto;
                    fila++;
                }

                fila += 2;

                // 🔹 Tabla DetallePagos
                ws.Cell(fila, 1).Value = "Detalle de Emisión de Facturas";
                ws.Cell(fila, 1).Style.Font.SetBold();
                fila++;

                string[] headers = new[]
                {
                    "Usuario","Nro","Nro Factura","Fecha Factura","Ref Bancaria","Carnet",
                    "Nombres","Cod Pago","Detalle","Monto Total","Objeto","Volteos",
                    "Monto Siscoin","Monto Extracto","Diferencia Monto","Observación"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(fila, i + 1).Value = headers[i];
                    ws.Cell(fila, i + 1).Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.LightGray);
                }
                fila++;

                foreach (var item in reporte.DetallePagos)
                {
                    int col = 1;
                    ws.Cell(fila, col++).Value = item.Usuario;
                    ws.Cell(fila, col++).Value = item.Nro;
                    ws.Cell(fila, col++).Value = item.NroFactura;
                    ws.Cell(fila, col++).Value = item.FechaFactura;
                    ws.Cell(fila, col++).Value = item.RefBancaria;
                    ws.Cell(fila, col++).Value = item.Carnet;
                    ws.Cell(fila, col++).Value = item.Nombres;
                    ws.Cell(fila, col++).Value = item.CodPago;
                    ws.Cell(fila, col++).Value = item.Detalle;
                    ws.Cell(fila, col++).Value = item.MontoTotal;
                    ws.Cell(fila, col++).Value = item.Objeto;
                    ws.Cell(fila, col++).Value = item.Volteos;
                    ws.Cell(fila, col++).Value = item.MontoSiscoin;
                    ws.Cell(fila, col++).Value = item.MontoExtracto;
                    ws.Cell(fila, col++).Value = item.DiferenciaMonto;
                    ws.Cell(fila, col++).Value = item.Observacion;
                    fila++;
                }

                ws.Columns().AdjustToContents();
            }

            wb.SaveAs(rutaArchivo);
        }
    }
}
