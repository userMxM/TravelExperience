using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Interfaces.DAL
{
    public interface IDALFactura
    {
        EncabezadoFactura SaveFactura(EncabezadoFactura encabezado, List<DetalleFactura> detalles);
        EncabezadoFactura GetFactura(int idFactura);
        int GetNextNumeroFactura();
        int GetCurrentNumeroFactura();
    }
}
