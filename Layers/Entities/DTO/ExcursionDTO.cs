using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.Entities.DTO
{
    public class ExcursionDTO
    {
        public int IdExcursion { get; set; }
        public string Descripcion { get; set; }
        public int CantidadAsientos { get; set; }
        public decimal Precio { get; set; }
    }
}
