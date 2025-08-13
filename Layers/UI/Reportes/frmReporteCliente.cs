using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using log4net;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TravelXperience.Extensions;
using TravelXperience.Interfaces.BLL;
using TravelXperience.Layers.BLL;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.UI.Reportes
{
    public partial class frmReporteCliente : Form
    {
        private static readonly ILog _myLogControlEventos = log4net.LogManager.GetLogger("MyControlEventos");
        public frmReporteCliente()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            IBLLCliente bllCliente = new BLLCliente();

            List<Cliente> lista = null;
            try
            {
                lista = bllCliente.GetAllClientes();

                // Retorno elementos?

                // Ordenado
                lista = lista.OrderBy(x => x.Identificacion).ToList();

                //// Logo
                //Bitmap logoBitmap = new Bitmap(Properties.Resources.smalllogo, 200, 200);
                //byte[] logoBytes;
                //MemoryStream memory = new MemoryStream();
                //logoBitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Png);
                //logoBytes = memory.ToArray();



                // Obligatorio la licencia Community
                QuestPDF.Settings.License = LicenseType.Community;

                Document.Create(document =>
                {
                    document.Page(page =>
                    {

                        page.Size(PageSizes.Letter);
                        page.Margin(2, QuestPDF.Infrastructure.Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.Margin(30);

                        // Encabezado de página
                        page.Header().Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().AlignLeft().Text("TravelXperience S.A.").Bold().FontSize(50).Bold().FontColor("#2058b3");
                                //row.ConstantItem(100).AlignRight().Height(100).Image(logoBytes);
                                col.Item().AlignLeft().Text($"Fecha: {DateTime.Now} ").FontSize(9);
                                col.Item().LineHorizontal(1f);

                            });

                        });

                        // Página
                        page.Content().PaddingVertical(10).Column(col1 =>
                        {
                            // Titulo del reporte
                            col1.Item().AlignCenter().Text("Reporte de Clientes").FontSize(14).Bold();
                            col1.Item().Text("");
                            col1.Item().LineHorizontal(0.5f);

                            col1.Item().Table(tabla =>
                            {
                                tabla.ColumnsDefinition(columns =>
                                {

                                    // Define cuantas columnas 
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);


                                });

                                // Define encabezado
                                tabla.Header(header =>
                                {
                                    header.Cell().Background("#4666FF")
                                    .Padding(2).AlignCenter().Text("Identificacion").FontColor("#fff");

                                    header.Cell().Background("#4666FF")
                                    .Padding(2).AlignCenter().Text("Nombre").FontColor("#fff");

                                    header.Cell().Background("#4666FF")
                                    .Padding(2).AlignCenter().Text("Apellido1").FontColor("#fff");

                                    header.Cell().Background("#4666FF")
                                   .Padding(2).AlignCenter().Text("Apellido2").FontColor("#fff");

                                    header.Cell().Background("#4666FF")
                                   .Padding(2).AlignCenter().Text("Sexo").FontColor("#fff");

                                    header.Cell().Background("#4666FF")
                                   .Padding(2).AlignCenter().Text("Telefono").FontColor("#fff");

                                    header.Cell().Background("#4666FF")
                                  .Padding(2).AlignCenter().Text("Correo").FontColor("#fff");

                                    header.Cell().Background("#4666FF")
                                    .Padding(2).AlignCenter().Text("Direccion").FontColor("#fff");

                                    header.Cell().Background("#4666FF")
                                    .Padding(2).AlignCenter().Text("IdProvincia").FontColor("#fff");

                                    header.Cell().Background("#4666FF")
                                   .Padding(2).AlignCenter().Text("Fotografia").FontColor("#fff");


                                });

                                //Agregar espacio
                                //tabla.Cell().Text(" ");                                
                                //int bodega = lista[0].IdBodega;
                                //bool firstTime = true;
                                // recorrer la lista
                                foreach (var item in lista)
                                {
                                    // Agrupamiento
                                    //if (bodega != item.IdBodega || firstTime == true) {
                                    //   bodega = item.IdBodega;
                                    //  tabla.Cell().ColumnSpan(6).Text($"Bodega No {bodega.ToString()}").BackgroundColor("#4666FF").FontColor("#fff").Bold();
                                    //  firstTime = false;
                                    // 

                                    // Column 1 
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                    .Padding(2).Text(item.Identificacion).FontSize(10);

                                    // Column 2
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                    .Padding(2).AlignLeft().Text(item.Nombre);

                                    // Column 3
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                   .Padding(2).AlignLeft().Text(item.Apellido1);

                                    // Column 4                                        
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                    .Padding(2).AlignRight().Text(item.Apellido2).FontSize(10);

                                    // Column 5                                        
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                    .Padding(2).AlignRight().Text(item.Sexo).FontSize(10);


                                    // Column 6
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                    .Padding(2).AlignRight().Text(item.Telefono.ToString()).FontSize(10);

                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                   .Padding(2).Text(item.Correo).FontSize(10);

                                    // Column 2
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                    .Padding(2).AlignLeft().Text(item.Direccion);

                                    // Column 4                                        
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                    .Padding(2).AlignRight().Text(item.IdProvincia.ToString()).FontSize(10);

                                    // Column 3
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                   .Padding(2).Image(item.Fotografia);


                                }

                            });


                            //  col1.Item().AlignRight().Text("Total " + lista.Sum(f => f.ca * f.Precio).ToString("###,###.00")).FontSize(12).Bold();
                        });

                        // Pie de página
                        page.Footer()
                        .AlignRight()
                        .Text(txt =>
                        {
                            txt.Span("Página ").FontSize(10);
                            txt.CurrentPageNumber().FontSize(10);
                            txt.Span(" de ").FontSize(10);
                            txt.TotalPages().FontSize(10);
                        });
                    });
                }).GeneratePdfAndShow();

            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
