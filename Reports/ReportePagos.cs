using QuestPDF.Infrastructure;

using QuestPDF.Fluent;
using QuestPDF.Helpers;

using WinFormsApp1.Models;

namespace WinFormsApp1.Reports
{
    public class ReportePagos : IDocument
    {
        private readonly List<ResumenPago> _resumenPagos;
        private readonly List<DetallePago> _detallePagos;

        public ReportePagos(List<ResumenPago> resumenPagos, List<DetallePago> detallePagos)
        {
            _resumenPagos = resumenPagos;
            _detallePagos = detallePagos;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(20);
                page.Size(PageSizes.A4.Landscape());
                page.DefaultTextStyle(x => x.FontSize(8));

                page.Header()
                    .Text("Reporte de Pagos")
                    .SemiBold()
                    .FontSize(20)
                    .FontColor(Colors.Blue.Darken2);

                page.Content().Column(col =>
                {
                    col.Item().Text("Resumen de Pagos").SemiBold();
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });
                        table.Header(header =>
                        {
                            header.Cell().Text("Código Pago").Bold();
                            header.Cell().Text("Monto Total").Bold();
                        });
                        foreach (var item in _resumenPagos)
                        {
                            table.Cell().Text(item.CodPago);
                            table.Cell().Text(item.TotalMonto.ToString("N2"));
                        }
                    });

                    col.Item().PageBreak();

                    
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Página ");
                    x.CurrentPageNumber();
                    x.Span(" de ");
                    x.TotalPages();
                });
            });
        }
    }
}