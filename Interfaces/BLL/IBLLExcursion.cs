using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;
using TravelXperience.Layers.Entities.DTO;

namespace TravelXperience.Interfaces.BLL
{
    public interface IBLLExcursion
    {
        Excursion SaveExcursion(Excursion pExcursion);
        Excursion GetExcursionByIdentificacion(int identificacion);
        List<Excursion> GetAllExcursiones();
        List<ExcursionDTO> GetExcursionByFilter(string descripcion);
        bool DeleteExcursion(int identificacion);
        Excursion UpdateExcursion(Excursion pExcursion);
        Excursion AvabilitySeat(int pId, double pCantidadSolicitada);

    }
}
