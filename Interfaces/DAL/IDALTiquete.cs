using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Interfaces.DAL
{
    public interface IDALTiquete
    {
        Tiquete SaveTiquete(Tiquete pTiquete);
        int GetTiquetesSold(int identificacion);
        Tiquete GetTiqueteById(int id);
        List<Tiquete> GetTiquetesByExcursion(int idExcursion);
    }
}
