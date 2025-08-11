using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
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
using TravelXperience.Interfaces.DAL;
using TravelXperience.Layers.BLL;
using TravelXperience.Layers.DAL;
using TravelXperience.Layers.Entities;
using TravelXperience.Layers.Entities.DTO;
using TravelXperience.Layers.UI.Busqueda;
using TravelXperience.Util;

namespace TravelXperience.Layers.UI.Procesos
{
    public partial class frmProcesoFacturacion : Form
    {

        private static readonly ILog _MyLogControlEventos = log4net.LogManager.GetLogger("MyControlEventos");
        private Cliente _Cliente = null;
        private Point puntoAnterior = Point.Empty;
        private bool estaDibujando = false;
        private Bitmap bmp;
        private Graphics g;
        private Byte[] firma = null;
        private EncabezadoFactura _EncabezadoFactura = null;

        public frmProcesoFacturacion()
        {
            InitializeComponent();
        }

        private void CargarDatos()
        {
            IBLLFactura _BLLFactura = new BLLFactura();
            IBLLTipoPago _IBLLTipoPago = new BLLTipoPago();
            IBLLUsuario _IBLLUsuario = new BLLUsuario();
            cmbTarjeta.DataSource = _IBLLTipoPago.GetAllTipoPago();
            cmbTarjeta.ValueMember = "IdTipoPago";
            cmbTarjeta.DisplayMember = "DescripcionTipoPago";

            var vendedores = _IBLLUsuario.GetAllLogin().ToList();
            if (vendedores.Count == 0)
            {
                MessageBox.Show("No hay vendedores registrados en la base de datos.");
                return; // salir para no romper
            }

            cmbDescuento.Items.Clear();
            cmbDescuento.Items.Add("0%");
            cmbDescuento.Items.Add("5%");
            cmbDescuento.Items.Add("10%");
            cmbDescuento.Items.Add("15%");
            cmbDescuento.SelectedIndex = 0; // Valor por defecto

            cmbVendedor.DataSource = vendedores;
            cmbVendedor.ValueMember = "NombreUsuario";
            cmbVendedor.DisplayMember = "Nombre";
            var num = _BLLFactura.GetNextNumeroFactura();
            this.txtNumeroFactura.Text = num.ToString();
            CargarPrecioDolartxt();
           // CargarPrecioDolar();
        }

        private void CargarPrecioDolartxt()
        {
            ServiceBCCR services = new ServiceBCCR();
            DateTime date = DateTime.Today;
            var dolar = services.GetDolar(date, date, "318");
            lblPrecioDolar.Text = dolar.FirstOrDefault().Monto.ToString();
        }
        private decimal CargarPrecioDolar()
        {
            ServiceBCCR services = new ServiceBCCR();
            DateTime date = DateTime.Today;
            var dolar = services.GetDolar(date, date, "318");
            lblPrecioDolar.Text = dolar.FirstOrDefault().Monto.ToString();
            return (decimal)dolar.FirstOrDefault().Monto;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void frmProcesoFacturacion_Load(object sender, EventArgs e)
        {
            try
            {
                CargarDatos();
                bmp = new Bitmap(pnlFirma.Width, pnlFirma.Height);
                g = Graphics.FromImage(bmp);
                g.Clear(System.Drawing.Color.White);
            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripBtnNuevo_Click(object sender, EventArgs e)
        {
            IBLLFactura _BLLFactura = new BLLFactura();

            try
            {
                _Cliente = null;
                this.txtClienteId.Text = "";
                this.txtImpuesto.Text = "";
                this.mskNoTarjeta.Text = "";
                this.txtSubtotal.Text = "";
                this.txtTotal.Text = "";
                this.txtNumeroFactura.Text = "";
                this.cmbTarjeta.SelectedIndex = 0;
                this.cmbVendedor.SelectedIndex = 0;
                this.mskNoTarjeta.Text = "";
                this.mskNoTarjeta.Text = "";
                mskNoTarjeta.Focus();
                _EncabezadoFactura = null;
                this.dgvDetalleFactura.Rows.Clear();
                // Mostar Numero de factura
                int numeroFactura = _BLLFactura.GetCurrentNumeroFactura();
                this.txtNumeroFactura.Text = numeroFactura.ToString();
            }
            catch (Exception er)
            {
                string msg = "";

                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void toolStripBtnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            ImageUtils imageUtils = new ImageUtils();
            IBLLCliente _BLLCliente = new BLLCliente();
            try
            {
                erpError.Clear();

                if (string.IsNullOrEmpty(this.txtClienteId.Text))
                {
                    MessageBox.Show("Ingrese el numero de identificacion del Cliente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (!string.IsNullOrEmpty(this.txtClienteId.Text))
                {
                    _Cliente = _BLLCliente.GetClienteByIdentificacion(this.txtClienteId.Text);
                }
                if (_Cliente == null)
                {
                    MessageBox.Show("No existe el Cliente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                this.txtNombreCliente.Text = _Cliente.ToString();
                this.txtClienteId.Text = _Cliente.Identificacion;

               // FacturaXml facturaXml = new FacturaXml();
                //// falta esto
                ////public XmlDocument XmlFactura { get; set; }
                ////public byte[] FirmaCliente { get; set; }
                ////if (oOrdenTrabajo.FirmaCliente != null)
                ////{
                ////    // Asumiendo que tienes un objeto con la propiedad FirmaCliente
                ////    using (MemoryStream ms = new MemoryStream(oOrdenTrabajo.FirmaCliente))
                ////    {
                ////        picFirma.Image = System.Drawing.Image.FromStream(ms);

                ////    }
                ////}
                //   var xml = facturaXml.CrearXmlFactura(_EncabezadoFactura);

                _EncabezadoFactura = new EncabezadoFactura
                {
                    IdFactura = int.Parse(txtNumeroFactura.Text),
                    IdCliente = _Cliente.Identificacion,
                    IdUsuario = Convert.ToString(cmbVendedor.SelectedValue),
                    Fecha = DateTime.Now,
                    IdTipoPago = (int)cmbTarjeta.SelectedValue,
                    NumeroPago = mskNoTarjeta.Text,
                    _ListaFacturaDetalle = new List<DetalleFactura>()
                };

            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private Byte[] CrearReportePDF(EncabezadoFactura pFacturaEncabezado)
        {
            IBLLCliente bLLCliente = new BLLCliente();
            Cliente cliente = bLLCliente.GetClienteByIdentificacion(pFacturaEncabezado.IdCliente);
            decimal granTotal = 0, subTotal = 0, impuestoTotal = 0, total = 0;

            // Obtener el precio del dólar
            decimal precioDolar = CargarPrecioDolar();

            // Crear imagen QuickResponse
            System.Drawing.Image qrImage = QuickResponse.QuickResponseGenerador(pFacturaEncabezado.IdFactura.ToString(), 53);
            // Convertir la imagen en un arreglo de bytes
            MemoryStream ms = new MemoryStream();
            qrImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            ms.Position = 0;

            // Configuración de la licencia de QuestPDF
            QuestPDF.Settings.License = LicenseType.Community;

            using (var pdfStream = new MemoryStream())
            {
                Document.Create(document =>
                {
                    document.Page(page =>
                    {
                        page.Size(PageSizes.Letter);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.Margin(30);

                        page.Header().Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().AlignLeft().Text("TravelXperience S.A ").Bold().FontSize(14).Bold();
                                col.Item().AlignLeft().Text($"Fecha: {DateTime.Now} ").FontSize(9);
                                col.Item().LineHorizontal(1f);
                            });
                        });

                        page.Content().PaddingVertical(10).Column(col1 =>
                        {
                            // Título del reporte
                            col1.Item().AlignLeft().Text($"Factura No {pFacturaEncabezado.IdFactura}").FontSize(14).Bold();
                            col1.Item().AlignLeft().Text($"Fecha: {pFacturaEncabezado.Fecha} ").FontSize(10);
                            col1.Item().AlignLeft().Text($"Cliente: {cliente.Identificacion.Trim()} - {cliente.Nombre.Trim()} {cliente.Apellido1.Trim()}").FontSize(10);
                            col1.Item().AlignLeft().Text($"No Tarjeta: {pFacturaEncabezado.NumeroPago}").FontSize(10);

                            col1.Item().LineHorizontal(0.5f);
                            col1.Item().Text("");

                            col1.Item().Table(tabla =>
                            {
                                tabla.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2); // Código del Producto
                                    columns.RelativeColumn(2); // Descripción
                                    columns.RelativeColumn(2); // Cantidad
                                    columns.RelativeColumn(2); // Precio
                                    columns.RelativeColumn(2); // Precio en Dólares
                                    columns.RelativeColumn(2); // Impuesto
                                    columns.RelativeColumn(2); // Total
                                });

                                // Encabezado de la tabla
                                tabla.Header(header =>
                                {
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Código Del Producto").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Descripcion").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Cantidad").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Precio").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Precio en Dólares").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Impuesto").FontColor("#fff");
                                    header.Cell().Background("#4666FF").Padding(2).AlignCenter().Text("Total").FontColor("#fff");
                                });

                                // Detalles de la factura
                                foreach (var item in pFacturaEncabezado._ListaFacturaDetalle)
                                {
                                    decimal precioDolares = item.Precio / precioDolar;
                                    total = (item.CantidadPersonas * item.Precio) + item.Impuesto;

                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").Padding(2).Text(item.IdTiquete.ToString()).FontSize(10);
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").Padding(2).AlignLeft().Text(item.DescuentoPorcentaje.ToString());
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").Padding(2).AlignRight().Text(item.CantidadPersonas.ToString()).FontSize(10);
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").Padding(2).AlignRight().Text(item.Precio.ToString("##,###,###.00")).FontSize(10);
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").Padding(2).AlignRight().Text(precioDolares.ToString("##,###,###.00")).FontSize(10);
                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").Padding(2).AlignRight().Text(item.Impuesto.ToString("##,###,###.00")).FontSize(10);

                                    tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9").Padding(2).AlignRight().Text(total.ToString("##,###,###.00")).FontSize(10);

                                    subTotal += (item.CantidadPersonas * item.Precio);
                                    granTotal += total;
                                    impuestoTotal += item.Impuesto;
                                }
                            });

                            // Totales en colones y dólares
                            col1.Item().AlignRight().Row(row =>
                            {
                                row.RelativeItem().Text("SubTotal:").FontSize(10).Bold();
                                row.RelativeItem().AlignRight().Text(subTotal.ToString("###,###.00")).FontSize(10).Bold();
                                row.RelativeItem().AlignRight().Text($"({(subTotal / precioDolar).ToString("###,###.00")} USD)").FontSize(10).Italic();
                            });

                            col1.Item().AlignRight().Row(row =>
                            {
                                row.RelativeItem().Text("Impuesto:").FontSize(10).Bold();
                                row.RelativeItem().AlignRight().Text(impuestoTotal.ToString("###,###.00")).FontSize(10).Bold();
                                row.RelativeItem().AlignRight().Text($"({(impuestoTotal / precioDolar).ToString("###,###.00")} USD)").FontSize(10).Italic();
                            });

                            col1.Item().AlignRight().Row(row =>
                            {
                                row.RelativeItem().Text("Total:").FontSize(10).Bold();
                                row.RelativeItem().AlignRight().Text(granTotal.ToString("###,###.00")).FontSize(10).Bold();
                                row.RelativeItem().AlignRight().Text($"({(granTotal / precioDolar).ToString("###,###.00")} USD)").FontSize(10).Italic();
                            });

                            col1.Item().Row(row1 =>
                            {
                                row1.ConstantItem(90).Image(ms.ToArray());
                            });
                        });

                        page.Footer().AlignRight().Text(txt =>
                        {
                            txt.Span("Página ").FontSize(10);
                            txt.CurrentPageNumber().FontSize(10);
                            txt.Span(" de ").FontSize(10);
                            txt.TotalPages().FontSize(10);
                        });
                    });
                }).GeneratePdf(pdfStream); // Generar el PDF en el MemoryStream

                return pdfStream.ToArray(); // Devolver los bytes del PDF
            }
        }
        private Tiquete GuardarTiqueteTemporal()
        {
            IBLLTiquete bllTiquete = new BLLTiquete();
            Tiquete t = new Tiquete
            {
                IdExcursion = int.Parse(txtIdExcursion.Text),
                Estado = true,
                Precio = decimal.Parse(txtPrecioExcursion.Text)
            };
            return bllTiquete.SaveTiquete(t);
        }

        private decimal ObtenerDescuento()
        {
            string val = cmbDescuento.SelectedItem.ToString().Replace("%", "");
            return decimal.Parse(val);
        }

        private decimal ObtenerDescuentoSeleccionado()
        {
            try
            {
                var txt = cmbDescuento.SelectedItem?.ToString() ?? "0%";
                if (txt.EndsWith("%")) txt = txt.Replace("%", "");
                return decimal.Parse(txt);
            }
            catch { return 0m; }
        }


        private void btnGuardarFirma_Click(object sender, EventArgs e)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                picFirma.Image = bmp;
                firma = ms.ToArray();
            }
            MessageBox.Show("Firma guardada exitosamente");
        }

        private void btnReiniciarFirma_Click(object sender, EventArgs e)
        {
            g.Clear(System.Drawing.Color.White);
            pnlFirma.Invalidate();
        }

        private void pnlFirma_MouseDown(object sender, MouseEventArgs e)
        {
            estaDibujando = true;
            puntoAnterior = e.Location;
        }

        private void pnlFirma_MouseUp(object sender, MouseEventArgs e)
        {
            estaDibujando = false;
            puntoAnterior = Point.Empty;
        }

        private void pnlFirma_MouseMove(object sender, MouseEventArgs e)
        {
            if (estaDibujando)
            {
                using (Pen pen = new Pen(System.Drawing.Color.Black, 2))
                {
                    g.DrawLine(pen, puntoAnterior, e.Location);
                }
                puntoAnterior = e.Location;

                pnlFirma.Invalidate();
            }
        }

        private void pnlFirma_Paint(object sender, PaintEventArgs e)
        {
          e.Graphics.DrawImage(bmp, 0, 0);
        }

        private void btnBuscarExcursion_Click(object sender, EventArgs e)
        {
            frmFiltroExcursion ofrmFiltroExcursion = new frmFiltroExcursion();
            ExcursionDTO oExcursion = null;
            try
            {
                ofrmFiltroExcursion.ShowDialog();

                if (ofrmFiltroExcursion.DialogResult == DialogResult.OK)
                {
                    oExcursion = ofrmFiltroExcursion._Excursion;
                    this.txtDescripcioExcursion.Text = oExcursion.Descripcion;
                    this.txtIdExcursion.Text = oExcursion.IdExcursion.ToString();
                    this.txtPrecioExcursion.Text = oExcursion.Precio.ToString("F2");
                    this.txtExistenciaExcursion.Text = oExcursion.CantidadAsientos.ToString();
                   // this.mskCantidad.Focus();
                }
            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                erpError.Clear();

                if (_EncabezadoFactura == null)
                {
                    MessageBox.Show("Debe seleccionar primero el cliente.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtIdExcursion.Text))
                {
                    MessageBox.Show("Debe seleccionar una excursión.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idExcursion = int.Parse(txtIdExcursion.Text);
                int cantidad = (int)nudCantidadPersonas.Value;
                if (cantidad <= 0)
                {
                    erpError.SetError(nudCantidadPersonas, "La cantidad debe ser mayor a cero");
                    return;
                }

                IBLLExcursion _BLLExcursion = new BLLExcursion();
                // Verificar disponibilidad: AvabilitySeat debe devolver la excursión con cantidad actualizada o lanzar excepción si no hay cupo
                Excursion excDispon = _BLLExcursion.AvabilitySeat(idExcursion, cantidad); // Debes implementar este método en BLL

                // Si AvabilitySeat retorna null o lanza excepción, manejar arriba
                // Guardar Tiquete (se recomienda que Save devuelva el id)
                IBLLTiquete bllTiquete = new BLLTiquete();
                Tiquete nuevoTiquete = new Tiquete
                {
                    IdExcursion = idExcursion,
                    Estado = true,
                    Precio = decimal.Parse(txtPrecioExcursion.Text)
                };

                // Guardar el tiquete y recibir el objeto completo
                Tiquete tiqueteGuardado = bllTiquete.SaveTiquete(nuevoTiquete);

                // Obtener el Id generado
                int idTiqueteGenerado = tiqueteGuardado.IdTiquete;
                // Implementa Save en BLL/DAL (retorna Id)

                // Obtener IVA actual
                IBLLIva bllIva = new BLLIva();
                Iva iva = bllIva.GetAllIva().FirstOrDefault();
                decimal porcIva = iva?.Porcentaje ?? 0m;

                // Crear detalle
                DetalleFactura detalle = new DetalleFactura
                {
                    NoLinea = _EncabezadoFactura._ListaFacturaDetalle.Count == 0 ? 1 : _EncabezadoFactura._ListaFacturaDetalle.Max(d => d.NoLinea) + 1,
                    IdFactura = _EncabezadoFactura.IdFactura,
                    IdTiquete = idTiqueteGenerado,
                    CantidadPersonas = cantidad,
                    Precio = decimal.Parse(txtPrecioExcursion.Text),
                    DescuentoPorcentaje = ObtenerDescuentoSeleccionado(),
                };

                // Calculos
                detalle.Impuesto = (porcIva / 100m) * detalle.Precio * detalle.CantidadPersonas;
                decimal precioTotalLinea = detalle.CantidadPersonas * detalle.Precio;
                decimal montoDescuento = (detalle.DescuentoPorcentaje / 100m) * precioTotalLinea;
                // Monto venta en dolar (unitario * cantidad) / tipoCambio
                decimal tipoCambio = CargarPrecioDolar();
                detalle.MontoVentaDolar = (precioTotalLinea - montoDescuento + detalle.Impuesto) / tipoCambio;

                // Añadir al encabezado y al grid
                _EncabezadoFactura._ListaFacturaDetalle.Add(detalle);

                dgvDetalleFactura.Rows.Add(new object[]
                {
                detalle.NoLinea,
                idExcursion,
                txtDescripcioExcursion.Text,
                detalle.CantidadPersonas,
                detalle.Precio.ToString("F2"),
                (precioTotalLinea - montoDescuento + detalle.Impuesto).ToString("F2")
                });

                // Actualizar totales en UI
                txtSubtotal.Text = _EncabezadoFactura.GetSubTotal().ToString("F2");
                txtImpuesto.Text = _EncabezadoFactura.GetImpuesto().ToString("F2");
                txtTotal.Text = (_EncabezadoFactura.GetSubTotal() + _EncabezadoFactura.GetImpuesto()).ToString("F2");

                // Limpiar campos de excursion para siguiente inserción
                txtIdExcursion.Text = "";
                txtDescripcioExcursion.Text = "";
                txtPrecioExcursion.Text = "";
                txtExistenciaExcursion.Text = "";
                nudCantidadPersonas.Value = 1;
                txtIdExcursion.Focus();
            }
            catch (Exception er)
            {
                _MyLogControlEventos.ErrorFormat("Error {0}", "".ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Error al agregar detalle: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //IBLLIva _BLLIva = new BLLIva();
            //IBLLExcursion _BLLExcursion = new BLLExcursion();
            //DetalleFactura oDetalleFactura = new DetalleFactura();
            //Iva _Iva = _BLLIva.GetAllIva().FirstOrDefault();
            //try
            //{
            //    erpError.Clear();

            //    if (_EncabezadoFactura == null)
            //    {
            //        MessageBox.Show("Debe agregar los datos del encabezado de la factura para continuar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    // Validar que el Producto ya no se haya agregado
            //    if (_EncabezadoFactura._ListaFacturaDetalle.Count > 0)
            //    {
            //        // Si ya se agrego no permitir agregarlo nuevamente
            //        if (_EncabezadoFactura._ListaFacturaDetalle.FindAll(p => p.Tiquete.IdExcursion == double.Parse(txtIdExcursion.Text)).Count > 0)
            //        {
            //            MessageBox.Show("El producto ya fue agregado previamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //            return;
            //        }
            //    }

            //    if (string.IsNullOrEmpty(this.txtExistenciaExcursion.Text))
            //    {
            //        txtCantidad.Focus();
            //        erpError.SetError(txtCantidad, "Debe ingresar la cantidad de asientos");
            //        return;
            //    }


            //    if (double.Parse(this.txtCantidad.Text) <= 0)
            //    {
            //        txtCantidad.Focus();
            //        erpError.SetError(txtCantidad, "La cantidad debe ser mayor a CERO");
            //        return;
            //    }

            //    // Valida que exista disponibilidad en el Inventario
            //    Excursion oExcursion= _BLLExcursion.AvabilitySeat(int.Parse(this.txtIdExcursion.Text),
            //                                                              double.Parse(this.txtCantidad.Text));
            //    // Vuelve a mostrar Existencia.
            //    this.txtCantidad.Text = oExcursion.CantidadAsientos.ToString();



            //    oDetalleFactura.IdTiquete = int.Parse(this.txtIdTiquete.Text);
            //    oDetalleFactura.CantidadPersonas = (int)nudCantidadPersonas.Value;
            //    oDetalleFactura.Precio = decimal.Parse(this.txtPrecioExcursion.Text);
            //    oDetalleFactura.MontoVentaDolar = 0;
            //    oDetalleFactura.IdFactura = _EncabezadoFactura.IdFactura;
            //    // Calcular el Impuesto
            //    oDetalleFactura.Impuesto = ((decimal)_Iva.Porcentaje / 100) * (decimal)oDetalleFactura.Precio * oDetalleFactura.CantidadPersonas;
            //    // Enumerar la secuencia
            //    oDetalleFactura.NoLinea = _EncabezadoFactura._ListaFacturaDetalle.Count == 0 ?
            //                                     1 : _EncabezadoFactura._ListaFacturaDetalle.Max(p => p.NoLinea) + 1;
            //    // Agregar
            //    _EncabezadoFactura.AddDetalle(oDetalleFactura);

            //    string[] lineaFactura = {oDetalleFactura.NoLinea.ToString(),
            //                             this.txtIdTiquete.Text,
            //                             oDetalleFactura.CantidadPersonas.ToString(),
            //                             oDetalleFactura.Precio.ToString(),
            //                             (oDetalleFactura.CantidadPersonas * oDetalleFactura.Precio).ToString()
            //                             };

            //    this.dgvDetalleFactura.Rows.Add(lineaFactura);

            //    this.txtSubtotal.Text = _EncabezadoFactura.GetSubTotal().ToString();
            //    this.txtImpuesto.Text = oDetalleFactura.Impuesto.ToString();
            //    this.txtTotal.Text = (_EncabezadoFactura.GetSubTotal() + _EncabezadoFactura.GetImpuesto()).ToString();

            //    this.txtExistenciaExcursion.Text = "";
            //    this.txtCantidad.Text = "";
            //    this.txtDescripcioExcursion.Text = "";
            //    txtIdExcursion.Focus();
            //}
            //catch (Exception er)
            //{
            //    string msg = "";
            //    _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
            //    MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            //}


        }

        private void toolStripBtnFacturar_Click(object sender, EventArgs e)
        {
                    try
        {
            if (_Cliente == null)
            {
                MessageBox.Show("Debe seleccionar un cliente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_EncabezadoFactura == null || _EncabezadoFactura._ListaFacturaDetalle.Count == 0)
            {
                MessageBox.Show("No hay items en la factura", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // completar encabezado: firma, numero de tarjeta, tipo pago
            _EncabezadoFactura.NumeroPago = mskNoTarjeta.Text;
            _EncabezadoFactura.IdTipoPago = (int)cmbTarjeta.SelectedValue;
            _EncabezadoFactura.IdUsuario = Convert.ToString(cmbVendedor.SelectedValue);
            _EncabezadoFactura.Fecha = DateTime.Now;
            if (firma != null)
                _EncabezadoFactura.FirmaCliente = firma;

            // Generar XML (se asume que FacturaXml usa la lista de detalles del encabezado)
            FacturaXml facturaXml = new FacturaXml();
            _EncabezadoFactura.XmlFactura = facturaXml.CrearXmlFactura(_EncabezadoFactura);

            // Guardar factura (encabezado + detalles) en DB; SaveFactura debe encargarse de:
            // - Insertar encabezado (usp_INSERT_FacturaEncabezado)
            // - Insertar cada FacturaDetalle (usp_INSERT_FacturaDetalle)
            // - (Opcional) Actualizar disponibilidad de excursión o marcar tiquetes como vendidos
            IBLLFactura bllFactura = new BLLFactura();
            _EncabezadoFactura = bllFactura.SaveFactura(_EncabezadoFactura); // Debes implementar SaveFactura

            if (_EncabezadoFactura == null)
            {
                MessageBox.Show("Error al guardar la factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Generar PDF
            var pdf = CrearReportePDF(_EncabezadoFactura); // Usa tu método existente

            // Enviar correo con pdf y xml adjuntos
            IBLLCliente bllCliente = new BLLCliente();
            var cliente = bllCliente.GetClienteByIdentificacion(_EncabezadoFactura.IdCliente);
            EnviarCorreo enviarCorreo = new EnviarCorreo();
            enviarCorreo.EnviarCorreoConAdjuntos(
                $"Factura del cliente : {cliente.Nombre}",
                "Gracias por su compra y preferirnos",
                cliente.Correo,
                pdf, $"Factura_{_EncabezadoFactura.IdFactura}.pdf",
                _EncabezadoFactura.XmlFactura, $"Factura{_EncabezadoFactura.IdFactura}.xml"
            );

            MessageBox.Show("Facturado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Reiniciar formulario para nueva factura
            toolStripBtnNuevo_Click(null, null);
        }
        catch (Exception er)
        {
            _MyLogControlEventos.ErrorFormat("Error {0}", "".ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Error al facturar: " + er.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            //IBLLFactura _BLLFactura = new BLLFactura();
            //EnviarCorreo enviarCorreo = new EnviarCorreo();
            //IBLLCliente _BLLCliente = new BLLCliente();
            //FacturaXml facturaXml = new FacturaXml();

            //try
            //{
            //    if (_Cliente == null)
            //    {
            //        MessageBox.Show("Debe Seleccionar un Cliente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        this.txtClienteId.Focus();
            //        return;
            //    }

            //    if (_EncabezadoFactura == null)
            //    {
            //        MessageBox.Show("No hay datos por facturar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }
            //    if (_EncabezadoFactura._ListaFacturaDetalle.Count == 0)
            //    {
            //        MessageBox.Show("No hay items en la factura ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    toolStripBtnFacturar.Enabled = false;
            //    _EncabezadoFactura = _BLLFactura.SaveFactura(_EncabezadoFactura);

            //    if (_EncabezadoFactura != null)
            //    {
            //        var pdf = CrearReportePDF(_EncabezadoFactura);
            //        var xml = facturaXml.CrearXmlFactura(_EncabezadoFactura);
            //        var cliente = _BLLCliente.GetClienteByIdentificacion(_EncabezadoFactura.IdCliente);
            //        enviarCorreo.EnviarCorreoConAdjuntos($"Factura del cliente : {cliente.Nombre}", "Gracias por su compra y preferirnos",
            //                cliente.Correo, pdf, $"Factura : {_EncabezadoFactura.IdFactura}", xml, $"Factura{_EncabezadoFactura.IdFactura}.xml");
            //        MessageBox.Show("Facturado Correcatamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        CargarDatos();
            //    }
            //    if (_EncabezadoFactura == null)
            //        MessageBox.Show("Error al crear factura!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    else
            //        toolStripBtnNuevo_Click(null, null);


            //}
            //catch (Exception er)
            //{
            //    string msg = "";
            //    _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
            //    MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            //}
            //finally
            //{

            //    toolStripBtnFacturar.Enabled = true;
            //}
        }
    }
}
