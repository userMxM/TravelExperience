using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;
using TravelXperience.Layers.Entities.DTO;

namespace TravelXperience.Interfaces.DAL
{
    public interface IDALExcursion
    {
        Excursion SaveExcursion(Excursion pExcursion);
        Excursion GetExcursionByIdentificacion(int identificacion);
        List<ExcursionDTO> GetExcursionByFilter(string descripcion);
        List<Excursion> GetAllExcursiones();
        bool DeleteExcursion(int identificacion);
        Excursion UpdateExcursion(Excursion pExcursion);
    }
}
