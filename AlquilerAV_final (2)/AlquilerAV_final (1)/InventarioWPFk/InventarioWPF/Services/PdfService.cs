using InventarioWPF.DTO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public class PdfService : IPdfService
    {
        private const string Empresa = "AudioVisual Catracho S. de R.L.";

        public PdfService()
        {
            // Usamos QuestPDF con la licencia Community, gratuita para estudiantes
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public Task GenerarComprobanteAsync(AlquilerDto a, string ruta)
        {
            return Task.Run(() =>
            {
                Document.Create(doc =>
                {
                    doc.Page(page =>
                    {
                        page.Size(PageSizes.Letter);
                        page.Margin(40);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header().Column(col =>
                        {
                            col.Item().Text(Empresa).FontSize(16).Bold();
                            col.Item().Text("Tegucigalpa, Honduras");
                            col.Item().Text($"COMPROBANTE DE ALQUILER No. {a.Id}").FontSize(13).Bold();
                        });

                        page.Content().PaddingVertical(10).Column(col =>
                        {
                            col.Spacing(6);
                            col.Item().Text($"Cliente: {a.Cliente}");
                            col.Item().Text($"DNI/RTN: {a.ClienteIdentificacion}    Teléfono: {a.ClienteTelefono}");
                            col.Item().Text($"Entrega: {a.FechaEntrega:dd/MM/yyyy}    Devolución: {a.FechaDevolucionPrevista:dd/MM/yyyy}    Días: {a.DiasFacturables}");
                            col.Item().Text($"Estado: {a.Estado}");

                            col.Item().PaddingTop(10).Table(t =>
                            {
                                t.ColumnsDefinition(c =>
                                {
                                    c.ConstantColumn(70);
                                    c.RelativeColumn();
                                    c.ConstantColumn(50);
                                    c.ConstantColumn(60);
                                    c.ConstantColumn(80);
                                    c.ConstantColumn(90);
                                });
                                t.Header(h =>
                                {
                                    h.Cell().Text("Código").Bold();
                                    h.Cell().Text("Equipo").Bold();
                                    h.Cell().Text("Cant.").Bold();
                                    h.Cell().Text("Devuelto").Bold();
                                    h.Cell().Text("Tarifa").Bold();
                                    h.Cell().Text("Subtotal").Bold();
                                });
                                foreach (var d in a.Detalles)
                                {
                                    t.Cell().Text(d.Codigo);
                                    t.Cell().Text(d.Equipo);
                                    t.Cell().Text(d.Cantidad.ToString());
                                    t.Cell().Text(d.CantidadDevuelta.ToString());
                                    t.Cell().Text($"L {d.TarifaDiaria:N2}");
                                    t.Cell().Text($"L {d.Subtotal:N2}");
                                }
                            });

                            if (a.Recargos.Count > 0)
                            {
                                col.Item().PaddingTop(10).Text("Recargos por retraso (20% de la tarifa por día y unidad)").Bold();
                                foreach (var r in a.Recargos)
                                {
                                    col.Item().Text($"{r.Fecha:dd/MM/yyyy}  {r.Equipo}: {r.DiasRetraso} días x 20% x L {r.TarifaDiaria:N2} x {r.Cantidad} = L {r.Recargo:N2}");
                                }
                            }

                            col.Item().PaddingTop(10).AlignRight().Text($"Importe: L {a.TotalBase:N2}");
                            col.Item().AlignRight().Text($"Recargos: L {a.TotalRecargos:N2}");
                            col.Item().AlignRight().Text($"TOTAL: L {a.Total:N2}").FontSize(13).Bold();

                            col.Item().PaddingTop(20).Text("Este comprobante no es una factura fiscal.").FontSize(8).Italic();
                        });

                        page.Footer().AlignCenter().Text($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(8);
                    });
                }).GeneratePdf(ruta);
            });
        }

        public Task GenerarReporteIngresosAsync(DateTime desde, DateTime hasta, IReadOnlyList<AlquilerDto> alquileres, string ruta)
        {
            return Task.Run(() =>
            {
                Document.Create(doc =>
                {
                    doc.Page(page =>
                    {
                        page.Size(PageSizes.Letter);
                        page.Margin(40);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header().Column(col =>
                        {
                            col.Item().Text(Empresa).FontSize(16).Bold();
                            col.Item().Text("REPORTE DE INGRESOS").FontSize(13).Bold();
                            col.Item().Text($"Del {desde:dd/MM/yyyy} al {hasta:dd/MM/yyyy}");
                        });

                        page.Content().PaddingVertical(10).Column(col =>
                        {
                            col.Spacing(6);

                            if (alquileres.Count == 0)
                            {
                                col.Item().Text("No hay alquileres en este período.");
                                return;
                            }

                            col.Item().Table(t =>
                            {
                                t.ColumnsDefinition(c =>
                                {
                                    c.ConstantColumn(40);
                                    c.ConstantColumn(70);
                                    c.RelativeColumn();
                                    c.ConstantColumn(60);
                                    c.ConstantColumn(80);
                                    c.ConstantColumn(70);
                                    c.ConstantColumn(80);
                                });
                                t.Header(h =>
                                {
                                    h.Cell().Text("No.").Bold();
                                    h.Cell().Text("Entrega").Bold();
                                    h.Cell().Text("Cliente").Bold();
                                    h.Cell().Text("Estado").Bold();
                                    h.Cell().Text("Importe").Bold();
                                    h.Cell().Text("Recargos").Bold();
                                    h.Cell().Text("Total").Bold();
                                });
                                foreach (var a in alquileres)
                                {
                                    t.Cell().Text(a.Id.ToString());
                                    t.Cell().Text(a.FechaEntrega.ToString("dd/MM/yyyy"));
                                    t.Cell().Text(a.Cliente);
                                    t.Cell().Text(a.Estado);
                                    t.Cell().Text($"L {a.TotalBase:N2}");
                                    t.Cell().Text($"L {a.TotalRecargos:N2}");
                                    t.Cell().Text($"L {a.Total:N2}");
                                }
                            });

                            col.Item().PaddingTop(10).AlignRight().Text($"Alquileres: {alquileres.Count}");
                            col.Item().AlignRight().Text($"Importe: L {alquileres.Sum(a => a.TotalBase):N2}");
                            col.Item().AlignRight().Text($"Recargos: L {alquileres.Sum(a => a.TotalRecargos):N2}");
                            col.Item().AlignRight().Text($"TOTAL INGRESOS: L {alquileres.Sum(a => a.Total):N2}").FontSize(13).Bold();
                        });

                        page.Footer().AlignCenter().Text($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(8);
                    });
                }).GeneratePdf(ruta);
            });
        }
    }
}
