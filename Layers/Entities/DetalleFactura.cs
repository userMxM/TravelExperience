using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.Entities
{
    public class DetalleFactura
    {
        public int NoLinea { get; set; }
        public int IdFactura { get; set; }
        public int IdTiquete { get; set; }
        public int CantidadPersonas { get; set; }
        public decimal DescuentoPorcentaje { get; set; }
        public decimal Impuesto { get; set; }
        public decimal MontoVentaDolar { get; set; }
        public decimal Precio { get; set; }


        public EncabezadoFactura Factura { get; set; }
        public Tiquete Tiquete { get; set; }
       
    }
}
