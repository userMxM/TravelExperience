using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Layers.DAL
{
    public class BaseDLL
    {
        protected static SqlCommand CrearComando(string nombreSP)
        {
            SqlCommand comando = new SqlCommand
            {
                CommandType = System.Data.CommandType.StoredProcedure,
                CommandText = nombreSP
            };
            return comando;
        }
    }
}
