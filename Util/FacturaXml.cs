using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using TravelXperience.Layers.Entities;
//using Wild_Rider.Layers.Entities;

namespace TravelXperience.Util
{
    public class FacturaXml
    {
        public string CrearXmlFactura(EncabezadoFactura pFacturaEncabezado)
        {
            // Crear el documento XML
            var xmlFactura = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("Factura",
                    new XElement("Encabezado",
                        new XElement("IdFactura", pFacturaEncabezado.IdFactura),
                        new XElement("FechaFactura", pFacturaEncabezado.Fecha.ToString("yyyy-MM-dd")),
                        new XElement("Cliente",
                            new XElement("Identificacion", pFacturaEncabezado.IdCliente)  // Cambié "Identificacion" a IdCliente para que coincida con tu BD
                        ),
                        new XElement("MetodoPago", pFacturaEncabezado.MetodoPago),  // Asumí que es "Tarjeta" o "Sinpe"
                        new XElement("NumeroPago", pFacturaEncabezado.NumeroPago)
                    ),
                    new XElement("Detalles",
                        // Iterar sobre los detalles de la factura
                        new XElement("Excursiones",
                            pFacturaEncabezado._ListaFacturaDetalle.ConvertAll(item =>
                                new XElement("Tiquete",
                                    new XElement("NoLinea", item.NoLinea),
                                    new XElement("IdTiquete", item.IdTiquete),
                                    new XElement("Cantidad", item.CantidadPersonas),
                                    new XElement("Precio", item.Precio.ToString("F2")),
                                    new XElement("DescuentoPorcentaje", item.DescuentoPorcentaje.ToString("F2")),
                                    new XElement("MontoVentaDolar", item.MontoVentaDolar.ToString("F2")),
                                    new XElement("Impuesto", item.Impuesto.ToString("F2")),
                                    new XElement("Total", ((item.CantidadPersonas * item.Precio) - (item.DescuentoPorcentaje / 100 * item.Precio) + item.Impuesto).ToString("F2"))
                                )
                            )
                        )
                    ),
                    new XElement("Totales",
                        new XElement("SubTotal", CalcularSubTotal(pFacturaEncabezado).ToString("F2")),
                        new XElement("ImpuestoTotal", CalcularImpuestoTotal(pFacturaEncabezado).ToString("F2")),
                        new XElement("GranTotal", CalcularGranTotal(pFacturaEncabezado).ToString("F2"))
                    )
                )
            );

            return xmlFactura.ToString();
        }

        public decimal CalcularSubTotal(EncabezadoFactura pFacturaEncabezado)
        {
            // Sumar los precios de todos los productos, aplicando cantidades y descuentos
            return pFacturaEncabezado._ListaFacturaDetalle.Sum(item =>
                (item.CantidadPersonas * item.Precio) - (item.DescuentoPorcentaje / 100 * item.Precio));
        }
        public decimal CalcularImpuestoTotal(EncabezadoFactura pFacturaEncabezado)
        {
            // Sumar los impuestos de todos los productos
            return pFacturaEncabezado._ListaFacturaDetalle.Sum(item => item.Impuesto);
        }

        public decimal CalcularGranTotal(EncabezadoFactura pFacturaEncabezado)
        {
            // Subtotal + ImpuestoTotal
            return CalcularSubTotal(pFacturaEncabezado) + CalcularImpuestoTotal(pFacturaEncabezado);
        }
    }
}
