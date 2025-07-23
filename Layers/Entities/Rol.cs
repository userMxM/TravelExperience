using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.Entities
{
    public class Rol
    {
        public int IdRol { get; set; }
        public string Descripcion { get; set; } // ADMINISTRADOR, VENDEDOR, REPORTES
        public override string ToString() => $"{IdRol}-{Descripcion}";
    }
}
