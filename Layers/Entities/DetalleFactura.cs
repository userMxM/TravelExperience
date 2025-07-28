using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.Entities
{
    public class DetalleFactura
    {
        public int DetalleId { get; set; }
        public int FacturaId { get; set; }
        public int ExcursionId { get; set; }
        public int CantidadPersonas { get; set; }
        public decimal SubtotalColones { get; set; }

        public Excursion Excursion { get; set; }
    }
}
