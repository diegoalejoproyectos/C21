using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WinFormsApp1.Models;

namespace WinFormsApp1.Reports
{
    public class ReportePagosMultiple : IDocument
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

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);

                // 🔹 Estilo de texto por defecto en gris medio
                page.DefaultTextStyle(x => x.FontSize(8).FontColor("#555555"));

                page.Content().Column(col =>
                {
                    foreach (var reporte in Reportes)
                    {
                        col.Item().Element(ComposeReporte(reporte));
                        col.Item().PageBreak();
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Página ").FontColor("#555555");
                    x.CurrentPageNumber().FontColor("#555555");
                    x.Span(" de ").FontColor("#555555");
                    x.TotalPages().FontColor("#555555");
                });
            });
        }

        private static Action<IContainer> ComposeReporte(ReporteIndividual reporte)
        {
            return container => container.Column(col =>
            {
                // 🔹 Encabezado en gris oscuro
                col.Item().Text($"Reporte C-21 N°: {reporte.Codigo}")
                    .SemiBold().FontSize(13).AlignCenter().FontColor("#444444");

                col.Item().Height(3);

                // Sección: Extracto y Resumen
                col.Item().Row(row =>
                {
                    row.ConstantItem(280).Column(col =>
                    {
                        col.Item().Text("Datos De Extracto")
                           .FontSize(8)
                           .Bold()
                           .AlignCenter()
                           .FontColor("#444444");

                        col.Item().PaddingTop(3).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(60);   // Fecha
                                columns.RelativeColumn(1);    // Sede
                                columns.RelativeColumn(2);    // Detalle
                                columns.RelativeColumn(2);    // Transacción
                                columns.RelativeColumn(2);    // Monto
                            });

                            table.Header(header =>
                            {
                                void AddHeaderCell(string text) =>
                                    header.Cell().Border(1).Padding(3).Text(text).Bold().FontColor("#333333");

                                AddHeaderCell("Fecha");
                                AddHeaderCell("Sede");
                                AddHeaderCell("Detalle");
                                AddHeaderCell("Transacción");
                                AddHeaderCell("Monto");
                            });

                            foreach (var item in reporte.DatosExtracto)
                            {
                                string fecha = DateTime.TryParse(item.fecha, out var f)
                                    ? f.ToString("dd/MM/yyyy")
                                    : "";

                                table.Cell().Border(0.5f).Padding(2).Text(fecha);
                                table.Cell().Border(0.5f).Padding(2).Text(item.Sede);
                                table.Cell().Border(0.5f).Padding(2).Text(item.Detalle).FontSize(5);
                                table.Cell().Border(0.5f).Padding(2).Text(item.Transaccion.ToString());
                                table.Cell().Border(0.5f).Padding(2).Text(item.Monto.ToString("N2")).FontSize(7);
                            }
                        });
                    });

                    row.ConstantItem(220).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                        });

                        table.Cell()
                            .Border(0)
                            .Padding(5)
                            .Text("")
                            .Bold()
                            .FontSize(12)
                            .AlignCenter()
                            .FontColor("#555555");
                    });

                    row.ConstantItem(250).Column(col =>
                    {
                        col.Item().Text("RUBROS")
                            .FontSize(8)
                            .Bold()
                            .AlignCenter()
                            .FontColor("#444444");

                        col.Item().PaddingTop(3).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Border(1).Padding(2).Text("Código Pago").Bold().FontColor("#333333");
                                header.Cell().Border(1).Padding(2).Text("Monto Total").Bold().FontColor("#333333");
                            });

                            foreach (var item in reporte.ResumenPagos)
                            {
                                table.Cell().Border(0.5f).Padding(1).Text(item.CodPago);
                                table.Cell().Border(0.5f).Padding(1).Text(item.TotalMonto.ToString("N2"));
                            }
                        });
                    });
                });

                col.Item().Height(5);

                col.Item().Text("Detalle de Emisión de Facturas")
                    .SemiBold().FontSize(12).AlignCenter().FontColor("#444444");

                col.Item().Extend().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1); // Usuario
                        columns.RelativeColumn(0.5f); // Nro
                        columns.RelativeColumn(1); // Nro Factura
                        columns.RelativeColumn(1); // Fecha Factura
                        columns.RelativeColumn(1); // Ref Bancaria
                        columns.RelativeColumn(1); // Carnet
                        columns.RelativeColumn(2); // Nombres
                        columns.RelativeColumn(1); // Cod Pago
                        columns.RelativeColumn(2); // Detalle
                        columns.RelativeColumn(1); // Monto Total
                        columns.RelativeColumn(2); // Objeto
                        columns.RelativeColumn(1); // Volteos
                        columns.RelativeColumn(1); // Monto Siscoin
                        columns.RelativeColumn(1); // Monto Extracto
                        columns.RelativeColumn(1); // Diferencia Monto
                        columns.RelativeColumn(1); // Observación
                    });

                    table.Header(header =>
                    {
                        void AddHeaderCell(string text) =>
                            header.Cell().Border(1).Padding(2).Text(text).Bold().FontColor("#333333");

                        AddHeaderCell("Usuario");
                        AddHeaderCell("Nro");
                        AddHeaderCell("Nro Factura");
                        AddHeaderCell("Fecha Factura");
                        AddHeaderCell("Ref Bancaria");
                        AddHeaderCell("Carnet");
                        AddHeaderCell("Nombres");
                        AddHeaderCell("Cod Pago");
                        AddHeaderCell("Detalle");
                        AddHeaderCell("Monto Total");
                        AddHeaderCell("Objeto");
                        AddHeaderCell("Volteos");
                        AddHeaderCell("Monto Siscoin");
                        AddHeaderCell("Monto Extracto");
                        AddHeaderCell("Diferencia Monto");
                        AddHeaderCell("Observación");
                    });

                    foreach (var item in reporte.DetallePagos)
                    {
                        void AddCell(string value, int fontSize = 7) =>
                            table.Cell().Border(0.5f).Padding(1).Text(value ?? "")
                                .FontSize(fontSize).FontColor("#555555");

                        AddCell(item.Usuario, 6);
                        AddCell(item.Nro);
                        AddCell(item.NroFactura);
                        AddCell(item.FechaFactura);
                        AddCell(item.RefBancaria, 6);
                        AddCell(item.Carnet);
                        AddCell(item.Nombres, 5);
                        AddCell(item.CodPago);
                        AddCell(item.Detalle, 5);
                        AddCell(item.MontoTotal);
                        AddCell(item.Objeto, 5);
                        AddCell(item.Volteos, 6);
                        AddCell(item.MontoSiscoin);
                        AddCell(item.MontoExtracto);
                        AddCell(item.DiferenciaMonto);
                        AddCell(item.Observacion, 6);
                    }
                });
            });
        }
    }
}
