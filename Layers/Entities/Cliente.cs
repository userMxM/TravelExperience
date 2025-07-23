using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.Entities
{
    internal class Cliente
    {
        public string Identificacion { get; set; }
        public string TipoDocumento { get; set; } // "CED" o "PAS"
        public string Nombre { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public char Sexo { get; set; } // 'M' o 'F'
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public string Provincia { get; set; }
        public byte[] Fotografia { get; set; } // imagen en bytes

        public override string ToString() => $"{Nombre} {Apellido1}";

    }
}
