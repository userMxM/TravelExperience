using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.Entities
{
    public class Tiquete
    {
        public int IdTiquete { get; set; }
        public int IdExcursion { get; set; }
        public bool? Estado { get; set; }
        public decimal Precio { get; set; }

        public Excursion Excursion { get; set; }
    }
}
