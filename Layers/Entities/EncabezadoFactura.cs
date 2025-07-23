using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.Entities
{
    internal class EncabezadoFactura
    {
        public int FacturaId { get; set; }
        public int ClienteId { get; set; }
        public int VendedorId { get; set; }
        public DateTime Fecha { get; set; }
        public string MetodoPago { get; set; } // Tarjeta o Sinpe
        public string NumeroPago { get; set; }
        public decimal DescuentoPorc { get; set; }
        public decimal MontoTotalColones { get; set; }
        public decimal MontoTotalDolares { get; set; }
        public string XmlFactura { get; set; } // guardado como string o XML
        public byte[] FirmaCliente { get; set; }

        public Cliente Cliente { get; set; }
        public Vendedor Vendedor { get; set; }

        public List<DetalleFactura> Detalles { get; set; }
    }
}
