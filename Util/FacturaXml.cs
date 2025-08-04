using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
//using Wild_Rider.Layers.Entities;

namespace TravelXperience.Util
{
    public class FacturaXml
    {
        //public string CrearXmlFactura(EncabezadoFactura pFacturaEncabezado)
        //{
        //    // Crear el documento XML
        //    var xmlFactura = new XDocument(
        //        new XDeclaration("1.0", "utf-8", "yes"),
        //        new XElement("Factura",
        //            new XElement("Encabezado",
        //                new XElement("IdFactura", pFacturaEncabezado.IdFactura),
        //                new XElement("FechaFactura", pFacturaEncabezado.FechaFactura.ToString("yyyy-MM-dd")),
        //                new XElement("Cliente",
        //                    new XElement("Identificacion", pFacturaEncabezado.Identificacion)
        //                    //new XElement("Nombre", pFacturaEncabezado.N),
        //                    //new XElement("Apellidos", pFacturaEncabezado.Apellidos)
        //                ),
        //                new XElement("NumeroTarjeta", pFacturaEncabezado.NumeroTarjeta)
        //            ),
        //            new XElement("Detalles",
        //                new XElement("Productos",
        //                    pFacturaEncabezado._ListaFacturaDetalle.ConvertAll(item =>
        //                        new XElement("Producto",
        //                            new XElement("Codigo", item.IdProducto),
        //                            new XElement("Descripcion", item.DescripcionProducto),
        //                            new XElement("Cantidad", item.Cantidad),
        //                            new XElement("PrecioColones", item.PrecioColones.ToString("F2")),
        //                            new XElement("MontoImpuesto", item.MontoImpuesto.ToString("F2")),
        //                            new XElement("Total", ((item.Cantidad * item.PrecioColones) + item.MontoImpuesto).ToString("F2"))
        //                        )
        //                    )
        //                )
        //            ),
        //            new XElement("Totales",
        //                new XElement("SubTotal", CalcularSubTotal(pFacturaEncabezado).ToString("F2")),
        //                new XElement("ImpuestoTotal", CalcularImpuestoTotal(pFacturaEncabezado).ToString("F2")),
        //                new XElement("GranTotal", CalcularGranTotal(pFacturaEncabezado).ToString("F2"))
        //            )
        //        )
        //    );

        //    return xmlFactura.ToString();
        //}

        //private static double CalcularSubTotal(EncabezadoFactura pFacturaEncabezado)
        //{
        //    double subTotal = 0;
        //    foreach (var item in pFacturaEncabezado._ListaFacturaDetalle)
        //    {
        //        subTotal += item.Cantidad * item.PrecioColones;
        //    }
        //    return subTotal;
        //}

        //private static double CalcularImpuestoTotal(EncabezadoFactura pFacturaEncabezado)
        //{
        //    double impuestoTotal = 0;
        //    foreach (var item in pFacturaEncabezado._ListaFacturaDetalle)
        //    {
        //        impuestoTotal += item.MontoImpuesto;
        //    }
        //    return impuestoTotal;
        //}

        //private static double CalcularGranTotal(EncabezadoFactura pFacturaEncabezado)
        //{
        //    double granTotal = 0;
        //    foreach (var item in pFacturaEncabezado._ListaFacturaDetalle)
        //    {
        //        granTotal += (item.Cantidad * item.PrecioColones) + item.MontoImpuesto;
        //    }
        //    return granTotal;
        //}
    }
}
