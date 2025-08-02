using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.BLL
{
    public class BLLProvincia
    {
        public List<Provincia> Provincias { get; set; }

        public BLLProvincia()
        {
            Provincias = new List<Provincia>();
        }
    }
}
