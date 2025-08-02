using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Interfaces.DAL
{
    public interface IDALIva
    {
        Iva SaveIva(Iva pIva);
        Iva GetIvaByFecha(DateTime fecha);
        List<Iva> GetAllIva();
        bool DeleteIva(DateTime fecha);
        Iva UpdateIva(Iva pIva);
    }
}
