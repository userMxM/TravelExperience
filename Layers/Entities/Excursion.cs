using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.Entities
{
    internal class Excursion
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaSalida { get; set; }
        public DateTime FechaRegreso { get; set; }
        public decimal PrecioColones { get; set; }
        public int CantidadAsientos { get; set; }
        public int AutobusId { get; set; }

        public Autobus Autobus { get; set; }
    }
}
