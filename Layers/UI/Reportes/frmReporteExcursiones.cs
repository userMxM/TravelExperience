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
    public partial class frmReporteExcursiones : Form
    {
        public frmReporteExcursiones()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Formulario para la generación de reportes de excursiones en formato PDF.
        /// Permite generar reportes de excursiones dentro de un rango de fechas específico
        /// con información detallada y formato profesional.
        /// </summary>
        private void btnReporte_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime fechaInicio = dtpInicio.Value.Date;
                DateTime fechaFin = dtpFin.Value.Date;

                IBLLReporte bllReporte = new BLLReporte();
                var lista = bllReporte.GetExcursionesPorRango(fechaInicio, fechaFin);

                if (!lista.Any())
                {
                    MessageBox.Show("No hay excursiones en el rango seleccionado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                                col.Item().AlignLeft().Text("Reporte de Excursiones").Bold().FontSize(20).FontColor("#2058b3");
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
                                    columns.RelativeColumn(1); // IdExcursion
                                    columns.RelativeColumn(2); // Descripcion
                                    columns.RelativeColumn(1); // FechaSalida
                                    columns.RelativeColumn(1); // FechaRegreso
                                    columns.RelativeColumn(1); // Autobus
                                    columns.RelativeColumn(1); // Precio
                                });

                                // Encabezado
                                tabla.Header(header =>
                                {
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("ID").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Descripción").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Salida").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Regreso").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Autobús").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Precio").FontColor("#fff");
                                });

                                foreach (var item in lista)
                                {
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").AlignCenter().Text(item.IdExcursion);
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").Text(item.Descripcion);
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").AlignCenter().Text(item.FechaSalida.ToShortDateString());
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").AlignCenter().Text(item.FechaRegreso.ToShortDateString());
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").Text(item.Autobus);
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").AlignRight().Text(item.Precio.ToString("N2"));
                                }
                            });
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

        private void frmReporteExcursiones_Load(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
