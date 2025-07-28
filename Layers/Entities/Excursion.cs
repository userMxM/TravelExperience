using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.Entities
{
    public class Excursion
    {
        public int IdExcursion { get; set; }
        public int IdAutobus { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaSalida { get; set; }
        public DateTime FechaRegreso { get; set; }
        public decimal PrecioColones { get; set; }
        public int CantidadAsientos { get; set; }
        

        public Autobus Autobus { get; set; }
    }
}
