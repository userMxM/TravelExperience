using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Interfaces.DAL
{
    public interface IDALAutobus
    {
        Autobus SaveAutobus(Autobus PLaca);
        Autobus GetAutobusByPlaca(int Placa);
        List<Autobus> GetAllAutobus();
        bool DeleteAutobus(int Placa);
        Autobus UpdateAutobus(Autobus pAutobus);
    }
}
