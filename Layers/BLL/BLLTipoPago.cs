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
    public class BLLTipoPago : IBLLTipoPago
    {
        public List<TipoPago> GetAllTipoPago()
        {
            IDALTipoPago _DALPago = new DALTipoPago();
            return _DALPago.GetAllTipoPago();
        }
    }
}
