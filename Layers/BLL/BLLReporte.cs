using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Interfaces.BLL;
using TravelXperience.Layers.DAL;
using TravelXperience.Layers.Entities;
using TravelXperience.Layers.Entities.DTO;

namespace TravelXperience.Layers.BLL
{
    public class BLLReporte : IBLLReporte
    {
        public List<FacturaDTO> GetFacturasPorRango(DateTime fechaInicio, DateTime fechaFin)
        {
            DALReporte dal = new DALReporte();
            return dal.GetFacturasPorRango(fechaInicio, fechaFin);
        }

        public List<ReporteExcursion> GetExcursionesPorRango(DateTime fechaInicio, DateTime fechaFin)
        {
            DALReporte dal = new DALReporte();
            return dal.GetExcursionesPorRango(fechaInicio, fechaFin);
        }
    }
}
