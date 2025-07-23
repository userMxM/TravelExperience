using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Interfaces.BLL;
using TravelXperience.Interfaces.DAL;
using TravelXperience.Layers.DAL;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.BLL
{
    public class BLLRol : IBLLRol
    {
        public List<Rol> GetAllRol()
        {
            IDALRol _DALRol = new DALRol();
            return _DALRol.GetAllRol();
        }
    }
}
