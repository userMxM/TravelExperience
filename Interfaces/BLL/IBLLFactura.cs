using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;
using TravelXperience.Layers.Entities.DTO;

namespace TravelXperience.Interfaces.BLL
{
    public interface IBLLFactura
    {
        EncabezadoFactura SaveFactura(EncabezadoFactura encabezado);
        int GetNextNumeroFactura();
        int GetCurrentNumeroFactura();
        EncabezadoFactura GetFactura(int idFactura);
        Task<IEnumerable<VentasDTO>> GetTotalVentasXFecha(DateTime pFechaInicial, DateTime pFechaFinal);
    }
}
