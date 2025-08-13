using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.Entities
{
    public class ReporteExcursion
    {
        public int IdExcursion { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaSalida { get; set; }
        public DateTime FechaRegreso { get; set; }
        public string Autobus { get; set; }
        public decimal Precio { get; set; }
    }
}
