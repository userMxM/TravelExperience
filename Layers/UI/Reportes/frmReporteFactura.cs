using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TravelXperience.Interfaces.BLL;
using TravelXperience.Layers.BLL;

namespace TravelXperience.Layers.UI.Reportes
{
    public partial class frmReporteFactura : Form
    {
        public frmReporteFactura()
        {
            InitializeComponent();
        }

        private void frmReporteFactura_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el botón de generar reporte.
        /// Obtiene las facturas dentro del rango de fechas especificado y genera
        /// un reporte PDF con la información financiera correspondiente.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnReporte_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime fechaInicio = dtpInicio.Value.Date;
                DateTime fechaFin = dtpFin.Value.Date;

                IBLLReporte bllReporte = new BLLReporte();
                var lista = bllReporte.GetFacturasPorRango(fechaInicio, fechaFin);

                if (!lista.Any())
                {
                    MessageBox.Show("No hay facturas en el rango seleccionado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Logo
                Bitmap logoBitmap = new Bitmap(Properties.Resources.LogoTX, 200, 200);
                byte[] logoBytes;
                MemoryStream memory = new MemoryStream();
                logoBitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Png);
                logoBytes = memory.ToArray();

                QuestPDF.Settings.License = LicenseType.Community;

                Document.Create(document =>
                {
                    document.Page(page =>
                    {
                        page.Size(PageSizes.Letter);
                        page.Margin(2, QuestPDF.Infrastructure.Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.Margin(30);

                        // Encabezado
                        page.Header().Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().AlignLeft().Text("Reporte de Facturas").Bold().FontSize(20).FontColor("#2058b3");
                                row.ConstantItem(100).AlignRight().Height(100).Image(logoBytes);
                                col.Item().AlignLeft().Text($"Fecha: {DateTime.Now}").FontSize(9);
                                col.Item().LineHorizontal(1f);
                            });
                        
                        });

                        // Contenido
                        page.Content().PaddingVertical(10).Column(col1 =>
                        {
                            col1.Item().Table(tabla =>
                            {
                                tabla.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(1); // Factura
                                    columns.RelativeColumn(2); // Cliente
                                    columns.RelativeColumn(1); // Fecha
                                    columns.RelativeColumn(1); // SubTotal
                                    columns.RelativeColumn(1); // Impuesto
                                    columns.RelativeColumn(1); // Total
                                });

                                // Encabezado
                                tabla.Header(header =>
                                {
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Factura").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Cliente").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Fecha").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("SubTotal").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Impuesto").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Total").FontColor("#fff");
                                });

                                foreach (var item in lista)
                                {
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").AlignCenter().Text(item.IdFactura);
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").Text(item.Cliente);
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").AlignCenter().Text(item.Fecha.ToShortDateString());
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").AlignRight().Text(item.SubTotal.ToString("N2"));
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").AlignRight().Text(item.Impuesto.ToString("N2"));
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").AlignRight().Text(item.Total.ToString("N2"));
                                }
                            });

                            col1.Item().AlignRight().Text($"TOTAL GENERAL: {lista.Sum(x => x.Total).ToString("N2")}").FontSize(12).Bold();
                        });

                        // Pie
                        page.Footer().AlignRight().Text(txt =>
                        {
                            txt.Span("Página ").FontSize(10);
                            txt.CurrentPageNumber().FontSize(10);
                            txt.Span(" de ").FontSize(10);
                            txt.TotalPages().FontSize(10);
                        });
                    });
                }).GeneratePdfAndShow();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generando reporte: " + ex.Message);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
