using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.Entities
{
    public class EncabezadoFactura
    {
        public int IdFactura { get; set; }
        public string IdCliente { get; set; }
        public string IdUsuario { get; set; }
        public int IdTipoPago { get; set; }
        public DateTime Fecha { get; set; }
        public string MetodoPago { get; set; } // Tarjeta o Sinpe
        public string NumeroPago { get; set; }
        public string XmlFactura { get; set; } // guardado como string o XML
        public byte[] FirmaCliente { get; set; }

        public EncabezadoFactura()
        {
            _ListaFacturaDetalle = new List<DetalleFactura>();
        }

        public List<DetalleFactura> _ListaFacturaDetalle { get; set; } //new List<DetalleFactura>(); IMPORTANTE

        public void AddDetalle(DetalleFactura pFacturaDetalle) => _ListaFacturaDetalle.Add(pFacturaDetalle);

        public decimal GetSubTotal() => _ListaFacturaDetalle.Sum(p => p.CantidadPersonas * p.Precio);

        public decimal GetImpuesto() => _ListaFacturaDetalle.Sum(p => p.Impuesto);

        public Cliente Cliente { get; set; }
        public Usuario Usuario { get; set; }
        public TipoPago TipoPago { get; set; }

        public List<DetalleFactura> Detalles { get; set; }
    }
}
