using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;
using TravelXperience.Layers.Entities.DTO;

namespace TravelXperience.Interfaces.DAL
{
    public interface IDALReporte
    {
        List<FacturaDTO> GetFacturasPorRango(DateTime fechaInicio, DateTime fechaFin);
        List<ReporteExcursion> GetExcursionesPorRango(DateTime fechaInicio, DateTime fechaFin);
    }
}
