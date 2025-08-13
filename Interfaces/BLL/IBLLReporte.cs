using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;
using TravelXperience.Layers.Entities.DTO;

namespace TravelXperience.Interfaces.BLL
{
    public interface IBLLReporte
    {
        List<FacturaDTO> GetFacturasPorRango(DateTime fechaInicio, DateTime fechaFin);
        List<ReporteExcursion> GetExcursionesPorRango(DateTime fechaInicio, DateTime fechaFin);
    }
}
