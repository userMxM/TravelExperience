using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Interfaces.BLL
{
    public interface IBLLTiquete
    {
      
        List<Tiquete> GetTiquetesByExcursion(int idExcursion);
        int GetTiquetesSold(int idExcursion);
        Tiquete GetTiqueteById(int pId);
        Tiquete SaveTiquete(Tiquete pTiquete);
       
    }
}
